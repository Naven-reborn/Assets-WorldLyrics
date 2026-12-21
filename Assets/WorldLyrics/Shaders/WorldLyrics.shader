Shader "World Lyrics/World Lyrics"
{
    Properties
    {
        [NoScaleOffset] _Atlas1 ("Atlas page 1", 2D) = "black" {}
        [NoScaleOffset] _Atlas2 ("Atlas page 2", 2D) = "black" {}
        [NoScaleOffset] _Meta ("Advances", 2D) = "black" {}
        [HideInInspector] _Pages ("Pages", Float) = 2
        [HideInInspector] _Grid ("Grid", Float) = 85
        [HideInInspector] _CellEm ("Cell / em", Float) = 1.3333
        [HideInInspector] _PadEm ("Pad / em", Float) = 0.1389
        [HideInInspector] _BaseEm ("Baseline / em", Float) = 0.3056

        [Header(Look)]
        _Color ("Core", Color) = (0.9, 0.95, 1, 1)
        _GlowColor ("Glow", Color) = (0.9, 0.95, 1, 1)
        _Glow ("Glow", Range(0, 2)) = 0.85
        _GlowFalloff ("Glow falloff", Range(0.5, 16)) = 8
        _Weight ("Weight", Range(-0.15, 0.15)) = 0
        _Bright ("Brightness", Range(0, 4)) = 1.1
        _BlurBold ("Blur thickens strokes", Range(0, 0.3)) = 0.1
        _BlurFade ("Blur fades", Range(0, 1)) = 0.55
        _RevealSoft ("Write-in softness", Float) = 16
        _HideSoft ("Write-out softness", Float) = 16
        _RevealScale ("Hidden letter scale", Float) = 0.6
        _EnvTint ("Glow takes the world's colour", Range(0, 1)) = 0.55
        _Frost ("Behind walls: opacity", Range(0, 1)) = 0.35
        _FrostBlur ("Behind walls: blur", Range(0, 1)) = 0.6

        [Header(Placement)]
        _WDist ("Distance (m)", Float) = 4.5
        _WOffY ("Height from the eyes (m)", Float) = 0
        _WSize ("Letter height (m)", Float) = 0.27
        _WRow ("Max row width (m)", Float) = 2.6
        _TransScale ("Translation size", Float) = 0.62
        _Lane0 ("Lane 0 (right, up, further)", Vector) = (-1, 0.3, 0, 0)
        _Lane1 ("Lane 1", Vector) = (1, 0, 0.5, 0)
        _Lane2 ("Lane 2", Vector) = (-1, -0.3, 0.25, 0)
        _Lane3 ("Lane 3", Vector) = (1, -0.6, 0.75, 0)
        _Jit ("Random (right, up, further, yaw)", Vector) = (0.2, 0.05, 0.4, 8)

        [Header(Hits)]
        _HitRadius ("Sphere radius (m)", Float) = 3
        _HitSpan ("Spheres at -/+ (m)", Float) = 1.5
        _HitNear ("Fully hit within (m)", Float) = 0.28
        _HitFar ("Untouched beyond (m)", Float) = 0.6
        _ScatDist ("Fly distance (m)", Float) = 1.3

        [HideInInspector] _ShowWorld ("On", Float) = 1
        [HideInInspector] _WorldLit ("Lit", Range(0, 1)) = 0
        [HideInInspector] _WRev ("", Vector) = (2, 2, 2, 2)
        [HideInInspector] _WNew ("", Float) = -1
        [HideInInspector] _TRev ("", Float) = 2
    }

    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" "VRCFallback" = "Hidden" }
        Blend One OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off

        Pass
        {
            Tags { "LightMode" = "ForwardBase" }
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 4.5
            #pragma multi_compile_fog
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            #include "WorldLyrics.cginc"
            UNITY_DECLARE_DEPTH_TEXTURE(_CameraDepthTexture); float4 _CameraDepthTexture_TexelSize;

            struct appdata { float4 vertex : POSITION; float3 normal : NORMAL; float4 tangent : TANGENT; float3 uv : TEXCOORD0; float2 id : TEXCOORD1; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f
            {
                float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 fx : TEXCOORD1; float3 tint : TEXCOORD2; float4 scr : TEXCOORD3;
                UNITY_FOG_COORDS(4) UNITY_VERTEX_OUTPUT_STEREO
            };

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_OUTPUT(v2f, o); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                int k = (int)(v.id.x + 0.5), slot = (int)(v.id.y + 0.5), set = (int)(v.uv.z + 0.5);
                Glyph G = Layout(v.vertex, v.normal, v.tangent, k, set, slot);
                float s = G.scat;
                float seed = k * 97 + set * 53 + slot;
                float r1 = Hash(seed), r2 = Hash(seed + 17.3), r3 = Hash(seed + 41.9);
                float sc = 1 + _RevealScale * (1 - G.vis);
                float gx = (v.uv.x * _CellEm - _PadEm - G.adv * 0.5) * G.h * sc;
                float gy = (v.uv.y * _CellEm - _BaseEm - 0.36) * G.h * sc;
                float e = 1 - (1 - s) * (1 - s);
                float ang = (r1 - 0.5) * 10.05 * e;
                float2 q = float2(cos(ang) * gx - sin(ang) * gy, sin(ang) * gx + cos(ang) * gy);
                q.x *= lerp(1, cos(e * 3.14159 * (1 + 2 * r2)), saturate(s * 3));
                float3 dir = normalize(G.rt * (dot(G.c - G.O, G.rt) >= 0 ? 1 : -1) * (0.4 + r2) + G.fw * (0.5 + r3) + G.up * (r1 - 0.25));
                float3 wp = G.c + G.rt * q.x + G.up * q.y + dir * _ScatDist * e - G.up * 0.6 * s * s;
                float vis = G.vis * (1 - smoothstep(0.4, 1, s));
                if (!G.on || vis <= 0.001) { wp = G.O; vis = 0; }
                o.pos = UnityWorldToClipPos(wp);
                o.uv = G.cell.xy + v.uv.xy * G.cell.w;
                o.fx = float4(vis, max((1 - G.vis) * 0.9, s * 0.8), G.on ? 1 : 0, G.cell.z);
                float3 env = max(ShadeSH9(float4(-G.fw, 1)), 0) + _LightColor0.rgb * (0.35 + 0.65 * saturate(dot(-G.fw, _WorldSpaceLightPos0.xyz)));
                o.tint = lerp(lerp(1, EnvHue(G.up), _EnvTint), clamp(env * 1.2, 0.12, 1.6), _WorldLit);
                o.scr = ComputeScreenPos(o.pos);
                UNITY_TRANSFER_FOG(o, o.pos);
                return o;
            }

            float4 frag (v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                if (i.fx.z < 0.5 || i.fx.x <= 0.001) discard;
                float frost = 0;
                if (_CameraDepthTexture_TexelSize.z > 16)
                {
                    float raw = SAMPLE_DEPTH_TEXTURE(_CameraDepthTexture, i.scr.xy / i.scr.w);
                    if (Linear01Depth(raw) < 0.999) frost = smoothstep(0.03, 0.25, i.scr.w - LinearEyeDepth(raw));
                }
                float blur = max(i.fx.y, frost * _FrostBlur);
                float d = lerp(tex2D(_Atlas1, i.uv).r, tex2D(_Atlas2, i.uv).r, saturate(i.fx.w)) + _Weight + blur * _BlurBold;
                float w = max(fwidth(d) * 0.55, 1e-4) + blur * 0.28;
                float core = smoothstep(0.5 - w, 0.5 + w, d);
                float halo = pow(1 - saturate((0.5 - d) / 0.5 - blur * 0.3), _GlowFalloff) * (1 - core);
                float a = saturate(core + halo * _Glow * 0.45);
                float3 col = (_Color.rgb * core + _GlowColor.rgb * halo * _Glow) * _Bright * i.tint;
                UNITY_APPLY_FOG_COLOR(i.fogCoord, col, fixed4(0, 0, 0, 0));
                float fade = i.fx.x * (1 - blur * _BlurFade) * lerp(1, _Frost, frost);
                return float4(col * fade, a * fade);
            }
            ENDCG
        }
    }
}
