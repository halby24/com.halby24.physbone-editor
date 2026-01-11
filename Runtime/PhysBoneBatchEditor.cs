#if VRCSDK3_AVATARS
using System;
using nadena.dev.ndmf;
using UnityEngine;
using VRC.Dynamics;
using VRC.SDK3.Dynamics.PhysBone.Components;

namespace Halby24.PhysBoneEditor
{
    /// <summary>
    /// 同一GameObject上の複数のVRCPhysBoneを一括編集するコンポーネント
    /// INDMFEditorOnlyを実装しビルド時に自動削除される
    /// </summary>
    [AddComponentMenu("Halby24/PhysBone Batch Editor")]
    [DisallowMultipleComponent]
    public class PhysBoneBatchEditor : MonoBehaviour, INDMFEditorOnly
    {
        // === パラメータ設定構造体 ===

        [Serializable]
        public struct FloatParam
        {
            public bool enabled;
            public float value;
        }

        [Serializable]
        public struct CurveParam
        {
            public bool enabled;
            public float value;
            public bool useCurve;
            public AnimationCurve curve;
        }

        [Serializable]
        public struct BoolParam
        {
            public bool enabled;
            public bool value;
        }

        [Serializable]
        public struct IntegrationTypeParam
        {
            public bool enabled;
            public VRCPhysBoneBase.IntegrationType value;
        }

        [Serializable]
        public struct ImmobileTypeParam
        {
            public bool enabled;
            public VRCPhysBoneBase.ImmobileType value;
        }

        [Serializable]
        public struct LimitTypeParam
        {
            public bool enabled;
            public VRCPhysBoneBase.LimitType value;
        }

        [Serializable]
        public struct AdvancedBoolParam
        {
            public bool enabled;
            public VRCPhysBoneBase.AdvancedBool value;
        }

        // === Forces セクション ===
        [Header("Forces")]
        public IntegrationTypeParam integrationType;
        public CurveParam pull;
        public CurveParam spring;
        public CurveParam stiffness;
        public CurveParam gravity;
        public CurveParam gravityFalloff;
        public ImmobileTypeParam immobileType;
        public CurveParam immobile;

        // === Limits セクション ===
        [Header("Limits")]
        public LimitTypeParam limitType;
        public CurveParam maxAngleX;
        public CurveParam maxAngleZ;
        public FloatParam limitRotationX;
        public FloatParam limitRotationY;
        public FloatParam limitRotationZ;

        // === Collision セクション ===
        [Header("Collision")]
        public CurveParam radius;
        public AdvancedBoolParam allowCollision;

        // === Stretch & Squish セクション ===
        [Header("Stretch & Squish")]
        public CurveParam stretchMotion;
        public CurveParam maxStretch;
        public CurveParam maxSquish;

        // === Grab & Pose セクション ===
        [Header("Grab & Pose")]
        public AdvancedBoolParam allowGrabbing;
        public AdvancedBoolParam allowPosing;
        public FloatParam grabMovement;
        public BoolParam snapToHand;

        // === Options セクション ===
        [Header("Options")]
        public BoolParam isAnimated;
        public BoolParam resetWhenDisabled;

        /// <summary>
        /// 対象のPhysBoneを取得
        /// </summary>
        public VRCPhysBone[] GetTargetPhysBones()
        {
            return GetComponents<VRCPhysBone>();
        }

        /// <summary>
        /// すべてのPhysBoneに設定を適用
        /// </summary>
        public void ApplyAll()
        {
            var targets = GetTargetPhysBones();
            foreach (var pb in targets)
            {
                ApplyTo(pb);
            }
        }

        /// <summary>
        /// 個別のPhysBoneに設定を適用
        /// </summary>
        public void ApplyTo(VRCPhysBone pb)
        {
            // Forces
            if (integrationType.enabled)
                pb.integrationType = integrationType.value;
            ApplyCurveParam(pb, nameof(pb.pull), nameof(pb.pullCurve), pull);
            ApplyCurveParam(pb, nameof(pb.spring), nameof(pb.springCurve), spring);
            ApplyCurveParam(pb, nameof(pb.stiffness), nameof(pb.stiffnessCurve), stiffness);
            ApplyCurveParam(pb, nameof(pb.gravity), nameof(pb.gravityCurve), gravity);
            ApplyCurveParam(pb, nameof(pb.gravityFalloff), nameof(pb.gravityFalloffCurve), gravityFalloff);
            if (immobileType.enabled)
                pb.immobileType = immobileType.value;
            ApplyCurveParam(pb, nameof(pb.immobile), nameof(pb.immobileCurve), immobile);

            // Limits
            if (limitType.enabled)
                pb.limitType = limitType.value;
            ApplyCurveParam(pb, nameof(pb.maxAngleX), nameof(pb.maxAngleXCurve), maxAngleX);
            ApplyCurveParam(pb, nameof(pb.maxAngleZ), nameof(pb.maxAngleZCurve), maxAngleZ);
            if (limitRotationX.enabled || limitRotationY.enabled || limitRotationZ.enabled)
            {
                var rot = pb.limitRotation;
                if (limitRotationX.enabled) rot.x = limitRotationX.value;
                if (limitRotationY.enabled) rot.y = limitRotationY.value;
                if (limitRotationZ.enabled) rot.z = limitRotationZ.value;
                pb.limitRotation = rot;
            }

            // Collision
            ApplyCurveParam(pb, nameof(pb.radius), nameof(pb.radiusCurve), radius);
            if (allowCollision.enabled)
                pb.allowCollision = allowCollision.value;

            // Stretch & Squish
            ApplyCurveParam(pb, nameof(pb.stretchMotion), nameof(pb.stretchMotionCurve), stretchMotion);
            ApplyCurveParam(pb, nameof(pb.maxStretch), nameof(pb.maxStretchCurve), maxStretch);
            ApplyCurveParam(pb, nameof(pb.maxSquish), nameof(pb.maxSquishCurve), maxSquish);

            // Grab & Pose
            if (allowGrabbing.enabled)
                pb.allowGrabbing = allowGrabbing.value;
            if (allowPosing.enabled)
                pb.allowPosing = allowPosing.value;
            if (grabMovement.enabled)
                pb.grabMovement = grabMovement.value;
            if (snapToHand.enabled)
                pb.snapToHand = snapToHand.value;

            // Options
            if (isAnimated.enabled)
                pb.isAnimated = isAnimated.value;
            if (resetWhenDisabled.enabled)
                pb.resetWhenDisabled = resetWhenDisabled.value;
        }

        private void ApplyCurveParam(VRCPhysBone pb, string floatFieldName, string curveFieldName, CurveParam param)
        {
            if (!param.enabled) return;

            var pbType = typeof(VRCPhysBoneBase);
            var floatField = pbType.GetField(floatFieldName);
            var curveField = pbType.GetField(curveFieldName);

            if (floatField != null)
            {
                floatField.SetValue(pb, param.value);
            }

            if (param.useCurve && param.curve != null && curveField != null)
            {
                curveField.SetValue(pb, param.curve);
            }
        }

        /// <summary>
        /// 指定したPhysBoneから値を読み込む
        /// </summary>
        public void LoadFrom(VRCPhysBone pb)
        {
            // Forces
            integrationType = new IntegrationTypeParam { enabled = true, value = pb.integrationType };
            pull = LoadCurveParam(pb, nameof(pb.pull), nameof(pb.pullCurve));
            spring = LoadCurveParam(pb, nameof(pb.spring), nameof(pb.springCurve));
            stiffness = LoadCurveParam(pb, nameof(pb.stiffness), nameof(pb.stiffnessCurve));
            gravity = LoadCurveParam(pb, nameof(pb.gravity), nameof(pb.gravityCurve));
            gravityFalloff = LoadCurveParam(pb, nameof(pb.gravityFalloff), nameof(pb.gravityFalloffCurve));
            immobileType = new ImmobileTypeParam { enabled = true, value = pb.immobileType };
            immobile = LoadCurveParam(pb, nameof(pb.immobile), nameof(pb.immobileCurve));

            // Limits
            limitType = new LimitTypeParam { enabled = true, value = pb.limitType };
            maxAngleX = LoadCurveParam(pb, nameof(pb.maxAngleX), nameof(pb.maxAngleXCurve));
            maxAngleZ = LoadCurveParam(pb, nameof(pb.maxAngleZ), nameof(pb.maxAngleZCurve));
            limitRotationX = new FloatParam { enabled = true, value = pb.limitRotation.x };
            limitRotationY = new FloatParam { enabled = true, value = pb.limitRotation.y };
            limitRotationZ = new FloatParam { enabled = true, value = pb.limitRotation.z };

            // Collision
            radius = LoadCurveParam(pb, nameof(pb.radius), nameof(pb.radiusCurve));
            allowCollision = new AdvancedBoolParam { enabled = true, value = pb.allowCollision };

            // Stretch & Squish
            stretchMotion = LoadCurveParam(pb, nameof(pb.stretchMotion), nameof(pb.stretchMotionCurve));
            maxStretch = LoadCurveParam(pb, nameof(pb.maxStretch), nameof(pb.maxStretchCurve));
            maxSquish = LoadCurveParam(pb, nameof(pb.maxSquish), nameof(pb.maxSquishCurve));

            // Grab & Pose
            allowGrabbing = new AdvancedBoolParam { enabled = true, value = pb.allowGrabbing };
            allowPosing = new AdvancedBoolParam { enabled = true, value = pb.allowPosing };
            grabMovement = new FloatParam { enabled = true, value = pb.grabMovement };
            snapToHand = new BoolParam { enabled = true, value = pb.snapToHand };

            // Options
            isAnimated = new BoolParam { enabled = true, value = pb.isAnimated };
            resetWhenDisabled = new BoolParam { enabled = true, value = pb.resetWhenDisabled };
        }

        private CurveParam LoadCurveParam(VRCPhysBone pb, string floatFieldName, string curveFieldName)
        {
            var pbType = typeof(VRCPhysBoneBase);
            var floatField = pbType.GetField(floatFieldName);
            var curveField = pbType.GetField(curveFieldName);

            var param = new CurveParam { enabled = true };

            if (floatField != null)
            {
                param.value = (float)floatField.GetValue(pb);
            }

            if (curveField != null)
            {
                var curve = curveField.GetValue(pb) as AnimationCurve;
                if (curve != null && curve.keys.Length > 0)
                {
                    param.useCurve = true;
                    param.curve = new AnimationCurve(curve.keys);
                }
            }

            return param;
        }
    }
}
#endif
