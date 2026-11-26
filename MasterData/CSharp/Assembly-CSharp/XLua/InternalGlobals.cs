using System;
using System.Collections.Generic;
using System.Reflection;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Core.PathCore;
using DG.Tweening.Plugins.Options;
using DataSizeUnits;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Utility;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;
using XLua.LuaDLL;

namespace XLua;

public class InternalGlobals
{
	public delegate bool TryArrayGet(Type type, IntPtr L, ObjectTranslator translator, object obj, int index);

	public delegate bool TryArraySet(Type type, IntPtr L, ObjectTranslator translator, object obj, int array_idx, int obj_idx);

	private delegate void __GEN_DELEGATE0(Hash128 hash128, Vector3 data);

	private delegate void __GEN_DELEGATE1(Hash128 hash128, Quaternion data);

	private delegate void __GEN_DELEGATE2(Hash128 hash128, Bounds data);

	private delegate void __GEN_DELEGATE3(InputActionMap actionMap, string name, PrimitiveValue value, InputBinding bindingMask);

	private delegate void __GEN_DELEGATE4(InputActionAsset asset, string name, PrimitiveValue value, InputBinding bindingMask);

	private delegate int __GEN_DELEGATE5(InputActionMap actionMap, InputBinding bindingMask);

	private delegate int __GEN_DELEGATE6(InputActionMap actionMap, InputBinding bindingOverride);

	private delegate void __GEN_DELEGATE7(InputActionMap actionMap, int bindingIndex, InputBinding bindingOverride);

	private delegate void __GEN_DELEGATE8(IInputActionCollection2 actions);

	private delegate void __GEN_DELEGATE9(InputActionMap actionMap, IEnumerable<InputBinding> overrides);

	private delegate void __GEN_DELEGATE10(InputActionMap actionMap, IEnumerable<InputBinding> overrides);

	private delegate int __GEN_DELEGATE11(InputActionMap actionMap, InputControl control);

	private delegate string __GEN_DELEGATE12(IInputActionCollection2 actions);

	private delegate void __GEN_DELEGATE13(IInputActionCollection2 actions, string json, bool removeExisting);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE14(Outline target, Color endValue, float duration);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE15(Outline target, float endValue, float duration);

	private delegate TweenerCore<Vector2, Vector2, VectorOptions> __GEN_DELEGATE16(Outline target, Vector2 endValue, float duration);

	private delegate TweenerCore<float, float, FloatOptions> __GEN_DELEGATE17(Slider target, float endValue, float duration, bool snapping);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE18(Light target, Color endValue, float duration);

	private delegate TweenerCore<float, float, FloatOptions> __GEN_DELEGATE19(Light target, float endValue, float duration);

	private delegate TweenerCore<float, float, FloatOptions> __GEN_DELEGATE20(Light target, float endValue, float duration);

	private delegate Tweener __GEN_DELEGATE21(LineRenderer target, Color2 startValue, Color2 endValue, float duration);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE22(Material target, Color endValue, float duration);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE23(Material target, Color endValue, string property, float duration);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE24(Material target, Color endValue, int propertyID, float duration);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE25(Material target, float endValue, float duration);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE26(Material target, float endValue, string property, float duration);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE27(Material target, float endValue, int propertyID, float duration);

	private delegate TweenerCore<float, float, FloatOptions> __GEN_DELEGATE28(Material target, float endValue, string property, float duration);

	private delegate TweenerCore<float, float, FloatOptions> __GEN_DELEGATE29(Material target, float endValue, int propertyID, float duration);

	private delegate TweenerCore<Vector2, Vector2, VectorOptions> __GEN_DELEGATE30(Material target, Vector2 endValue, float duration);

	private delegate TweenerCore<Vector2, Vector2, VectorOptions> __GEN_DELEGATE31(Material target, Vector2 endValue, string property, float duration);

	private delegate TweenerCore<Vector2, Vector2, VectorOptions> __GEN_DELEGATE32(Material target, Vector2 endValue, float duration);

	private delegate TweenerCore<Vector2, Vector2, VectorOptions> __GEN_DELEGATE33(Material target, Vector2 endValue, string property, float duration);

	private delegate TweenerCore<Vector4, Vector4, VectorOptions> __GEN_DELEGATE34(Material target, Vector4 endValue, string property, float duration);

	private delegate TweenerCore<Vector4, Vector4, VectorOptions> __GEN_DELEGATE35(Material target, Vector4 endValue, int propertyID, float duration);

	private delegate Tweener __GEN_DELEGATE36(TrailRenderer target, float toStartWidth, float toEndWidth, float duration);

	private delegate TweenerCore<float, float, FloatOptions> __GEN_DELEGATE37(TrailRenderer target, float endValue, float duration);

	private delegate Tweener __GEN_DELEGATE38(Light target, Color endValue, float duration);

	private delegate Tweener __GEN_DELEGATE39(Material target, Color endValue, float duration);

	private delegate Tweener __GEN_DELEGATE40(Material target, Color endValue, string property, float duration);

	private delegate Tweener __GEN_DELEGATE41(Material target, Color endValue, int propertyID, float duration);

	private delegate int __GEN_DELEGATE42(Material target, bool withCallbacks);

	private delegate int __GEN_DELEGATE43(Material target, bool complete);

	private delegate int __GEN_DELEGATE44(Material target);

	private delegate int __GEN_DELEGATE45(Material target, float to, bool andPlay);

	private delegate int __GEN_DELEGATE46(Material target);

	private delegate int __GEN_DELEGATE47(Material target);

	private delegate int __GEN_DELEGATE48(Material target);

	private delegate int __GEN_DELEGATE49(Material target);

	private delegate int __GEN_DELEGATE50(Material target, bool includeDelay);

	private delegate int __GEN_DELEGATE51(Material target, bool includeDelay);

	private delegate int __GEN_DELEGATE52(Material target);

	private delegate int __GEN_DELEGATE53(Material target);

	private delegate Tweener __GEN_DELEGATE54(Tweener t);

	private delegate Tweener __GEN_DELEGATE55(Tweener t, bool isRelative);

	private delegate TweenerCore<Color, Color, ColorOptions> __GEN_DELEGATE56(TweenerCore<Color, Color, ColorOptions> t, float fromAlphaValue, bool setImmediately, bool isRelative);

	private delegate TweenerCore<Vector3, Vector3, VectorOptions> __GEN_DELEGATE57(TweenerCore<Vector3, Vector3, VectorOptions> t, float fromValue, bool setImmediately, bool isRelative);

	private delegate Tweener __GEN_DELEGATE58(TweenerCore<float, float, FloatOptions> t, bool snapping);

	private delegate Tweener __GEN_DELEGATE59(TweenerCore<Vector2, Vector2, VectorOptions> t, bool snapping);

	private delegate Tweener __GEN_DELEGATE60(TweenerCore<Vector2, Vector2, VectorOptions> t, AxisConstraint axisConstraint, bool snapping);

	private delegate Tweener __GEN_DELEGATE61(TweenerCore<Vector3, Vector3, VectorOptions> t, bool snapping);

	private delegate Tweener __GEN_DELEGATE62(TweenerCore<Vector3, Vector3, VectorOptions> t, AxisConstraint axisConstraint, bool snapping);

	private delegate Tweener __GEN_DELEGATE63(TweenerCore<Vector4, Vector4, VectorOptions> t, bool snapping);

	private delegate Tweener __GEN_DELEGATE64(TweenerCore<Vector4, Vector4, VectorOptions> t, AxisConstraint axisConstraint, bool snapping);

	private delegate Tweener __GEN_DELEGATE65(TweenerCore<Quaternion, Vector3, QuaternionOptions> t, bool useShortest360Route);

	private delegate Tweener __GEN_DELEGATE66(TweenerCore<Color, Color, ColorOptions> t, bool alphaOnly);

	private delegate Tweener __GEN_DELEGATE67(TweenerCore<Rect, Rect, RectOptions> t, bool snapping);

	private delegate Tweener __GEN_DELEGATE68(TweenerCore<string, string, StringOptions> t, bool richTextEnabled, ScrambleMode scrambleMode, string scrambleChars);

	private delegate Tweener __GEN_DELEGATE69(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t, bool snapping);

	private delegate Tweener __GEN_DELEGATE70(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions> t, AxisConstraint axisConstraint, bool snapping);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE71(TweenerCore<Vector3, Path, PathOptions> t, AxisConstraint lockPosition, AxisConstraint lockRotation);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE72(TweenerCore<Vector3, Path, PathOptions> t, bool closePath, AxisConstraint lockPosition, AxisConstraint lockRotation);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE73(TweenerCore<Vector3, Path, PathOptions> t, Vector3 lookAtPosition, Vector3? forwardDirection, Vector3? up);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE74(TweenerCore<Vector3, Path, PathOptions> t, Vector3 lookAtPosition, bool stableZRotation);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE75(TweenerCore<Vector3, Path, PathOptions> t, Transform lookAtTransform, Vector3? forwardDirection, Vector3? up);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE76(TweenerCore<Vector3, Path, PathOptions> t, Transform lookAtTransform, bool stableZRotation);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE77(TweenerCore<Vector3, Path, PathOptions> t, float lookAhead, Vector3? forwardDirection, Vector3? up);

	private delegate TweenerCore<Vector3, Path, PathOptions> __GEN_DELEGATE78(TweenerCore<Vector3, Path, PathOptions> t, float lookAhead, bool stableZRotation);

	private delegate string __GEN_DELEGATE79(Unit unit);

	private delegate string __GEN_DELEGATE80(string format, object[] args);

	private delegate Vector2 __GEN_DELEGATE81(LSelectable lSel);

	public static byte[] strBuff;

	public static LuaStringCache stringsCache;

	public static volatile TryArrayGet genTryArrayGetPtr;

	public static volatile TryArraySet genTryArraySetPtr;

	public static volatile ObjectTranslatorPool objectTranslatorPool;

	public static volatile int LUA_REGISTRYINDEX;

	public static volatile Dictionary<string, string> supportOp;

	public static volatile Dictionary<Type, IEnumerable<MethodInfo>> extensionMethodMap;

	public static volatile lua_CSFunction LazyReflectionWrap;

	public static void EnsureStringBuffer(int length)
	{
		if (strBuff.Length < length)
		{
			strBuff = new byte[Math.Max(strBuff.Length * 2, length)];
		}
	}

	static InternalGlobals()
	{
		strBuff = new byte[1024];
		stringsCache = new LuaStringCache(100);
		genTryArrayGetPtr = null;
		genTryArraySetPtr = null;
		objectTranslatorPool = new ObjectTranslatorPool();
		LUA_REGISTRYINDEX = -10000;
		supportOp = new Dictionary<string, string>
		{
			{ "op_Addition", "__add" },
			{ "op_Subtraction", "__sub" },
			{ "op_Multiply", "__mul" },
			{ "op_Division", "__div" },
			{ "op_Equality", "__eq" },
			{ "op_UnaryNegation", "__unm" },
			{ "op_LessThan", "__lt" },
			{ "op_LessThanOrEqual", "__le" },
			{ "op_Modulus", "__mod" },
			{ "op_BitwiseAnd", "__band" },
			{ "op_BitwiseOr", "__bor" },
			{ "op_ExclusiveOr", "__bxor" },
			{ "op_OnesComplement", "__bnot" },
			{ "op_LeftShift", "__shl" },
			{ "op_RightShift", "__shr" }
		};
		extensionMethodMap = null;
		LazyReflectionWrap = Utils.LazyReflectionCall;
		extensionMethodMap = new Dictionary<Type, IEnumerable<MethodInfo>>
		{
			{
				typeof(Hash128),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE0(Hash128Extension.Append).Method,
					new __GEN_DELEGATE1(Hash128Extension.Append).Method,
					new __GEN_DELEGATE2(Hash128Extension.Append).Method
				}
			},
			{
				typeof(InputActionMap),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE3(InputActionRebindingExtensions.ApplyParameterOverride).Method,
					new __GEN_DELEGATE5(InputActionRebindingExtensions.GetBindingIndex).Method,
					new __GEN_DELEGATE6(InputActionRebindingExtensions.ApplyBindingOverride).Method,
					new __GEN_DELEGATE7(InputActionRebindingExtensions.ApplyBindingOverride).Method,
					new __GEN_DELEGATE9(InputActionRebindingExtensions.ApplyBindingOverrides).Method,
					new __GEN_DELEGATE10(InputActionRebindingExtensions.RemoveBindingOverrides).Method,
					new __GEN_DELEGATE11(InputActionRebindingExtensions.ApplyBindingOverridesOnMatchingControls).Method
				}
			},
			{
				typeof(InputActionAsset),
				new List<MethodInfo> { new __GEN_DELEGATE4(InputActionRebindingExtensions.ApplyParameterOverride).Method }
			},
			{
				typeof(IInputActionCollection2),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE8(InputActionRebindingExtensions.RemoveAllBindingOverrides).Method,
					new __GEN_DELEGATE12(InputActionRebindingExtensions.SaveBindingOverridesAsJson).Method,
					new __GEN_DELEGATE13(InputActionRebindingExtensions.LoadBindingOverridesFromJson).Method
				}
			},
			{
				typeof(Outline),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE14(DOTweenModuleUI.DOColor).Method,
					new __GEN_DELEGATE15(DOTweenModuleUI.DOFade).Method,
					new __GEN_DELEGATE16(DOTweenModuleUI.DOScale).Method
				}
			},
			{
				typeof(Slider),
				new List<MethodInfo> { new __GEN_DELEGATE17(DOTweenModuleUI.DOValue).Method }
			},
			{
				typeof(Light),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE18(ShortcutExtensions.DOColor).Method,
					new __GEN_DELEGATE19(ShortcutExtensions.DOIntensity).Method,
					new __GEN_DELEGATE20(ShortcutExtensions.DOShadowStrength).Method,
					new __GEN_DELEGATE38(ShortcutExtensions.DOBlendableColor).Method
				}
			},
			{
				typeof(LineRenderer),
				new List<MethodInfo> { new __GEN_DELEGATE21(ShortcutExtensions.DOColor).Method }
			},
			{
				typeof(Material),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE22(ShortcutExtensions.DOColor).Method,
					new __GEN_DELEGATE23(ShortcutExtensions.DOColor).Method,
					new __GEN_DELEGATE24(ShortcutExtensions.DOColor).Method,
					new __GEN_DELEGATE25(ShortcutExtensions.DOFade).Method,
					new __GEN_DELEGATE26(ShortcutExtensions.DOFade).Method,
					new __GEN_DELEGATE27(ShortcutExtensions.DOFade).Method,
					new __GEN_DELEGATE28(ShortcutExtensions.DOFloat).Method,
					new __GEN_DELEGATE29(ShortcutExtensions.DOFloat).Method,
					new __GEN_DELEGATE30(ShortcutExtensions.DOOffset).Method,
					new __GEN_DELEGATE31(ShortcutExtensions.DOOffset).Method,
					new __GEN_DELEGATE32(ShortcutExtensions.DOTiling).Method,
					new __GEN_DELEGATE33(ShortcutExtensions.DOTiling).Method,
					new __GEN_DELEGATE34(ShortcutExtensions.DOVector).Method,
					new __GEN_DELEGATE35(ShortcutExtensions.DOVector).Method,
					new __GEN_DELEGATE39(ShortcutExtensions.DOBlendableColor).Method,
					new __GEN_DELEGATE40(ShortcutExtensions.DOBlendableColor).Method,
					new __GEN_DELEGATE41(ShortcutExtensions.DOBlendableColor).Method,
					new __GEN_DELEGATE42(ShortcutExtensions.DOComplete).Method,
					new __GEN_DELEGATE43(ShortcutExtensions.DOKill).Method,
					new __GEN_DELEGATE44(ShortcutExtensions.DOFlip).Method,
					new __GEN_DELEGATE45(ShortcutExtensions.DOGoto).Method,
					new __GEN_DELEGATE46(ShortcutExtensions.DOPause).Method,
					new __GEN_DELEGATE47(ShortcutExtensions.DOPlay).Method,
					new __GEN_DELEGATE48(ShortcutExtensions.DOPlayBackwards).Method,
					new __GEN_DELEGATE49(ShortcutExtensions.DOPlayForward).Method,
					new __GEN_DELEGATE50(ShortcutExtensions.DORestart).Method,
					new __GEN_DELEGATE51(ShortcutExtensions.DORewind).Method,
					new __GEN_DELEGATE52(ShortcutExtensions.DOSmoothRewind).Method,
					new __GEN_DELEGATE53(ShortcutExtensions.DOTogglePause).Method
				}
			},
			{
				typeof(TrailRenderer),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE36(ShortcutExtensions.DOResize).Method,
					new __GEN_DELEGATE37(ShortcutExtensions.DOTime).Method
				}
			},
			{
				typeof(Tweener),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE54(TweenSettingsExtensions.From).Method,
					new __GEN_DELEGATE55(TweenSettingsExtensions.From).Method
				}
			},
			{
				typeof(TweenerCore<Color, Color, ColorOptions>),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE56(TweenSettingsExtensions.From).Method,
					new __GEN_DELEGATE66(TweenSettingsExtensions.SetOptions).Method
				}
			},
			{
				typeof(TweenerCore<Vector3, Vector3, VectorOptions>),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE57(TweenSettingsExtensions.From).Method,
					new __GEN_DELEGATE61(TweenSettingsExtensions.SetOptions).Method,
					new __GEN_DELEGATE62(TweenSettingsExtensions.SetOptions).Method
				}
			},
			{
				typeof(TweenerCore<float, float, FloatOptions>),
				new List<MethodInfo> { new __GEN_DELEGATE58(TweenSettingsExtensions.SetOptions).Method }
			},
			{
				typeof(TweenerCore<Vector2, Vector2, VectorOptions>),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE59(TweenSettingsExtensions.SetOptions).Method,
					new __GEN_DELEGATE60(TweenSettingsExtensions.SetOptions).Method
				}
			},
			{
				typeof(TweenerCore<Vector4, Vector4, VectorOptions>),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE63(TweenSettingsExtensions.SetOptions).Method,
					new __GEN_DELEGATE64(TweenSettingsExtensions.SetOptions).Method
				}
			},
			{
				typeof(TweenerCore<Quaternion, Vector3, QuaternionOptions>),
				new List<MethodInfo> { new __GEN_DELEGATE65(TweenSettingsExtensions.SetOptions).Method }
			},
			{
				typeof(TweenerCore<Rect, Rect, RectOptions>),
				new List<MethodInfo> { new __GEN_DELEGATE67(TweenSettingsExtensions.SetOptions).Method }
			},
			{
				typeof(TweenerCore<string, string, StringOptions>),
				new List<MethodInfo> { new __GEN_DELEGATE68(TweenSettingsExtensions.SetOptions).Method }
			},
			{
				typeof(TweenerCore<Vector3, Vector3[], Vector3ArrayOptions>),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE69(TweenSettingsExtensions.SetOptions).Method,
					new __GEN_DELEGATE70(TweenSettingsExtensions.SetOptions).Method
				}
			},
			{
				typeof(TweenerCore<Vector3, Path, PathOptions>),
				new List<MethodInfo>
				{
					new __GEN_DELEGATE71(TweenSettingsExtensions.SetOptions).Method,
					new __GEN_DELEGATE72(TweenSettingsExtensions.SetOptions).Method,
					new __GEN_DELEGATE73(TweenSettingsExtensions.SetLookAt).Method,
					new __GEN_DELEGATE74(TweenSettingsExtensions.SetLookAt).Method,
					new __GEN_DELEGATE75(TweenSettingsExtensions.SetLookAt).Method,
					new __GEN_DELEGATE76(TweenSettingsExtensions.SetLookAt).Method,
					new __GEN_DELEGATE77(TweenSettingsExtensions.SetLookAt).Method,
					new __GEN_DELEGATE78(TweenSettingsExtensions.SetLookAt).Method
				}
			},
			{
				typeof(Unit),
				new List<MethodInfo> { new __GEN_DELEGATE79(DataSizeUtility.CustomUnitToString).Method }
			},
			{
				typeof(string),
				new List<MethodInfo> { new __GEN_DELEGATE80(WorldHelper.SafeFormat).Method }
			},
			{
				typeof(LSelectable),
				new List<MethodInfo> { new __GEN_DELEGATE81(GamepadUtility.GetEffectiveIndicatorSize).Method }
			}
		};
		genTryArrayGetPtr = StaticLuaCallbacks.__tryArrayGet;
		genTryArraySetPtr = StaticLuaCallbacks.__tryArraySet;
	}
}
