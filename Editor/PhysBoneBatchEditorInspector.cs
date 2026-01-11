#if VRCSDK3_AVATARS
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Dynamics.PhysBone.Components;

namespace Halby24.PhysBoneEditor
{
    [CustomEditor(typeof(PhysBoneBatchEditor))]
    public class PhysBoneBatchEditorInspector : Editor
    {
        // セクションのフォールド状態
        private bool _forcesFoldout = true;
        private bool _limitsFoldout = true;
        private bool _collisionFoldout = true;
        private bool _stretchFoldout = true;
        private bool _grabFoldout = true;
        private bool _optionsFoldout = true;

        // SerializedProperties - Forces
        private SerializedProperty _integrationType;
        private SerializedProperty _pull;
        private SerializedProperty _spring;
        private SerializedProperty _stiffness;
        private SerializedProperty _gravity;
        private SerializedProperty _gravityFalloff;
        private SerializedProperty _immobileType;
        private SerializedProperty _immobile;

        // SerializedProperties - Limits
        private SerializedProperty _limitType;
        private SerializedProperty _maxAngleX;
        private SerializedProperty _maxAngleZ;
        private SerializedProperty _limitRotationX;
        private SerializedProperty _limitRotationY;
        private SerializedProperty _limitRotationZ;

        // SerializedProperties - Collision
        private SerializedProperty _radius;
        private SerializedProperty _allowCollision;

        // SerializedProperties - Stretch
        private SerializedProperty _stretchMotion;
        private SerializedProperty _maxStretch;
        private SerializedProperty _maxSquish;

        // SerializedProperties - Grab
        private SerializedProperty _allowGrabbing;
        private SerializedProperty _allowPosing;
        private SerializedProperty _grabMovement;
        private SerializedProperty _snapToHand;

        // SerializedProperties - Options
        private SerializedProperty _isAnimated;
        private SerializedProperty _resetWhenDisabled;

        private void OnEnable()
        {
            // Forces
            _integrationType = serializedObject.FindProperty("integrationType");
            _pull = serializedObject.FindProperty("pull");
            _spring = serializedObject.FindProperty("spring");
            _stiffness = serializedObject.FindProperty("stiffness");
            _gravity = serializedObject.FindProperty("gravity");
            _gravityFalloff = serializedObject.FindProperty("gravityFalloff");
            _immobileType = serializedObject.FindProperty("immobileType");
            _immobile = serializedObject.FindProperty("immobile");

            // Limits
            _limitType = serializedObject.FindProperty("limitType");
            _maxAngleX = serializedObject.FindProperty("maxAngleX");
            _maxAngleZ = serializedObject.FindProperty("maxAngleZ");
            _limitRotationX = serializedObject.FindProperty("limitRotationX");
            _limitRotationY = serializedObject.FindProperty("limitRotationY");
            _limitRotationZ = serializedObject.FindProperty("limitRotationZ");

            // Collision
            _radius = serializedObject.FindProperty("radius");
            _allowCollision = serializedObject.FindProperty("allowCollision");

            // Stretch
            _stretchMotion = serializedObject.FindProperty("stretchMotion");
            _maxStretch = serializedObject.FindProperty("maxStretch");
            _maxSquish = serializedObject.FindProperty("maxSquish");

            // Grab
            _allowGrabbing = serializedObject.FindProperty("allowGrabbing");
            _allowPosing = serializedObject.FindProperty("allowPosing");
            _grabMovement = serializedObject.FindProperty("grabMovement");
            _snapToHand = serializedObject.FindProperty("snapToHand");

            // Options
            _isAnimated = serializedObject.FindProperty("isAnimated");
            _resetWhenDisabled = serializedObject.FindProperty("resetWhenDisabled");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            var batchEditor = (PhysBoneBatchEditor)target;
            var targets = batchEditor.GetTargetPhysBones();

            // 対象PhysBone数を表示
            EditorGUILayout.HelpBox(
                $"対象PhysBone: {targets.Length}件",
                targets.Length > 0 ? MessageType.Info : MessageType.Warning
            );

            EditorGUILayout.Space();

            // === Forces セクション ===
            _forcesFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(_forcesFoldout, "Forces");
            if (_forcesFoldout)
            {
                EditorGUI.indentLevel++;
                DrawEnumParamField("Integration Type", _integrationType);
                DrawCurveParamSlider("Pull", _pull, 0f, 1f);
                DrawCurveParamSlider("Spring (Momentum)", _spring, 0f, 1f);
                DrawCurveParamSlider("Stiffness", _stiffness, 0f, 1f);
                DrawCurveParamSlider("Gravity", _gravity, -1f, 1f);
                DrawCurveParamSlider("Gravity Falloff", _gravityFalloff, 0f, 1f);
                DrawEnumParamField("Immobile Type", _immobileType);
                DrawCurveParamSlider("Immobile", _immobile, 0f, 1f);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            // === Limits セクション ===
            _limitsFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(_limitsFoldout, "Limits");
            if (_limitsFoldout)
            {
                EditorGUI.indentLevel++;
                DrawEnumParamField("Limit Type", _limitType);
                DrawCurveParamSlider("Max Angle X", _maxAngleX, 0f, 180f);
                DrawCurveParamSlider("Max Angle Z", _maxAngleZ, 0f, 180f);
                DrawFloatParamSlider("Limit Rotation X", _limitRotationX, -180f, 180f);
                DrawFloatParamSlider("Limit Rotation Y", _limitRotationY, -180f, 180f);
                DrawFloatParamSlider("Limit Rotation Z", _limitRotationZ, -180f, 180f);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            // === Collision セクション ===
            _collisionFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(_collisionFoldout, "Collision");
            if (_collisionFoldout)
            {
                EditorGUI.indentLevel++;
                DrawCurveParamField("Radius", _radius);  // radiusは範囲なし
                DrawEnumParamField("Allow Collision", _allowCollision);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            // === Stretch & Squish セクション ===
            _stretchFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(_stretchFoldout, "Stretch & Squish");
            if (_stretchFoldout)
            {
                EditorGUI.indentLevel++;
                DrawCurveParamSlider("Stretch Motion", _stretchMotion, 0f, 1f);
                DrawCurveParamSlider("Max Stretch", _maxStretch, 0f, 1f);
                DrawCurveParamSlider("Max Squish", _maxSquish, 0f, 1f);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            // === Grab & Pose セクション ===
            _grabFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(_grabFoldout, "Grab & Pose");
            if (_grabFoldout)
            {
                EditorGUI.indentLevel++;
                DrawEnumParamField("Allow Grabbing", _allowGrabbing);
                DrawEnumParamField("Allow Posing", _allowPosing);
                DrawFloatParamSlider("Grab Movement", _grabMovement, 0f, 1f);
                DrawBoolParamField("Snap To Hand", _snapToHand);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            // === Options セクション ===
            _optionsFoldout = EditorGUILayout.BeginFoldoutHeaderGroup(_optionsFoldout, "Options");
            if (_optionsFoldout)
            {
                EditorGUI.indentLevel++;
                DrawBoolParamField("Is Animated", _isAnimated);
                DrawBoolParamField("Reset When Disabled", _resetWhenDisabled);
                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndFoldoutHeaderGroup();

            EditorGUILayout.Space();

            // === 値を読み込む ===
            if (targets.Length > 0)
            {
                EditorGUILayout.LabelField("値を読み込む", EditorStyles.boldLabel);
                using (new EditorGUILayout.HorizontalScope())
                {
                    for (int i = 0; i < targets.Length; i++)
                    {
                        var pb = targets[i];
                        var label = string.IsNullOrEmpty(pb.rootTransform?.name)
                            ? $"PhysBone {i}"
                            : pb.rootTransform.name;
                        if (GUILayout.Button(label, GUILayout.Height(25)))
                        {
                            Undo.RecordObject(batchEditor, "Load from PhysBone");
                            batchEditor.LoadFrom(pb);
                            EditorUtility.SetDirty(batchEditor);
                        }
                    }
                }
            }

            EditorGUILayout.Space();

            // === 適用ボタン ===
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUI.DisabledScope(targets.Length == 0))
                {
                    if (GUILayout.Button("すべて適用", GUILayout.Height(30)))
                    {
                        foreach (var t in targets)
                        {
                            Undo.RecordObject(t, "Apply PhysBone Batch Edit");
                        }
                        batchEditor.ApplyAll();
                        foreach (var t in targets)
                        {
                            EditorUtility.SetDirty(t);
                        }
                    }
                }

                if (GUILayout.Button("選択をリセット", GUILayout.Height(30)))
                {
                    ResetAllParams();
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        /// <summary>
        /// CurveParam用のUIを描画（スライダーなし）
        /// </summary>
        private void DrawCurveParamField(string label, SerializedProperty prop)
        {
            var enabled = prop.FindPropertyRelative("enabled");
            var value = prop.FindPropertyRelative("value");
            var useCurve = prop.FindPropertyRelative("useCurve");
            var curve = prop.FindPropertyRelative("curve");

            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(
                    label,
                    enabled.boolValue,
                    GUILayout.Width(150)
                );

                using (new EditorGUI.DisabledScope(!enabled.boolValue))
                {
                    value.floatValue = EditorGUILayout.FloatField(value.floatValue);

                    var curveLabel = useCurve.boolValue ? "C" : "-";
                    if (GUILayout.Button(curveLabel, GUILayout.Width(25)))
                    {
                        useCurve.boolValue = !useCurve.boolValue;
                    }
                }
            }

            if (enabled.boolValue && useCurve.boolValue)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(curve, new GUIContent("Curve"));
                EditorGUI.indentLevel--;
            }
        }

        /// <summary>
        /// CurveParam用のUIを描画（スライダー付き）
        /// </summary>
        private void DrawCurveParamSlider(string label, SerializedProperty prop, float min, float max)
        {
            var enabled = prop.FindPropertyRelative("enabled");
            var value = prop.FindPropertyRelative("value");
            var useCurve = prop.FindPropertyRelative("useCurve");
            var curve = prop.FindPropertyRelative("curve");

            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(
                    label,
                    enabled.boolValue,
                    GUILayout.Width(150)
                );

                using (new EditorGUI.DisabledScope(!enabled.boolValue))
                {
                    value.floatValue = EditorGUILayout.Slider(value.floatValue, min, max);

                    var curveLabel = useCurve.boolValue ? "C" : "-";
                    if (GUILayout.Button(curveLabel, GUILayout.Width(25)))
                    {
                        useCurve.boolValue = !useCurve.boolValue;
                    }
                }
            }

            if (enabled.boolValue && useCurve.boolValue)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(curve, new GUIContent("Curve"));
                EditorGUI.indentLevel--;
            }
        }

        /// <summary>
        /// FloatParam用のUIを描画（スライダーなし）
        /// </summary>
        private void DrawFloatParamField(string label, SerializedProperty prop)
        {
            var enabled = prop.FindPropertyRelative("enabled");
            var value = prop.FindPropertyRelative("value");

            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(
                    label,
                    enabled.boolValue,
                    GUILayout.Width(150)
                );

                using (new EditorGUI.DisabledScope(!enabled.boolValue))
                {
                    value.floatValue = EditorGUILayout.FloatField(value.floatValue);
                }
            }
        }

        /// <summary>
        /// FloatParam用のUIを描画（スライダー付き）
        /// </summary>
        private void DrawFloatParamSlider(string label, SerializedProperty prop, float min, float max)
        {
            var enabled = prop.FindPropertyRelative("enabled");
            var value = prop.FindPropertyRelative("value");

            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(
                    label,
                    enabled.boolValue,
                    GUILayout.Width(150)
                );

                using (new EditorGUI.DisabledScope(!enabled.boolValue))
                {
                    value.floatValue = EditorGUILayout.Slider(value.floatValue, min, max);
                }
            }
        }

        /// <summary>
        /// Enum型パラメータ用のUIを描画
        /// </summary>
        private void DrawEnumParamField(string label, SerializedProperty prop)
        {
            var enabled = prop.FindPropertyRelative("enabled");
            var value = prop.FindPropertyRelative("value");

            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(
                    label,
                    enabled.boolValue,
                    GUILayout.Width(150)
                );

                using (new EditorGUI.DisabledScope(!enabled.boolValue))
                {
                    EditorGUILayout.PropertyField(value, GUIContent.none);
                }
            }
        }

        /// <summary>
        /// Bool型パラメータ用のUIを描画
        /// </summary>
        private void DrawBoolParamField(string label, SerializedProperty prop)
        {
            var enabled = prop.FindPropertyRelative("enabled");
            var value = prop.FindPropertyRelative("value");

            using (new EditorGUILayout.HorizontalScope())
            {
                enabled.boolValue = EditorGUILayout.ToggleLeft(
                    label,
                    enabled.boolValue,
                    GUILayout.Width(150)
                );

                using (new EditorGUI.DisabledScope(!enabled.boolValue))
                {
                    value.boolValue = EditorGUILayout.Toggle(value.boolValue);
                }
            }
        }

        /// <summary>
        /// すべてのパラメータのenabledをリセット
        /// </summary>
        private void ResetAllParams()
        {
            // Forces
            ResetParamEnabled(_integrationType);
            ResetParamEnabled(_pull);
            ResetParamEnabled(_spring);
            ResetParamEnabled(_stiffness);
            ResetParamEnabled(_gravity);
            ResetParamEnabled(_gravityFalloff);
            ResetParamEnabled(_immobileType);
            ResetParamEnabled(_immobile);

            // Limits
            ResetParamEnabled(_limitType);
            ResetParamEnabled(_maxAngleX);
            ResetParamEnabled(_maxAngleZ);
            ResetParamEnabled(_limitRotationX);
            ResetParamEnabled(_limitRotationY);
            ResetParamEnabled(_limitRotationZ);

            // Collision
            ResetParamEnabled(_radius);
            ResetParamEnabled(_allowCollision);

            // Stretch
            ResetParamEnabled(_stretchMotion);
            ResetParamEnabled(_maxStretch);
            ResetParamEnabled(_maxSquish);

            // Grab
            ResetParamEnabled(_allowGrabbing);
            ResetParamEnabled(_allowPosing);
            ResetParamEnabled(_grabMovement);
            ResetParamEnabled(_snapToHand);

            // Options
            ResetParamEnabled(_isAnimated);
            ResetParamEnabled(_resetWhenDisabled);

            serializedObject.ApplyModifiedProperties();
        }

        private void ResetParamEnabled(SerializedProperty prop)
        {
            var enabled = prop.FindPropertyRelative("enabled");
            if (enabled != null)
            {
                enabled.boolValue = false;
            }
        }
    }
}
#endif
