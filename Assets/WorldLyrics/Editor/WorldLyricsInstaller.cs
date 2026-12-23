using System.Collections.Generic;
using System.IO;
using System.Linq;
using nadena.dev.modular_avatar.core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using VRC.Dynamics;
using VRC.SDK3.Avatars.Components;
using VRC.SDK3.Avatars.ScriptableObjects;
using VRC.SDK3.Dynamics.Constraint.Components;
using VRC.SDK3.Dynamics.Contact.Components;
using VRC.SDKBase;

namespace WorldLyrics
{
    public static class WorldLyricsInstaller
    {
        public const string RootName = "World Lyrics";
        const int N = 48, K = 5, S = 4;
        const float OutSec = 1.2f, InSec = 2f;
        const float WDist = 4.5f, WOffY = 0f, HitSpan = 1.5f, HitRadius = 3f;
        const int PtrX = 1, PtrY = 11, PtrLenX = 100, PtrLenY = 101, PtrRoll = 110, PtrTrans = 111, PtrHide = 112, PtrTransB = 113;
        static readonly Vector3[] Lanes = { new Vector3(-1f, 0.3f, 0f), new Vector3(1f, 0f, 0.5f), new Vector3(-1f, -0.3f, 0.25f), new Vector3(1f, -0.6f, 0.75f) };
        static readonly string[] Comp = { "x", "y", "z", "w" };

        [MenuItem("Tools/World Lyrics/Add to Selected Avatar")]
        static void AddMenu()
        {
            var av = SelectedAvatar();
            if (av == null) { EditorUtility.DisplayDialog("World Lyrics", "Select an avatar (with a VRC Avatar Descriptor) first.", "OK"); return; }
            Debug.Log("[World Lyrics] " + Add(av));
        }

        [MenuItem("Tools/World Lyrics/Remove from Selected Avatar")]
        static void RemoveMenu()
        {
            var av = SelectedAvatar();
            if (av == null) return;
            Debug.Log("[World Lyrics] " + Remove(av));
        }

        static GameObject SelectedAvatar()
        {
            var go = Selection.activeGameObject;
            var d = go != null ? go.GetComponentInParent<VRCAvatarDescriptor>() : null;
            return d != null ? d.gameObject : null;
        }

        static string PackageDir()
        {
            var path = AssetDatabase.GetAssetPath(Shader.Find("World Lyrics/World Lyrics"));
            return Path.GetDirectoryName(Path.GetDirectoryName(path)).Replace('\\', '/');
        }

        public static string Remove(GameObject av)
        {
            var root = av.transform.Find(RootName);
            if (root == null) return "nothing to remove";
            var merge = root.GetComponent<ModularAvatarMergeAnimator>();
            var folder = merge != null && merge.animator != null ? Path.GetDirectoryName(AssetDatabase.GetAssetPath(merge.animator)).Replace('\\', '/') : null;
            Undo.DestroyObjectImmediate(root.gameObject);
            if (!string.IsNullOrEmpty(folder) && folder.Contains("/Generated/")) AssetDatabase.DeleteAsset(folder);
            return "removed";
        }

        public static string Add(GameObject av)
        {
            var desc = av.GetComponent<VRCAvatarDescriptor>();
            var head = av.GetComponent<Animator>() != null ? av.GetComponent<Animator>().GetBoneTransform(HumanBodyBones.Head) : null;
            if (desc == null || head == null) return "needs a humanoid avatar with a VRC Avatar Descriptor";
            Remove(av);

            var pkg = PackageDir();
            if (!AssetDatabase.IsValidFolder(pkg + "/Generated")) AssetDatabase.CreateFolder(pkg, "Generated");
            var safe = new string(av.name.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
            var folder = AssetDatabase.GenerateUniqueAssetPath(pkg + "/Generated/" + safe);
            AssetDatabase.CreateFolder(pkg + "/Generated", Path.GetFileName(folder));

            var root = new GameObject(RootName).transform;
            Undo.RegisterCreatedObjectUndo(root.gameObject, "World Lyrics");
            root.SetParent(av.transform, false);
            var text = Child(root, "Text");
            var follow = Child(root, "Follow");
            follow.position = head.position; follow.rotation = av.transform.rotation;
            var fp = follow.gameObject.AddComponent<VRCPositionConstraint>();
            fp.Sources.Add(new VRCConstraintSource(head, 1f));
            fp.IsActive = true; fp.Locked = true;
            var fr = follow.gameObject.AddComponent<VRCRotationConstraint>();
            fr.Sources.Add(new VRCConstraintSource(head, 1f));
            fr.AffectsRotationX = false; fr.AffectsRotationZ = false;
            fr.IsActive = true;
            fr.TryBakeCurrentOffsets();
            fr.Locked = true;

            var anchors = new Transform[S];
            for (int k = 0; k < S; k++)
            {
                var an = Child(root, "Anchor" + k);
                an.position = follow.position; an.rotation = follow.rotation;
                var pc = an.gameObject.AddComponent<VRCParentConstraint>();
                pc.Sources.Add(new VRCConstraintSource(follow, 1f, Vector3.zero, Vector3.zero));
                pc.IsActive = true; pc.Locked = true; pc.FreezeToWorld = true; pc.RebakeOffsetsWhenUnfrozen = false;
                var c = new Vector3(Lanes[k].x, WOffY + Lanes[k].y, WDist + Lanes[k].z);
                Receiver(an, "Hit", c, true, 0.32f, 2 * HitSpan + 0.6f, ContactReceiver.ReceiverType.Constant, "LyrHitT" + k);
                Receiver(an, "HitL", c + new Vector3(-HitSpan, 0, 0), false, HitRadius, 0, ContactReceiver.ReceiverType.Proximity, "LyrPL" + k);
                Receiver(an, "HitR", c + new Vector3(HitSpan, 0, 0), false, HitRadius, 0, ContactReceiver.ReceiverType.Proximity, "LyrPR" + k);
                anchors[k] = an;
            }

            // A shadowless-strength directional light only forces worlds to render a depth texture (for the frosted look behind walls).
            var light = Child(text, "DepthLight").gameObject.AddComponent<Light>();
            light.transform.localRotation = Quaternion.Euler(50, -30, 0);
            light.type = LightType.Directional; light.color = Color.black; light.intensity = 0.001f;
            light.shadows = LightShadows.Hard; light.shadowStrength = 0; light.shadowResolution = UnityEngine.Rendering.LightShadowResolution.Low;
            light.renderMode = LightRenderMode.ForceVertex; light.lightmapBakeType = LightmapBakeType.Realtime;
            light.enabled = false;

            var mat = new Material(Shader.Find("World Lyrics/World Lyrics")) { name = "World Lyrics" };
            mat.SetTexture("_Atlas1", AssetDatabase.LoadAssetAtPath<Texture2D>(pkg + "/Font/WorldLyrics_Atlas1.png"));
            mat.SetTexture("_Atlas2", AssetDatabase.LoadAssetAtPath<Texture2D>(pkg + "/Font/WorldLyrics_Atlas2.png"));
            mat.SetTexture("_Meta", AssetDatabase.LoadAssetAtPath<Texture2D>(pkg + "/Font/WorldLyrics_Meta.png"));
            AssetDatabase.CreateAsset(mat, folder + "/World Lyrics.mat");
            var mesh = BuildMesh();
            AssetDatabase.CreateAsset(mesh, folder + "/World Lyrics Mesh.asset");

            var smr = text.gameObject.AddComponent<SkinnedMeshRenderer>();
            smr.sharedMesh = mesh;
            smr.rootBone = text;
            smr.bones = new[] { text }.Concat(anchors).ToArray();
            smr.sharedMaterial = mat;
            smr.localBounds = new Bounds(new Vector3(0, 1, 0), new Vector3(50, 50, 50));
            smr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            smr.receiveShadows = false;
            smr.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes;
            smr.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
            smr.probeAnchor = anchors[0];
            smr.skinnedMotionVectors = false;
            var ms = text.gameObject.AddComponent<ModularAvatarMeshSettings>();
            ms.InheritBounds = ModularAvatarMeshSettings.InheritMode.DontSet;
            ms.InheritProbeAnchor = ModularAvatarMeshSettings.InheritMode.DontSet;

            var fx = AnimatorController.CreateAnimatorControllerAtPath(folder + "/World Lyrics FX.controller");
            int layers = BuildController(fx);
            var menu = BuildMenu(folder);

            var merge = root.gameObject.AddComponent<ModularAvatarMergeAnimator>();
            merge.animator = fx;
            merge.layerType = VRCAvatarDescriptor.AnimLayerType.FX;
            merge.pathMode = MergeAnimatorPathMode.Relative;
            merge.relativePathRoot = new AvatarObjectReference(root.gameObject);
            merge.matchAvatarWriteDefaults = false;
            merge.deleteAttachedAnimator = true;

            var pars = root.gameObject.AddComponent<ModularAvatarParameters>();
            ParameterConfig P(string n, ParameterSyncType t, float def, bool saved) =>
                new ParameterConfig { nameOrPrefix = n, syncType = t, defaultValue = def, hasExplicitDefaultValue = true, saved = saved };
            pars.parameters.Add(P("LyrPtr", ParameterSyncType.Int, 0, false));
            for (int j = 0; j < K; j++) { pars.parameters.Add(P("LyrH" + j, ParameterSyncType.Int, 0, false)); pars.parameters.Add(P("LyrL" + j, ParameterSyncType.Int, 0, false)); }
            pars.parameters.Add(P("LyrWorld", ParameterSyncType.Bool, 1, true));
            pars.parameters.Add(P("LyrWall", ParameterSyncType.Bool, 0, true));
            pars.parameters.Add(P("LyrLit", ParameterSyncType.Float, 0.5f, true));

            var inst = root.gameObject.AddComponent<ModularAvatarMenuInstaller>();
            inst.menuToAppend = menu;

            AssetDatabase.SaveAssets();
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(av.scene);
            return "added to " + av.name + " (" + layers + " FX layers, assets in " + folder + ")";
        }

        static Transform Child(Transform parent, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        static void Receiver(Transform parent, string name, Vector3 pos, bool capsule, float radius, float height, ContactReceiver.ReceiverType type, string param)
        {
            var t = Child(parent, name);
            t.localPosition = pos;
            t.localRotation = capsule ? Quaternion.Euler(0, 0, 90) : Quaternion.identity;
            var r = t.gameObject.AddComponent<VRCContactReceiver>();
            r.shapeType = capsule ? ContactBase.ShapeType.Capsule : ContactBase.ShapeType.Sphere;
            r.radius = radius; r.height = height;
            r.collisionTags = new List<string> { "Head", "Torso", "Hand", "Foot", "Finger" };
            r.allowSelf = true; r.allowOthers = true; r.localOnly = false;
            r.receiverType = type; r.parameter = param;
        }

        static Mesh BuildMesh()
        {
            var pos = new List<Vector3>(); var uv0 = new List<Vector3>(); var uv1 = new List<Vector2>(); var bw = new List<BoneWeight>(); var tri = new List<int>();
            int V(Vector3 corner, Vector2 id, int bone, Vector3 p = default)
            {
                pos.Add(p); uv0.Add(corner); uv1.Add(id); bw.Add(new BoneWeight { boneIndex0 = bone, weight0 = 1 });
                return pos.Count - 1;
            }
            for (int k = 0; k < S; k++)
                for (int set = 0; set < 2; set++)
                    for (int s = 0; s < N; s++)
                    {
                        var id = new Vector2(k, s);
                        int a = V(new Vector3(0, 0, set), id, k + 1), b = V(new Vector3(1, 0, set), id, k + 1);
                        int c = V(new Vector3(1, 1, set), id, k + 1), d = V(new Vector3(0, 1, set), id, k + 1);
                        tri.AddRange(new[] { a, c, b, a, d, c });
                    }
            // Every real vertex sits on its bone, so bone-driven bounds (VRChat's local avatar) would cull the text;
            // invisible degenerate triangles at each bone's reach keep the bounds around the lyrics.
            for (int b = 0; b <= S; b++)
            {
                var lo = b == 0 ? new Vector3(-1.5f, -0.3f, -1.5f) : new Vector3(-4.5f, -3f, -1.5f);
                var hi = b == 0 ? new Vector3(1.5f, 2.6f, 1.5f) : new Vector3(4.5f, 2f, 7.5f);
                for (int c = 0; c < 8; c++)
                {
                    int v = V(Vector3.zero, new Vector2(b == 0 ? 0 : b - 1, 99), b,
                        new Vector3((c & 1) != 0 ? hi.x : lo.x, (c & 2) != 0 ? hi.y : lo.y, (c & 4) != 0 ? hi.z : lo.z));
                    tri.AddRange(new[] { v, v, v });
                }
            }
            var m = new Mesh { name = "World Lyrics" };
            m.SetVertices(pos);
            m.SetNormals(Enumerable.Repeat(Vector3.up, pos.Count).ToList());
            m.SetTangents(Enumerable.Repeat(new Vector4(0, 0, 1, 1), pos.Count).ToList());
            m.SetUVs(0, uv0); m.SetUVs(1, uv1);
            m.boneWeights = bw.ToArray();
            m.bindposes = Enumerable.Repeat(Matrix4x4.identity, S + 1).ToArray();
            m.SetTriangles(tri, 0);
            m.bounds = new Bounds(new Vector3(0, 1, 0), new Vector3(50, 50, 50));
            return m;
        }

        static VRCExpressionsMenu BuildMenu(string folder)
        {
            VRCExpressionsMenu.Control.Parameter Par(string n) => new VRCExpressionsMenu.Control.Parameter { name = n };
            var sub = ScriptableObject.CreateInstance<VRCExpressionsMenu>();
            sub.controls = new List<VRCExpressionsMenu.Control>
            {
                new VRCExpressionsMenu.Control { name = "世界歌词 Lyrics", type = VRCExpressionsMenu.Control.ControlType.Toggle, parameter = Par("LyrWorld"), value = 1 },
                new VRCExpressionsMenu.Control { name = "墙后变淡 Frost", type = VRCExpressionsMenu.Control.ControlType.Toggle, parameter = Par("LyrWall"), value = 1 },
                new VRCExpressionsMenu.Control { name = "光影融合 Lighting", type = VRCExpressionsMenu.Control.ControlType.RadialPuppet, parameter = Par(""), subParameters = new[] { Par("LyrLit") } },
            };
            AssetDatabase.CreateAsset(sub, folder + "/World Lyrics Menu.asset");
            var main = ScriptableObject.CreateInstance<VRCExpressionsMenu>();
            main.controls = new List<VRCExpressionsMenu.Control>
            {
                new VRCExpressionsMenu.Control { name = "World Lyrics", type = VRCExpressionsMenu.Control.ControlType.SubMenu, subMenu = sub, parameter = Par("") },
            };
            AssetDatabase.CreateAsset(main, folder + "/World Lyrics Root Menu.asset");
            return main;
        }

        static int BuildController(AnimatorController fx)
        {
            void P(string n, AnimatorControllerParameterType t, float def = 0) =>
                fx.AddParameter(new AnimatorControllerParameter { name = n, type = t, defaultFloat = def, defaultBool = def > 0.5f, defaultInt = (int)def });
            P("LyrPtr", AnimatorControllerParameterType.Int);
            for (int j = 0; j < K; j++) { P("LyrH" + j, AnimatorControllerParameterType.Int); P("LyrL" + j, AnimatorControllerParameterType.Int); }
            P("LyrReq", AnimatorControllerParameterType.Int);
            P("LyrBReq", AnimatorControllerParameterType.Bool); P("LyrBOut", AnimatorControllerParameterType.Bool); P("LyrMode", AnimatorControllerParameterType.Bool);
            P("LyrSpd", AnimatorControllerParameterType.Float, 1); P("LyrSpdB", AnimatorControllerParameterType.Float, 1);
            P("LyrWorld", AnimatorControllerParameterType.Bool, 1); P("LyrWall", AnimatorControllerParameterType.Bool);
            P("LyrLit", AnimatorControllerParameterType.Float, 0.5f); P("LyrOne", AnimatorControllerParameterType.Float, 1);
            P("LyrWNew", AnimatorControllerParameterType.Int, -1); P("LyrWNext", AnimatorControllerParameterType.Int);
            for (int k = 0; k < S; k++)
            {
                P("LyrHitT" + k, AnimatorControllerParameterType.Bool); P("LyrPL" + k, AnimatorControllerParameterType.Float); P("LyrPR" + k, AnimatorControllerParameterType.Float);
                P("LyrWRst" + k, AnimatorControllerParameterType.Bool);
                foreach (var h in new[] { "H1L", "H1R", "H2L", "H2R" }) P("LyrW" + k + h, AnimatorControllerParameterType.Float);
            }
            foreach (var b in new[] { "X", "Y", "PX", "PY", "A", "B", "C", "W0", "W1", "W2", "W3" })
            {
                for (int i = 0; i < N; i++) { P("Lyr" + b + "H" + i, AnimatorControllerParameterType.Float); P("Lyr" + b + "L" + i, AnimatorControllerParameterType.Float); }
                P("Lyr" + b + "N", AnimatorControllerParameterType.Float);
            }

            var clips = new Dictionary<string, AnimationClip>();
            AnimationClip Clip(string name, System.Action<AnimationClip> extra, params (string prop, float v0, float v1, float len)[] curves)
            {
                if (clips.TryGetValue(name, out var have)) return have;
                var c = new AnimationClip { name = name };
                foreach (var (prop, v0, v1, len) in curves)
                    AnimationUtility.SetEditorCurve(c, EditorCurveBinding.FloatCurve("Text", typeof(SkinnedMeshRenderer), "material." + prop),
                        len <= 0 ? new AnimationCurve(new Keyframe(0, v0), new Keyframe(1 / 60f, v0)) : AnimationCurve.Linear(0, v0, len, v1));
                extra?.Invoke(c);
                c.hideFlags = HideFlags.HideInHierarchy;
                AssetDatabase.AddObjectToAsset(c, fx);
                clips[name] = c;
                return c;
            }
            AnimationClip C(string name, params (string prop, float v0, float v1, float len)[] curves) => Clip(name, null, curves);
            System.Action<AnimationClip> Frz(int k, bool frozen) => c => AnimationUtility.SetEditorCurve(c,
                EditorCurveBinding.FloatCurve("Anchor" + k, typeof(VRCParentConstraint), "FreezeToWorld"),
                new AnimationCurve(new Keyframe(0, frozen ? 1 : 0), new Keyframe(1 / 60f, frozen ? 1 : 0)));
            System.Action<AnimationClip> DepthLightOn(bool on) => c => AnimationUtility.SetEditorCurve(c,
                EditorCurveBinding.FloatCurve("Text/DepthLight", typeof(Light), "m_Enabled"),
                new AnimationCurve(new Keyframe(0, on ? 1 : 0), new Keyframe(1 / 60f, on ? 1 : 0)));

            AnimatorStateMachine Layer(string name)
            {
                var sm = new AnimatorStateMachine { name = name, hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(sm, fx);
                fx.AddLayer(new AnimatorControllerLayer { name = name, stateMachine = sm, defaultWeight = 1 });
                return sm;
            }
            AnimatorState St(AnimatorStateMachine sm, string n, Motion m, int x, int y)
            {
                var s = sm.AddState(n, new Vector3(x, y)); s.motion = m; s.writeDefaultValues = true; return s;
            }
            AnimatorStateTransition T(AnimatorState a, AnimatorState b, float exit = -1)
            {
                var t = a.AddTransition(b); t.duration = 0; t.hasExitTime = exit >= 0; if (exit >= 0) t.exitTime = exit; return t;
            }
            VRCAvatarParameterDriver.Parameter ByteIn(string src, string dst) => new VRCAvatarParameterDriver.Parameter
            { type = VRC_AvatarParameterDriver.ChangeType.Copy, source = src, name = dst, convertRange = true, sourceMin = 0, sourceMax = 255, destMin = 1 / 256f, destMax = 1 };
            VRCAvatarParameterDriver.Parameter Speed(string dst) => new VRCAvatarParameterDriver.Parameter
            { type = VRC_AvatarParameterDriver.ChangeType.Copy, source = "LyrH0", name = dst, convertRange = true, sourceMin = 0, sourceMax = 255, destMin = 1, destMax = 1 + 255 / 32f };
            VRCAvatarParameterDriver.Parameter Cp(string src, string dst) => new VRCAvatarParameterDriver.Parameter { type = VRC_AvatarParameterDriver.ChangeType.Copy, source = src, name = dst };
            VRCAvatarParameterDriver.Parameter SetP(string n, float v) => new VRCAvatarParameterDriver.Parameter { type = VRC_AvatarParameterDriver.ChangeType.Set, name = n, value = v };
            VRCAvatarParameterDriver.Parameter AddP(string n, float v) => new VRCAvatarParameterDriver.Parameter { type = VRC_AvatarParameterDriver.ChangeType.Add, name = n, value = v };
            IEnumerable<VRCAvatarParameterDriver.Parameter> CopyBuf(string from, string to)
            {
                for (int i = 0; i < N; i++) { yield return Cp("Lyr" + from + "H" + i, "Lyr" + to + "H" + i); yield return Cp("Lyr" + from + "L" + i, "Lyr" + to + "L" + i); }
                yield return Cp("Lyr" + from + "N", "Lyr" + to + "N");
            }
            void Drive(AnimatorState s, IEnumerable<VRCAvatarParameterDriver.Parameter> ps)
            {
                var drv = s.AddStateMachineBehaviour<VRCAvatarParameterDriver>(); drv.localOnly = false; drv.parameters = ps.ToList();
            }
            void SpeedBy(AnimatorState s, string p) { s.speedParameterActive = true; s.speedParameter = p; }
            void Toggle(string layer, string param, Motion off, Motion on)
            {
                var sm = Layer(layer);
                var a = St(sm, "Off", off, 300, 0); sm.defaultState = a;
                var b = St(sm, "On", on, 300, 100);
                T(a, b).AddCondition(AnimatorConditionMode.If, 0, param);
                T(b, a).AddCondition(AnimatorConditionMode.IfNot, 0, param);
            }

            var wsm = Layer("WL Write");
            var idle = St(wsm, "Idle", null, 300, 0); wsm.defaultState = idle;
            var writes = new List<(int ptr, string name, IEnumerable<VRCAvatarParameterDriver.Parameter> ps)>();
            for (int g = 0; g * K < N; g++)
            {
                var px = new List<VRCAvatarParameterDriver.Parameter>(); var py = new List<VRCAvatarParameterDriver.Parameter>();
                for (int j = 0; j < K && g * K + j < N; j++)
                {
                    int slot = g * K + j;
                    px.Add(ByteIn("LyrH" + j, "LyrXH" + slot)); px.Add(ByteIn("LyrL" + j, "LyrXL" + slot));
                    py.Add(ByteIn("LyrH" + j, "LyrYH" + slot)); py.Add(ByteIn("LyrL" + j, "LyrYL" + slot));
                }
                writes.Add((PtrX + g, "X" + g, px));
                writes.Add((PtrY + g, "Y" + g, py));
            }
            writes.Add((PtrLenX, "LenX", new[] { ByteIn("LyrL0", "LyrXN") }));
            writes.Add((PtrLenY, "LenY", new[] { ByteIn("LyrL0", "LyrYN") }));
            writes.Add((PtrRoll, "Roll", CopyBuf("X", "PX").Concat(new[] { SetP("LyrReq", 1), Speed("LyrSpd") })));
            writes.Add((PtrTrans, "Trans", CopyBuf("X", "PX").Concat(new[] { SetP("LyrReq", 2), SetP("LyrBOut", 1), Speed("LyrSpd"), Speed("LyrSpdB") })));
            writes.Add((PtrHide, "Hide", new[] { SetP("LyrReq", 3), SetP("LyrBOut", 1), Speed("LyrSpd"), Speed("LyrSpdB") }));
            writes.Add((PtrTransB, "TransB", CopyBuf("Y", "PY").Concat(new[] { SetP("LyrBReq", 1), Speed("LyrSpdB") })));
            int row = 0;
            foreach (var (ptr, name, ps) in writes)
            {
                var s = St(wsm, name, null, 600 + (row / 40) * 250, 40 * (row % 40)); row++;
                Drive(s, ps);
                var at = wsm.AddAnyStateTransition(s); at.duration = 0; at.hasExitTime = false; at.canTransitionToSelf = false;
                at.AddCondition(AnimatorConditionMode.Equals, ptr, "LyrPtr");
                T(s, idle).AddCondition(AnimatorConditionMode.NotEqual, ptr, "LyrPtr");
            }

            var ssm = Layer("WL Show");
            var empty = St(ssm, "Empty", C("Hidden", ("_Reveal", 2, 2, 0)), 300, 0); ssm.defaultState = empty;
            var outS = St(ssm, "Out", C("Out", ("_Reveal", 1, 2, OutSec)), 300, 160); SpeedBy(outS, "LyrSpd");
            var swap = C("Swap", ("_Reveal", 2, 2, 0.05f));
            var roll = St(ssm, "Swap Roll", swap, 650, 0);
            var trans = St(ssm, "Swap Trans", swap, 650, 100);
            var clear = St(ssm, "Clear", C("Hidden", ("_Reveal", 2, 2, 0)), 650, 200);
            var inS = St(ssm, "In", C("In", ("_Reveal", 0, 1, InSec)), 650, 300); SpeedBy(inS, "LyrSpd");
            var holdS = St(ssm, "Hold", C("Hold", ("_Reveal", 1, 1, 0)), 450, 400);
            var nextSlot = new[] { Cp("LyrWNext", "LyrWNew"), AddP("LyrWNext", 1) };
            Drive(roll, CopyBuf("A", "B").Concat(CopyBuf("C", "A")).Concat(CopyBuf("PX", "C")).Concat(new[] { SetP("LyrMode", 0), SetP("LyrReq", 0) }).Concat(nextSlot));
            Drive(trans, CopyBuf("PX", "A").Concat(new[] { SetP("LyrCN", 1 / 256f), SetP("LyrMode", 1), SetP("LyrReq", 0) }).Concat(nextSlot));
            Drive(clear, new[] { SetP("LyrReq", 0), SetP("LyrWNew", -1) });
            foreach (var (req, to) in new[] { (1, roll), (2, trans), (3, clear) })
            {
                T(empty, to).AddCondition(AnimatorConditionMode.Equals, req, "LyrReq");
                T(outS, to, 1).AddCondition(AnimatorConditionMode.Equals, req, "LyrReq");
            }
            T(outS, empty, 1).AddCondition(AnimatorConditionMode.Equals, 0, "LyrReq");
            foreach (var from in new[] { holdS, inS }) T(from, outS).AddCondition(AnimatorConditionMode.NotEqual, 0, "LyrReq");
            T(roll, inS, 1); T(trans, inS, 1); T(clear, empty, 1);
            T(inS, holdS, 1);

            var bsm = Layer("WL Translation");
            var emptyB = St(bsm, "Empty", C("T Hidden", ("_TRev", 2, 2, 0)), 300, 0); bsm.defaultState = emptyB;
            var outB = St(bsm, "Out", C("T Out", ("_TRev", 1, 2, OutSec)), 300, 160); SpeedBy(outB, "LyrSpdB");
            var swapB = St(bsm, "Swap", C("T Swap", ("_TRev", 2, 2, 0.05f)), 650, 0);
            var clearB = St(bsm, "Clear", C("T Hidden", ("_TRev", 2, 2, 0)), 650, 120);
            var inB = St(bsm, "In", C("T In", ("_TRev", 0, 1, InSec)), 650, 240); SpeedBy(inB, "LyrSpdB");
            var holdB = St(bsm, "Hold", C("T Hold", ("_TRev", 1, 1, 0)), 450, 340);
            Drive(swapB, CopyBuf("PY", "B").Concat(new[] { SetP("LyrBReq", 0), SetP("LyrBOut", 0) }));
            Drive(clearB, new[] { SetP("LyrBOut", 0) });
            Drive(outB, new[] { SetP("LyrBOut", 0) });
            T(emptyB, swapB).AddCondition(AnimatorConditionMode.If, 0, "LyrBReq");
            { var t = T(emptyB, clearB); t.AddCondition(AnimatorConditionMode.If, 0, "LyrBOut"); t.AddCondition(AnimatorConditionMode.IfNot, 0, "LyrBReq"); }
            T(clearB, emptyB, 1);
            foreach (var from in new[] { holdB, inB })
            {
                T(from, outB).AddCondition(AnimatorConditionMode.If, 0, "LyrBOut");
                T(from, outB).AddCondition(AnimatorConditionMode.If, 0, "LyrBReq");
            }
            T(outB, emptyB, 1);
            T(swapB, inB, 1);
            T(inB, holdB, 1);

            Toggle("WL Mode", "LyrMode", C("Mode Roll", ("_TMode", 0, 0, 0)), C("Mode Trans", ("_TMode", 1, 1, 0)));

            {
                var sm = Layer("WL Count");
                var a = St(sm, "Count", null, 300, 0); sm.defaultState = a;
                var w = St(sm, "Wrap", null, 300, 100);
                Drive(w, new[] { SetP("LyrWNext", 0) });
                T(a, w).AddCondition(AnimatorConditionMode.Greater, S - 1, "LyrWNext");
                T(w, a, 0);
            }
            {
                var sm = Layer("WL Newest");
                for (int v = -1; v < S; v++)
                {
                    var s = St(sm, "New " + v, C("New " + v, ("_WNew", v, v, 0)), 300, 60 * (v + 1));
                    if (v == -1) sm.defaultState = s;
                    var at = sm.AddAnyStateTransition(s); at.duration = 0; at.hasExitTime = false; at.canTransitionToSelf = false;
                    at.AddCondition(AnimatorConditionMode.Equals, v, "LyrWNew");
                }
            }
            for (int k = 0; k < S; k++)
            {
                string c = Comp[k];
                var sm = Layer("WL Slot " + k);
                var sEmpty = St(sm, "Empty", Clip("Slot" + k + " Empty", Frz(k, true), ("_WRev." + c, 2, 2, 0)), 300, 0); sm.defaultState = sEmpty;
                var sTake = St(sm, "Take", Clip("Slot" + k + " Take", Frz(k, false), ("_WRev." + c, 2, 2, 0.1f)), 600, 0);
                var sIn = St(sm, "In", Clip("Slot" + k + " In", Frz(k, true), ("_WRev." + c, 0, 1, InSec)), 600, 120);
                var sHold = St(sm, "Hold", Clip("Slot" + k + " Hold", Frz(k, true), ("_WRev." + c, 1, 1, 0)), 600, 240);
                var sOut = St(sm, "Out", Clip("Slot" + k + " Out", Frz(k, true), ("_WRev." + c, 1, 2, OutSec)), 300, 240);
                Drive(sTake, CopyBuf("A", "W" + k).Concat(new[] { SetP("LyrWRst" + k, 1) }));
                T(sEmpty, sTake).AddCondition(AnimatorConditionMode.Equals, k, "LyrWNew");
                T(sOut, sTake).AddCondition(AnimatorConditionMode.Equals, k, "LyrWNew");
                T(sTake, sIn, 1);
                T(sIn, sHold, 1);
                foreach (var from in new[] { sIn, sHold })
                {
                    T(from, sOut).AddCondition(AnimatorConditionMode.Equals, (k + S - 1) % S, "LyrWNew");
                    T(from, sOut).AddCondition(AnimatorConditionMode.Equals, -1, "LyrWNew");
                }
                T(sOut, sEmpty, 1);

                var hm = Layer("WL Hit " + k);
                var r0 = ("_WR1." + c, 0f, 0f, 0f); var q0 = ("_WR2." + c, 0f, 0f, 0f);
                var hIdle = St(hm, "Idle", C("Hit" + k + " Idle", r0, q0), 300, 0); hm.defaultState = hIdle;
                var hClear = St(hm, "Clear", C("Hit" + k + " Idle", r0, q0), 300, 120);
                var hHit1 = St(hm, "Hit 1", C("Hit" + k + " 1", ("_WR1." + c, 0, 1, 1.4f), q0), 600, 0);
                var hArmed = St(hm, "Armed", C("Hit" + k + " Armed", ("_WR1." + c, 1, 1, 0), q0), 600, 120);
                var hHit2 = St(hm, "Hit 2", C("Hit" + k + " 2", ("_WR1." + c, 1, 1, 0), ("_WR2." + c, 0, 1, 1.4f)), 600, 240);
                Drive(hClear, new[] { SetP("LyrWRst" + k, 0) });
                Drive(hHit1, new[] { Cp("LyrPL" + k, "LyrW" + k + "H1L"), Cp("LyrPR" + k, "LyrW" + k + "H1R") });
                Drive(hHit2, new[] { Cp("LyrPL" + k, "LyrW" + k + "H2L"), Cp("LyrPR" + k, "LyrW" + k + "H2R") });
                T(hIdle, hClear).AddCondition(AnimatorConditionMode.If, 0, "LyrWRst" + k);
                T(hClear, hIdle, 1);
                { var t = T(hIdle, hHit1); t.AddCondition(AnimatorConditionMode.If, 0, "LyrHitT" + k); t.AddCondition(AnimatorConditionMode.IfNot, 0, "LyrWRst" + k); }
                T(hHit1, hArmed, 1).AddCondition(AnimatorConditionMode.IfNot, 0, "LyrHitT" + k);
                T(hArmed, hHit2).AddCondition(AnimatorConditionMode.If, 0, "LyrHitT" + k);
                foreach (var from in new[] { hHit1, hArmed, hHit2 }) T(from, hClear).AddCondition(AnimatorConditionMode.If, 0, "LyrWRst" + k);
            }

            Toggle("WL On", "LyrWorld", C("World Off", ("_ShowWorld", 0, 0, 0)), C("World On", ("_ShowWorld", 1, 1, 0)));
            Toggle("WL Frost", "LyrWall", Clip("Frost Off", DepthLightOn(false)), Clip("Frost On", DepthLightOn(true)));
            {
                var sm = Layer("WL Lighting");
                var bt = new BlendTree { name = "Lighting", blendType = BlendTreeType.Simple1D, blendParameter = "LyrLit", useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
                AssetDatabase.AddObjectToAsset(bt, fx);
                bt.children = new[] { new ChildMotion { motion = C("Lit 0", ("_WorldLit", 0, 0, 0)), threshold = 0, timeScale = 1 },
                                      new ChildMotion { motion = C("Lit 1", ("_WorldLit", 1, 1, 0)), threshold = 1, timeScale = 1 } };
                sm.defaultState = St(sm, "Lighting", bt, 300, 0);
            }

            var gsm = Layer("WL Glyphs");
            var gbt = new BlendTree { name = "Glyphs", blendType = BlendTreeType.Direct, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(gbt, fx);
            var kids = new List<ChildMotion>();
            var zeros = new List<(string prop, float v0, float v1, float len)>();
            void Kid(string param, string prop, float full = 256)
            {
                zeros.Add((prop, 0, 0, 0));
                kids.Add(new ChildMotion { motion = C("G " + prop, (prop, full, full, 0)), directBlendParameter = param, timeScale = 1 });
            }
            foreach (var (buf, pre, len) in new[] { ("B", "_T", "_TN"), ("W0", "_W0", "_W0N"), ("W1", "_W1", "_W1N"), ("W2", "_W2", "_W2N"), ("W3", "_W3", "_W3N") })
            {
                for (int i = 0; i < N; i++) { Kid("Lyr" + buf + "H" + i, pre + "H" + i); Kid("Lyr" + buf + "L" + i, pre + "L" + i); }
                Kid("Lyr" + buf + "N", len);
            }
            for (int k = 0; k < S; k++)
                foreach (var h in new[] { "H1L", "H1R", "H2L", "H2R" }) Kid("LyrW" + k + h, "_W" + h + "." + Comp[k], 1);
            kids.Add(new ChildMotion { motion = C("G Zero", zeros.ToArray()), directBlendParameter = "LyrOne", timeScale = 1 });
            gbt.children = kids.ToArray();
            gsm.defaultState = St(gsm, "Glyphs", gbt, 300, 0);

            if (fx.layers.Length > 0 && fx.layers[0].name == "Base Layer") fx.RemoveLayer(0);
            EditorUtility.SetDirty(fx);
            return fx.layers.Length;
        }
    }
}
