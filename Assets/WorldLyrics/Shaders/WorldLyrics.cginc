#ifndef WORLD_LYRICS_INCLUDED
#define WORLD_LYRICS_INCLUDED

sampler2D _Atlas1, _Atlas2; Texture2D _Meta; float _Pages, _Grid, _CellEm, _PadEm, _BaseEm;
float4 _Color, _GlowColor; float _Glow, _GlowFalloff, _Weight, _Bright, _BlurBold, _BlurFade;
float _RevealSoft, _HideSoft, _RevealScale;
float _WDist, _WOffY, _WSize, _WRow, _TransScale; float4 _Lane0, _Lane1, _Lane2, _Lane3, _Jit;
float _HitRadius, _HitSpan, _HitNear, _HitFar, _ScatDist;
float _EnvTint, _Frost, _FrostBlur, _ShowWorld, _WorldLit;
float _TN, _TRev, _TMode;
float _TH0,_TH1,_TH2,_TH3,_TH4,_TH5,_TH6,_TH7,_TH8,_TH9,_TH10,_TH11,_TH12,_TH13,_TH14,_TH15,_TH16,_TH17,_TH18,_TH19,_TH20,_TH21,_TH22,_TH23,_TH24,_TH25,_TH26,_TH27,_TH28,_TH29,_TH30,_TH31,_TH32,_TH33,_TH34,_TH35,_TH36,_TH37,_TH38,_TH39,_TH40,_TH41,_TH42,_TH43,_TH44,_TH45,_TH46,_TH47;
float _TL0,_TL1,_TL2,_TL3,_TL4,_TL5,_TL6,_TL7,_TL8,_TL9,_TL10,_TL11,_TL12,_TL13,_TL14,_TL15,_TL16,_TL17,_TL18,_TL19,_TL20,_TL21,_TL22,_TL23,_TL24,_TL25,_TL26,_TL27,_TL28,_TL29,_TL30,_TL31,_TL32,_TL33,_TL34,_TL35,_TL36,_TL37,_TL38,_TL39,_TL40,_TL41,_TL42,_TL43,_TL44,_TL45,_TL46,_TL47;
float _W0H0,_W0H1,_W0H2,_W0H3,_W0H4,_W0H5,_W0H6,_W0H7,_W0H8,_W0H9,_W0H10,_W0H11,_W0H12,_W0H13,_W0H14,_W0H15,_W0H16,_W0H17,_W0H18,_W0H19,_W0H20,_W0H21,_W0H22,_W0H23,_W0H24,_W0H25,_W0H26,_W0H27,_W0H28,_W0H29,_W0H30,_W0H31,_W0H32,_W0H33,_W0H34,_W0H35,_W0H36,_W0H37,_W0H38,_W0H39,_W0H40,_W0H41,_W0H42,_W0H43,_W0H44,_W0H45,_W0H46,_W0H47;
float _W0L0,_W0L1,_W0L2,_W0L3,_W0L4,_W0L5,_W0L6,_W0L7,_W0L8,_W0L9,_W0L10,_W0L11,_W0L12,_W0L13,_W0L14,_W0L15,_W0L16,_W0L17,_W0L18,_W0L19,_W0L20,_W0L21,_W0L22,_W0L23,_W0L24,_W0L25,_W0L26,_W0L27,_W0L28,_W0L29,_W0L30,_W0L31,_W0L32,_W0L33,_W0L34,_W0L35,_W0L36,_W0L37,_W0L38,_W0L39,_W0L40,_W0L41,_W0L42,_W0L43,_W0L44,_W0L45,_W0L46,_W0L47;
float _W1H0,_W1H1,_W1H2,_W1H3,_W1H4,_W1H5,_W1H6,_W1H7,_W1H8,_W1H9,_W1H10,_W1H11,_W1H12,_W1H13,_W1H14,_W1H15,_W1H16,_W1H17,_W1H18,_W1H19,_W1H20,_W1H21,_W1H22,_W1H23,_W1H24,_W1H25,_W1H26,_W1H27,_W1H28,_W1H29,_W1H30,_W1H31,_W1H32,_W1H33,_W1H34,_W1H35,_W1H36,_W1H37,_W1H38,_W1H39,_W1H40,_W1H41,_W1H42,_W1H43,_W1H44,_W1H45,_W1H46,_W1H47;
float _W1L0,_W1L1,_W1L2,_W1L3,_W1L4,_W1L5,_W1L6,_W1L7,_W1L8,_W1L9,_W1L10,_W1L11,_W1L12,_W1L13,_W1L14,_W1L15,_W1L16,_W1L17,_W1L18,_W1L19,_W1L20,_W1L21,_W1L22,_W1L23,_W1L24,_W1L25,_W1L26,_W1L27,_W1L28,_W1L29,_W1L30,_W1L31,_W1L32,_W1L33,_W1L34,_W1L35,_W1L36,_W1L37,_W1L38,_W1L39,_W1L40,_W1L41,_W1L42,_W1L43,_W1L44,_W1L45,_W1L46,_W1L47;
float _W2H0,_W2H1,_W2H2,_W2H3,_W2H4,_W2H5,_W2H6,_W2H7,_W2H8,_W2H9,_W2H10,_W2H11,_W2H12,_W2H13,_W2H14,_W2H15,_W2H16,_W2H17,_W2H18,_W2H19,_W2H20,_W2H21,_W2H22,_W2H23,_W2H24,_W2H25,_W2H26,_W2H27,_W2H28,_W2H29,_W2H30,_W2H31,_W2H32,_W2H33,_W2H34,_W2H35,_W2H36,_W2H37,_W2H38,_W2H39,_W2H40,_W2H41,_W2H42,_W2H43,_W2H44,_W2H45,_W2H46,_W2H47;
float _W2L0,_W2L1,_W2L2,_W2L3,_W2L4,_W2L5,_W2L6,_W2L7,_W2L8,_W2L9,_W2L10,_W2L11,_W2L12,_W2L13,_W2L14,_W2L15,_W2L16,_W2L17,_W2L18,_W2L19,_W2L20,_W2L21,_W2L22,_W2L23,_W2L24,_W2L25,_W2L26,_W2L27,_W2L28,_W2L29,_W2L30,_W2L31,_W2L32,_W2L33,_W2L34,_W2L35,_W2L36,_W2L37,_W2L38,_W2L39,_W2L40,_W2L41,_W2L42,_W2L43,_W2L44,_W2L45,_W2L46,_W2L47;
float _W3H0,_W3H1,_W3H2,_W3H3,_W3H4,_W3H5,_W3H6,_W3H7,_W3H8,_W3H9,_W3H10,_W3H11,_W3H12,_W3H13,_W3H14,_W3H15,_W3H16,_W3H17,_W3H18,_W3H19,_W3H20,_W3H21,_W3H22,_W3H23,_W3H24,_W3H25,_W3H26,_W3H27,_W3H28,_W3H29,_W3H30,_W3H31,_W3H32,_W3H33,_W3H34,_W3H35,_W3H36,_W3H37,_W3H38,_W3H39,_W3H40,_W3H41,_W3H42,_W3H43,_W3H44,_W3H45,_W3H46,_W3H47;
float _W3L0,_W3L1,_W3L2,_W3L3,_W3L4,_W3L5,_W3L6,_W3L7,_W3L8,_W3L9,_W3L10,_W3L11,_W3L12,_W3L13,_W3L14,_W3L15,_W3L16,_W3L17,_W3L18,_W3L19,_W3L20,_W3L21,_W3L22,_W3L23,_W3L24,_W3L25,_W3L26,_W3L27,_W3L28,_W3L29,_W3L30,_W3L31,_W3L32,_W3L33,_W3L34,_W3L35,_W3L36,_W3L37,_W3L38,_W3L39,_W3L40,_W3L41,_W3L42,_W3L43,_W3L44,_W3L45,_W3L46,_W3L47;
float _W0N, _W1N, _W2N, _W3N;
float4 _WRev, _WR1, _WR2, _WH1L, _WH1R, _WH2L, _WH2R; float _WNew;

// Bytes arrive as value + 1, because a plain 0 can get stuck on the previous line's letter on some avatars.
float Byte(float v) { return max(round(v) - 1, 0); }

float GlyphAt(int k, int i)
{
    int j = clamp(i, 0, 47);
    if (k == 4) { float h[48] = { _TH0,_TH1,_TH2,_TH3,_TH4,_TH5,_TH6,_TH7,_TH8,_TH9,_TH10,_TH11,_TH12,_TH13,_TH14,_TH15,_TH16,_TH17,_TH18,_TH19,_TH20,_TH21,_TH22,_TH23,_TH24,_TH25,_TH26,_TH27,_TH28,_TH29,_TH30,_TH31,_TH32,_TH33,_TH34,_TH35,_TH36,_TH37,_TH38,_TH39,_TH40,_TH41,_TH42,_TH43,_TH44,_TH45,_TH46,_TH47 }; float l[48] = { _TL0,_TL1,_TL2,_TL3,_TL4,_TL5,_TL6,_TL7,_TL8,_TL9,_TL10,_TL11,_TL12,_TL13,_TL14,_TL15,_TL16,_TL17,_TL18,_TL19,_TL20,_TL21,_TL22,_TL23,_TL24,_TL25,_TL26,_TL27,_TL28,_TL29,_TL30,_TL31,_TL32,_TL33,_TL34,_TL35,_TL36,_TL37,_TL38,_TL39,_TL40,_TL41,_TL42,_TL43,_TL44,_TL45,_TL46,_TL47 }; return Byte(h[j]) * 256 + Byte(l[j]); }
    if (k == 0) { float h[48] = { _W0H0,_W0H1,_W0H2,_W0H3,_W0H4,_W0H5,_W0H6,_W0H7,_W0H8,_W0H9,_W0H10,_W0H11,_W0H12,_W0H13,_W0H14,_W0H15,_W0H16,_W0H17,_W0H18,_W0H19,_W0H20,_W0H21,_W0H22,_W0H23,_W0H24,_W0H25,_W0H26,_W0H27,_W0H28,_W0H29,_W0H30,_W0H31,_W0H32,_W0H33,_W0H34,_W0H35,_W0H36,_W0H37,_W0H38,_W0H39,_W0H40,_W0H41,_W0H42,_W0H43,_W0H44,_W0H45,_W0H46,_W0H47 }; float l[48] = { _W0L0,_W0L1,_W0L2,_W0L3,_W0L4,_W0L5,_W0L6,_W0L7,_W0L8,_W0L9,_W0L10,_W0L11,_W0L12,_W0L13,_W0L14,_W0L15,_W0L16,_W0L17,_W0L18,_W0L19,_W0L20,_W0L21,_W0L22,_W0L23,_W0L24,_W0L25,_W0L26,_W0L27,_W0L28,_W0L29,_W0L30,_W0L31,_W0L32,_W0L33,_W0L34,_W0L35,_W0L36,_W0L37,_W0L38,_W0L39,_W0L40,_W0L41,_W0L42,_W0L43,_W0L44,_W0L45,_W0L46,_W0L47 }; return Byte(h[j]) * 256 + Byte(l[j]); }
    if (k == 1) { float h[48] = { _W1H0,_W1H1,_W1H2,_W1H3,_W1H4,_W1H5,_W1H6,_W1H7,_W1H8,_W1H9,_W1H10,_W1H11,_W1H12,_W1H13,_W1H14,_W1H15,_W1H16,_W1H17,_W1H18,_W1H19,_W1H20,_W1H21,_W1H22,_W1H23,_W1H24,_W1H25,_W1H26,_W1H27,_W1H28,_W1H29,_W1H30,_W1H31,_W1H32,_W1H33,_W1H34,_W1H35,_W1H36,_W1H37,_W1H38,_W1H39,_W1H40,_W1H41,_W1H42,_W1H43,_W1H44,_W1H45,_W1H46,_W1H47 }; float l[48] = { _W1L0,_W1L1,_W1L2,_W1L3,_W1L4,_W1L5,_W1L6,_W1L7,_W1L8,_W1L9,_W1L10,_W1L11,_W1L12,_W1L13,_W1L14,_W1L15,_W1L16,_W1L17,_W1L18,_W1L19,_W1L20,_W1L21,_W1L22,_W1L23,_W1L24,_W1L25,_W1L26,_W1L27,_W1L28,_W1L29,_W1L30,_W1L31,_W1L32,_W1L33,_W1L34,_W1L35,_W1L36,_W1L37,_W1L38,_W1L39,_W1L40,_W1L41,_W1L42,_W1L43,_W1L44,_W1L45,_W1L46,_W1L47 }; return Byte(h[j]) * 256 + Byte(l[j]); }
    if (k == 2) { float h[48] = { _W2H0,_W2H1,_W2H2,_W2H3,_W2H4,_W2H5,_W2H6,_W2H7,_W2H8,_W2H9,_W2H10,_W2H11,_W2H12,_W2H13,_W2H14,_W2H15,_W2H16,_W2H17,_W2H18,_W2H19,_W2H20,_W2H21,_W2H22,_W2H23,_W2H24,_W2H25,_W2H26,_W2H27,_W2H28,_W2H29,_W2H30,_W2H31,_W2H32,_W2H33,_W2H34,_W2H35,_W2H36,_W2H37,_W2H38,_W2H39,_W2H40,_W2H41,_W2H42,_W2H43,_W2H44,_W2H45,_W2H46,_W2H47 }; float l[48] = { _W2L0,_W2L1,_W2L2,_W2L3,_W2L4,_W2L5,_W2L6,_W2L7,_W2L8,_W2L9,_W2L10,_W2L11,_W2L12,_W2L13,_W2L14,_W2L15,_W2L16,_W2L17,_W2L18,_W2L19,_W2L20,_W2L21,_W2L22,_W2L23,_W2L24,_W2L25,_W2L26,_W2L27,_W2L28,_W2L29,_W2L30,_W2L31,_W2L32,_W2L33,_W2L34,_W2L35,_W2L36,_W2L37,_W2L38,_W2L39,_W2L40,_W2L41,_W2L42,_W2L43,_W2L44,_W2L45,_W2L46,_W2L47 }; return Byte(h[j]) * 256 + Byte(l[j]); }
    if (k == 3) { float h[48] = { _W3H0,_W3H1,_W3H2,_W3H3,_W3H4,_W3H5,_W3H6,_W3H7,_W3H8,_W3H9,_W3H10,_W3H11,_W3H12,_W3H13,_W3H14,_W3H15,_W3H16,_W3H17,_W3H18,_W3H19,_W3H20,_W3H21,_W3H22,_W3H23,_W3H24,_W3H25,_W3H26,_W3H27,_W3H28,_W3H29,_W3H30,_W3H31,_W3H32,_W3H33,_W3H34,_W3H35,_W3H36,_W3H37,_W3H38,_W3H39,_W3H40,_W3H41,_W3H42,_W3H43,_W3H44,_W3H45,_W3H46,_W3H47 }; float l[48] = { _W3L0,_W3L1,_W3L2,_W3L3,_W3L4,_W3L5,_W3L6,_W3L7,_W3L8,_W3L9,_W3L10,_W3L11,_W3L12,_W3L13,_W3L14,_W3L15,_W3L16,_W3L17,_W3L18,_W3L19,_W3L20,_W3L21,_W3L22,_W3L23,_W3L24,_W3L25,_W3L26,_W3L27,_W3L28,_W3L29,_W3L30,_W3L31,_W3L32,_W3L33,_W3L34,_W3L35,_W3L36,_W3L37,_W3L38,_W3L39,_W3L40,_W3L41,_W3L42,_W3L43,_W3L44,_W3L45,_W3L46,_W3L47 }; return Byte(h[j]) * 256 + Byte(l[j]); }
    return 0;
}

float Pick(float4 v, int k) { return k == 0 ? v.x : (k == 1 ? v.y : (k == 2 ? v.z : v.w)); }
float SlotLen(int k) { return Byte(k == 0 ? _W0N : (k == 1 ? _W1N : (k == 2 ? _W2N : _W3N))); }
float3 Lane(int k) { return (k == 0 ? _Lane0 : (k == 1 ? _Lane1 : (k == 2 ? _Lane2 : _Lane3))).xyz; }

int Source(int k, int set) { return set == 0 ? k : 4; }
float LineLen(int k, int set) { return set == 0 ? SlotLen(k) : ((_TMode > 0.5 && abs(_WNew - k) < 0.5) ? Byte(_TN) : 0); }
float LineRev(int k, int set) { return set == 0 ? Pick(_WRev, k) : _TRev; }

float Advance(float g)
{
    int G = (int)_Grid, P = G * G;
    int gi = (int)g, page = gi / P, j = gi - page * P;
    int cx = j % G, cy = j / G;
    return _Meta.Load(int3(cx, (int)_Pages * G - 1 - (page * G + cy), 0)).r * 65.535;
}

float4 Cell(float g)
{
    float G = _Grid;
    float page = floor(g / (G * G)), gj = g - page * G * G;
    return float4(fmod(gj, G) / G, 1 - (floor(gj / G) + 1) / G, page, 1 / G);
}

void Pen(int src, int len, int slot, out float pen, out float total, out float g)
{
    pen = 0; total = 0; g = 0;
    [loop] for (int q = 0; q < 48; q++)
    {
        if (q >= len) break;
        float gq = GlyphAt(src, q);
        float a = Advance(gq);
        if (q < slot) pen += a;
        if (q == slot) g = gq;
        total += a;
    }
}

// Each row aims at (what is left) / (rows left) and breaks after its last space if it has one (glyph 0 is the space);
// the last planned row only breaks past the max width. Pass 1 finds the cut pens, pass 2 places the glyph at pen `p`.
void Rows(int src, int len, float total, float h, float p, out float rows, out float row, out float x, out float width)
{
    float maxEm = max(_WRow / h, 1);
    float plan = max(1, ceil(total / maxEm - 1e-3));
    float cuts[6] = { 1e6, 1e6, 1e6, 1e6, 1e6, 1e6 };
    float trail[6] = { 0, 0, 0, 0, 0, 0 };
    float start = 0, pen = 0, spaceEnd = -1, sp = Advance(0);
    int r = 0;
    [loop] for (int q = 0; q < 48; q++)
    {
        if (q >= len) break;
        float g = GlyphAt(src, q);
        float a = Advance(g);
        float target = r < plan - 1 ? (total - start) / (plan - r) : maxEm;
        if (pen + a * 0.5 - start > target && pen > start && r < 5)
        {
            bool atSpace = spaceEnd > start;
            cuts[r] = atSpace ? spaceEnd : pen;
            trail[r] = atSpace ? sp : 0;
            start = cuts[r];
            r++;
            spaceEnd = -1;
        }
        pen += a;
        if (g < 0.5) spaceEnd = pen;
    }
    rows = r + 1;
    float rs = 0, re = total, tr = 0;
    row = 0;
    [unroll] for (int i = 0; i < 6; i++)
    {
        if (i < r && p >= cuts[i] - 1e-4) { row = i + 1; rs = cuts[i]; }
    }
    [unroll] for (int j = 0; j < 6; j++)
    {
        if (j == (int)row && j < r) { re = cuts[j]; tr = trail[j]; }
    }
    x = p - rs;
    width = re - rs - tr;
}

float Reveal(float rev, float slot, float used)
{
    float vin  = saturate((rev * (used + _RevealSoft) - slot) / _RevealSoft);
    float vout = saturate(((rev - 1) * (used + _HideSoft) - slot) / _HideSoft);
    vin  = vin * vin * (3 - 2 * vin);
    vout = vout * vout * (3 - 2 * vout);
    return rev <= 1 ? vin : 1 - vout;
}

float Hash(float x) { return frac(sin(x * 127.1 + 311.7) * 43758.5453); }

// Two proximity spheres at -/+_HitSpan report (1 - distance / radius); the difference of the squared distances gives x.
float HitX(float pL, float pR)
{
    float dL = (1 - saturate(pL)) * _HitRadius, dR = (1 - saturate(pR)) * _HitRadius;
    return clamp((dL * dL - dR * dR) / (4 * _HitSpan), -2, 2);
}

float Scatter(int k, float x)
{
    float r1 = Pick(_WR1, k), r2 = Pick(_WR2, k);
    float s1 = r1 > 0 ? r1 * (1 - smoothstep(_HitNear, _HitFar, abs(x - HitX(Pick(_WH1L, k), Pick(_WH1R, k))))) : 0;
    float s2 = r2 > 0 ? r2 * (1 - smoothstep(_HitNear, _HitFar, abs(x - HitX(Pick(_WH2L, k), Pick(_WH2R, k))))) : 0;
    return max(s1, s2);
}

float3 EnvHue(float3 n)
{
    float3 amb = max(ShadeSH9(float4(n, 1)), 0) + _LightColor0.rgb * 0.5;
    return amb / max(max(amb.r, amb.g), max(amb.b, 1e-3));
}

struct Glyph
{
    float3 O, fw, rt, up, c;
    float h, adv, vis, scat;
    float4 cell;
    bool on;
};

// Every vertex sits on its slot's anchor bone, so after skinning: position = eye point, normal = up, tangent = facing.
Glyph Layout(float4 vertex, float3 normal, float4 tangent, int k, int set, int slot)
{
    Glyph o = (Glyph)0;
    o.O  = mul(unity_ObjectToWorld, float4(vertex.xyz, 1)).xyz;
    o.up = normalize(mul((float3x3)unity_ObjectToWorld, normal));
    float3 r0 = normalize(cross(o.up, normalize(mul((float3x3)unity_ObjectToWorld, tangent.xyz))));
    float3 f0 = cross(r0, o.up);

    // Per-line wobble seeded by the line's text, so every client puts it in the same place.
    float seed = GlyphAt(k, 0) * 0.731 + GlyphAt(k, 1) * 0.377 + GlyphAt(k, 2) * 0.113 + SlotLen(k) * 1.618 + k * 7.1;
    float j1 = Hash(seed) * 2 - 1, j2 = Hash(seed + 3.3) * 2 - 1, j3 = Hash(seed + 5.9) * 2 - 1, j4 = Hash(seed + 8.7) * 2 - 1;
    float3 lane = Lane(k);
    float yaw = radians(j4 * _Jit.w);
    o.fw = normalize(f0 * cos(yaw) + r0 * sin(yaw));
    o.rt = normalize(cross(o.up, o.fw));
    float3 C = o.O + f0 * (_WDist + lane.z + j3 * _Jit.z) + r0 * (lane.x + j1 * _Jit.x) + o.up * (_WOffY + lane.y + j2 * _Jit.y);

    int src = Source(k, set);
    float lenF = LineLen(k, set);
    int len = clamp((int)(lenF + 0.5), 0, 48);
    o.on = _ShowWorld > 0.5 && slot < len && lenF > 0.5;
    o.h = _WSize * (set == 1 ? _TransScale : 1);
    float pen, total, g; Pen(src, len, slot, pen, total, g);
    o.adv = Advance(g);
    float rows, row, x, width;
    Rows(src, len, total, o.h, pen, rows, row, x, width);
    float y;
    if (set == 0) y = ((rows - 1) * 0.5 - row) * 1.3 * o.h;
    else
    {
        int lenA = clamp((int)(SlotLen(k) + 0.5), 0, 48);
        float pA, tA, gA; Pen(k, lenA, 0, pA, tA, gA);
        float rowsA, rA, xA, wA; Rows(k, lenA, tA, _WSize, 0, rowsA, rA, xA, wA);
        y = -((rowsA - 1) * 0.5 + 0.55) * 1.3 * _WSize - (0.75 + row) * 1.3 * o.h;
    }
    o.c = C + o.up * y + o.rt * (x - width * 0.5 + o.adv * 0.5) * o.h;
    o.vis = Reveal(LineRev(k, set), slot, len);
    o.scat = Scatter(k, dot(o.c - o.O, r0) - lane.x);
    o.cell = Cell(g);
    return o;
}
#endif
