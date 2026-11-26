using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Assets.Scripts.Gameplay;
using Azur.Gameplay.FunctionModuleForbid;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.Proxy;
using Cinemachine;
using DG.Tweening;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.BattlePass;
using Lens.Gameplay.UI.Home;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Rendering.Azur;
using XLua.CSObjectWrap;
using XLua.LuaDLL;

namespace XLua;

public class ObjectTranslator
{
	public enum LOGLEVEL
	{
		NO,
		INFO,
		WARN,
		ERROR
	}

	public delegate void PushCSObject(IntPtr L, object obj);

	public delegate object GetCSObject(IntPtr L, int idx);

	public delegate void UpdateCSObject(IntPtr L, int idx, object obj);

	public delegate void GetFunc<T>(IntPtr L, int idx, out T val);

	private class IniterAdderUnityEngineVector2
	{
		static IniterAdderUnityEngineVector2()
		{
			LuaEnv.AddIniter(Init);
		}

		private static void Init(LuaEnv luaenv, ObjectTranslator translator)
		{
			translator.RegisterPushAndGetAndUpdate<Vector2>(translator.PushUnityEngineVector2, translator.Get, translator.UpdateUnityEngineVector2);
			translator.RegisterPushAndGetAndUpdate<Vector3>(translator.PushUnityEngineVector3, translator.Get, translator.UpdateUnityEngineVector3);
			translator.RegisterPushAndGetAndUpdate<Vector4>(translator.PushUnityEngineVector4, translator.Get, translator.UpdateUnityEngineVector4);
			translator.RegisterPushAndGetAndUpdate<Color>(translator.PushUnityEngineColor, translator.Get, translator.UpdateUnityEngineColor);
			translator.RegisterPushAndGetAndUpdate<Quaternion>(translator.PushUnityEngineQuaternion, translator.Get, translator.UpdateUnityEngineQuaternion);
			translator.RegisterPushAndGetAndUpdate<Ray>(translator.PushUnityEngineRay, translator.Get, translator.UpdateUnityEngineRay);
			translator.RegisterPushAndGetAndUpdate<Bounds>(translator.PushUnityEngineBounds, translator.Get, translator.UpdateUnityEngineBounds);
			translator.RegisterPushAndGetAndUpdate<Ray2D>(translator.PushUnityEngineRay2D, translator.Get, translator.UpdateUnityEngineRay2D);
			translator.RegisterPushAndGetAndUpdate<EPopperPartyEvent>(translator.PushAssetsScriptsGameplayEPopperPartyEvent, translator.Get, translator.UpdateAssetsScriptsGameplayEPopperPartyEvent);
			translator.RegisterPushAndGetAndUpdate<ForbidTagManager.EForbidType>(translator.PushLensFrameworkManagersForbidTagManagerEForbidType, translator.Get, translator.UpdateLensFrameworkManagersForbidTagManagerEForbidType);
			translator.RegisterPushAndGetAndUpdate<ForbidTagManager.EForbidTagType>(translator.PushLensFrameworkManagersForbidTagManagerEForbidTagType, translator.Get, translator.UpdateLensFrameworkManagersForbidTagManagerEForbidTagType);
			translator.RegisterPushAndGetAndUpdate<EventFlymsg>(translator.PushLensGameplayManagersEventFlymsg, translator.Get, translator.UpdateLensGameplayManagersEventFlymsg);
			translator.RegisterPushAndGetAndUpdate<ELImageLoadType>(translator.PushAzurGameplayUIELImageLoadType, translator.Get, translator.UpdateAzurGameplayUIELImageLoadType);
			translator.RegisterPushAndGetAndUpdate<EMountType>(translator.PushAzurGameplayPlayerModuleEMountType, translator.Get, translator.UpdateAzurGameplayPlayerModuleEMountType);
			translator.RegisterPushAndGetAndUpdate<EPetCatchEvent>(translator.PushLensGameplayModulesBigWorldEPetCatchEvent, translator.Get, translator.UpdateLensGameplayModulesBigWorldEPetCatchEvent);
			translator.RegisterPushAndGetAndUpdate<WorldAreaEventDefine>(translator.PushLensGameplayModulesAzurWorldAreaEventDefine, translator.Get, translator.UpdateLensGameplayModulesAzurWorldAreaEventDefine);
			translator.RegisterPushAndGetAndUpdate<EBattlePassStoreEvent>(translator.PushLensGameplayUIBattlePassEBattlePassStoreEvent, translator.Get, translator.UpdateLensGameplayUIBattlePassEBattlePassStoreEvent);
			translator.RegisterPushAndGetAndUpdate<ECollectionToolStoreEvent>(translator.PushLensGameplayUIECollectionToolStoreEvent, translator.Get, translator.UpdateLensGameplayUIECollectionToolStoreEvent);
			translator.RegisterPushAndGetAndUpdate<HomeStoreModule_Crop.EHomeCorpSetting>(translator.PushLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting, translator.Get, translator.UpdateLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting);
			translator.RegisterPushAndGetAndUpdate<EShareType>(translator.PushLensGameplayManagersEShareType, translator.Get, translator.UpdateLensGameplayManagersEShareType);
			translator.RegisterPushAndGetAndUpdate<CameraSourceType>(translator.PushUnityEngineRenderingAzurCameraSourceType, translator.Get, translator.UpdateUnityEngineRenderingAzurCameraSourceType);
			translator.RegisterPushAndGetAndUpdate<EAnimationType>(translator.PushLensGameplayManagersEAnimationType, translator.Get, translator.UpdateLensGameplayManagersEAnimationType);
			translator.RegisterPushAndGetAndUpdate<StateNotifyType>(translator.PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType, translator.Get, translator.UpdateLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType);
			translator.RegisterPushAndGetAndUpdate<EFsmStateType>(translator.PushLensGameplayModulesBigWorldEFsmStateType, translator.Get, translator.UpdateLensGameplayModulesBigWorldEFsmStateType);
			translator.RegisterPushAndGetAndUpdate<EStackElementTriggerType>(translator.PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType, translator.Get, translator.UpdateGameplayModulesBigWorldCoreEnumEStackElementTriggerType);
			translator.RegisterPushAndGetAndUpdate<EUIEventType>(translator.PushLensGameplayModulesBigWorldEUIEventType, translator.Get, translator.UpdateLensGameplayModulesBigWorldEUIEventType);
			translator.RegisterPushAndGetAndUpdate<EExternalEventType>(translator.PushLensGameplayModulesBigWorldEExternalEventType, translator.Get, translator.UpdateLensGameplayModulesBigWorldEExternalEventType);
			translator.RegisterPushAndGetAndUpdate<EBoardCastEventType>(translator.PushLensGameplayModulesBigWorldEBoardCastEventType, translator.Get, translator.UpdateLensGameplayModulesBigWorldEBoardCastEventType);
			translator.RegisterPushAndGetAndUpdate<TaskTargetChangeType>(translator.PushAzurGameplayTaskTaskTargetChangeType, translator.Get, translator.UpdateAzurGameplayTaskTaskTargetChangeType);
			translator.RegisterPushAndGetAndUpdate<TaskChangeStateType>(translator.PushAzurGameplayTaskTaskChangeStateType, translator.Get, translator.UpdateAzurGameplayTaskTaskChangeStateType);
			translator.RegisterPushAndGetAndUpdate<EWorldType>(translator.PushAzurGameplayWorldProxyEWorldType, translator.Get, translator.UpdateAzurGameplayWorldProxyEWorldType);
			translator.RegisterPushAndGetAndUpdate<EDayState>(translator.PushLensGameplayUIEDayState, translator.Get, translator.UpdateLensGameplayUIEDayState);
			translator.RegisterPushAndGetAndUpdate<ETargetState>(translator.PushLensGameplayUIETargetState, translator.Get, translator.UpdateLensGameplayUIETargetState);
			translator.RegisterPushAndGetAndUpdate<ETotalRewardState>(translator.PushLensGameplayUIETotalRewardState, translator.Get, translator.UpdateLensGameplayUIETotalRewardState);
			translator.RegisterPushAndGetAndUpdate<EMultiTeamType>(translator.PushLensGameplayUIEMultiTeamType, translator.Get, translator.UpdateLensGameplayUIEMultiTeamType);
			translator.RegisterPushAndGetAndUpdate<MultiTeamApplySrc>(translator.PushLensGameplayUIMultiTeamApplySrc, translator.Get, translator.UpdateLensGameplayUIMultiTeamApplySrc);
			translator.RegisterPushAndGetAndUpdate<EPlatform>(translator.PushLensFrameworkUtilityEPlatform, translator.Get, translator.UpdateLensFrameworkUtilityEPlatform);
			translator.RegisterPushAndGetAndUpdate<ETranslateLoadingType>(translator.PushAzurGameplayWorldProxyETranslateLoadingType, translator.Get, translator.UpdateAzurGameplayWorldProxyETranslateLoadingType);
			translator.RegisterPushAndGetAndUpdate<MovementMode>(translator.PushLensGameplayModulesBigWorldCharacterMovementMovementMode, translator.Get, translator.UpdateLensGameplayModulesBigWorldCharacterMovementMovementMode);
			translator.RegisterPushAndGetAndUpdate<RenderMode>(translator.PushUnityEngineRenderMode, translator.Get, translator.UpdateUnityEngineRenderMode);
			translator.RegisterPushAndGetAndUpdate<CameraClearFlags>(translator.PushUnityEngineCameraClearFlags, translator.Get, translator.UpdateUnityEngineCameraClearFlags);
			translator.RegisterPushAndGetAndUpdate<ObstacleAvoidanceType>(translator.PushUnityEngineAIObstacleAvoidanceType, translator.Get, translator.UpdateUnityEngineAIObstacleAvoidanceType);
			translator.RegisterPushAndGetAndUpdate<CinemachineCore.Stage>(translator.PushCinemachineCinemachineCoreStage, translator.Get, translator.UpdateCinemachineCinemachineCoreStage);
			translator.RegisterPushAndGetAndUpdate<Ease>(translator.PushDGTweeningEase, translator.Get, translator.UpdateDGTweeningEase);
			translator.RegisterPushAndGetAndUpdate<EL2CType>(translator.PushLensGameplayModulesBigWorldEL2CType, translator.Get, translator.UpdateLensGameplayModulesBigWorldEL2CType);
			translator.RegisterPushAndGetAndUpdate<EAchievementEvent>(translator.PushLensGameplayUIEAchievementEvent, translator.Get, translator.UpdateLensGameplayUIEAchievementEvent);
			translator.RegisterPushAndGetAndUpdate<EForbidModuleType>(translator.PushAzurGameplayFunctionModuleForbidEForbidModuleType, translator.Get, translator.UpdateAzurGameplayFunctionModuleForbidEForbidModuleType);
			translator.RegisterPushAndGetAndUpdate<EGamepadFocusTaskUI>(translator.PushAzurGameplayGameEventEGamepadFocusTaskUI, translator.Get, translator.UpdateAzurGameplayGameEventEGamepadFocusTaskUI);
			translator.RegisterPushAndGetAndUpdate<EMainCityLeftHudFocusEvent>(translator.PushAzurGameplayGameEventEMainCityLeftHudFocusEvent, translator.Get, translator.UpdateAzurGameplayGameEventEMainCityLeftHudFocusEvent);
		}
	}

	public MethodWrapsCache methodWrapsCache;

	public ObjectCheckers objectCheckers;

	public ObjectCasters objectCasters;

	public readonly ObjectPool objects = new ObjectPool();

	public readonly Dictionary<object, int> reverseMap = new Dictionary<object, int>(new ReferenceEqualsComparer());

	public LuaEnv luaEnv;

	public StaticLuaCallbacks metaFunctions;

	public List<Assembly> assemblies;

	private lua_CSFunction importTypeFunction;

	private lua_CSFunction loadAssemblyFunction;

	private lua_CSFunction castFunction;

	private readonly Dictionary<Type, Action<IntPtr>> delayWrap = new Dictionary<Type, Action<IntPtr>>();

	private readonly Dictionary<Type, Func<int, LuaEnv, LuaBase>> interfaceBridgeCreators = new Dictionary<Type, Func<int, LuaEnv, LuaBase>>();

	private readonly Dictionary<Type, Type> aliasCfg = new Dictionary<Type, Type>();

	private Dictionary<Type, bool> loaded_types = new Dictionary<Type, bool>();

	public int cacheRef;

	private MethodInfo[] genericAction;

	private MethodInfo[] genericFunc;

	private Dictionary<Type, Func<DelegateBridgeBase, Delegate>> delegateCreatorCache = new Dictionary<Type, Func<DelegateBridgeBase, Delegate>>();

	private Dictionary<int, WeakReference> delegate_bridges = new Dictionary<int, WeakReference>();

	private int common_array_meta = -1;

	private int common_delegate_meta = -1;

	private int enumerable_pairs_func = -1;

	private Dictionary<Type, int> typeIdMap = new Dictionary<Type, int>();

	private Dictionary<int, Type> typeMap = new Dictionary<int, Type>();

	private HashSet<Type> privateAccessibleFlags = new HashSet<Type>();

	private Dictionary<object, int> enumMap = new Dictionary<object, int>();

	private List<lua_CSFunction> fix_cs_functions = new List<lua_CSFunction>();

	private Dictionary<Type, PushCSObject> custom_push_funcs = new Dictionary<Type, PushCSObject>();

	private Dictionary<Type, GetCSObject> custom_get_funcs = new Dictionary<Type, GetCSObject>();

	private Dictionary<Type, UpdateCSObject> custom_update_funcs = new Dictionary<Type, UpdateCSObject>();

	private Dictionary<Type, Delegate> push_func_with_type;

	private Dictionary<Type, Delegate> get_func_with_type;

	private int decimal_type_id = -1;

	private static IniterAdderUnityEngineVector2 s_IniterAdderUnityEngineVector2_dumb_obj = new IniterAdderUnityEngineVector2();

	private int UnityEngineVector2_TypeID = -1;

	private int UnityEngineVector3_TypeID = -1;

	private int UnityEngineVector4_TypeID = -1;

	private int UnityEngineColor_TypeID = -1;

	private int UnityEngineQuaternion_TypeID = -1;

	private int UnityEngineRay_TypeID = -1;

	private int UnityEngineBounds_TypeID = -1;

	private int UnityEngineRay2D_TypeID = -1;

	private int AssetsScriptsGameplayEPopperPartyEvent_TypeID = -1;

	private int AssetsScriptsGameplayEPopperPartyEvent_EnumRef = -1;

	private int LensFrameworkManagersForbidTagManagerEForbidType_TypeID = -1;

	private int LensFrameworkManagersForbidTagManagerEForbidType_EnumRef = -1;

	private int LensFrameworkManagersForbidTagManagerEForbidTagType_TypeID = -1;

	private int LensFrameworkManagersForbidTagManagerEForbidTagType_EnumRef = -1;

	private int LensGameplayManagersEventFlymsg_TypeID = -1;

	private int LensGameplayManagersEventFlymsg_EnumRef = -1;

	private int AzurGameplayUIELImageLoadType_TypeID = -1;

	private int AzurGameplayUIELImageLoadType_EnumRef = -1;

	private int AzurGameplayPlayerModuleEMountType_TypeID = -1;

	private int AzurGameplayPlayerModuleEMountType_EnumRef = -1;

	private int LensGameplayModulesBigWorldEPetCatchEvent_TypeID = -1;

	private int LensGameplayModulesBigWorldEPetCatchEvent_EnumRef = -1;

	private int LensGameplayModulesAzurWorldAreaEventDefine_TypeID = -1;

	private int LensGameplayModulesAzurWorldAreaEventDefine_EnumRef = -1;

	private int LensGameplayUIBattlePassEBattlePassStoreEvent_TypeID = -1;

	private int LensGameplayUIBattlePassEBattlePassStoreEvent_EnumRef = -1;

	private int LensGameplayUIECollectionToolStoreEvent_TypeID = -1;

	private int LensGameplayUIECollectionToolStoreEvent_EnumRef = -1;

	private int LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_TypeID = -1;

	private int LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_EnumRef = -1;

	private int LensGameplayManagersEShareType_TypeID = -1;

	private int LensGameplayManagersEShareType_EnumRef = -1;

	private int UnityEngineRenderingAzurCameraSourceType_TypeID = -1;

	private int UnityEngineRenderingAzurCameraSourceType_EnumRef = -1;

	private int LensGameplayManagersEAnimationType_TypeID = -1;

	private int LensGameplayManagersEAnimationType_EnumRef = -1;

	private int LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_TypeID = -1;

	private int LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_EnumRef = -1;

	private int LensGameplayModulesBigWorldEFsmStateType_TypeID = -1;

	private int LensGameplayModulesBigWorldEFsmStateType_EnumRef = -1;

	private int GameplayModulesBigWorldCoreEnumEStackElementTriggerType_TypeID = -1;

	private int GameplayModulesBigWorldCoreEnumEStackElementTriggerType_EnumRef = -1;

	private int LensGameplayModulesBigWorldEUIEventType_TypeID = -1;

	private int LensGameplayModulesBigWorldEUIEventType_EnumRef = -1;

	private int LensGameplayModulesBigWorldEExternalEventType_TypeID = -1;

	private int LensGameplayModulesBigWorldEExternalEventType_EnumRef = -1;

	private int LensGameplayModulesBigWorldEBoardCastEventType_TypeID = -1;

	private int LensGameplayModulesBigWorldEBoardCastEventType_EnumRef = -1;

	private int AzurGameplayTaskTaskTargetChangeType_TypeID = -1;

	private int AzurGameplayTaskTaskTargetChangeType_EnumRef = -1;

	private int AzurGameplayTaskTaskChangeStateType_TypeID = -1;

	private int AzurGameplayTaskTaskChangeStateType_EnumRef = -1;

	private int AzurGameplayWorldProxyEWorldType_TypeID = -1;

	private int AzurGameplayWorldProxyEWorldType_EnumRef = -1;

	private int LensGameplayUIEDayState_TypeID = -1;

	private int LensGameplayUIEDayState_EnumRef = -1;

	private int LensGameplayUIETargetState_TypeID = -1;

	private int LensGameplayUIETargetState_EnumRef = -1;

	private int LensGameplayUIETotalRewardState_TypeID = -1;

	private int LensGameplayUIETotalRewardState_EnumRef = -1;

	private int LensGameplayUIEMultiTeamType_TypeID = -1;

	private int LensGameplayUIEMultiTeamType_EnumRef = -1;

	private int LensGameplayUIMultiTeamApplySrc_TypeID = -1;

	private int LensGameplayUIMultiTeamApplySrc_EnumRef = -1;

	private int LensFrameworkUtilityEPlatform_TypeID = -1;

	private int LensFrameworkUtilityEPlatform_EnumRef = -1;

	private int AzurGameplayWorldProxyETranslateLoadingType_TypeID = -1;

	private int AzurGameplayWorldProxyETranslateLoadingType_EnumRef = -1;

	private int LensGameplayModulesBigWorldCharacterMovementMovementMode_TypeID = -1;

	private int LensGameplayModulesBigWorldCharacterMovementMovementMode_EnumRef = -1;

	private int UnityEngineRenderMode_TypeID = -1;

	private int UnityEngineRenderMode_EnumRef = -1;

	private int UnityEngineCameraClearFlags_TypeID = -1;

	private int UnityEngineCameraClearFlags_EnumRef = -1;

	private int UnityEngineAIObstacleAvoidanceType_TypeID = -1;

	private int UnityEngineAIObstacleAvoidanceType_EnumRef = -1;

	private int CinemachineCinemachineCoreStage_TypeID = -1;

	private int CinemachineCinemachineCoreStage_EnumRef = -1;

	private int DGTweeningEase_TypeID = -1;

	private int DGTweeningEase_EnumRef = -1;

	private int LensGameplayModulesBigWorldEL2CType_TypeID = -1;

	private int LensGameplayModulesBigWorldEL2CType_EnumRef = -1;

	private int LensGameplayUIEAchievementEvent_TypeID = -1;

	private int LensGameplayUIEAchievementEvent_EnumRef = -1;

	private int AzurGameplayFunctionModuleForbidEForbidModuleType_TypeID = -1;

	private int AzurGameplayFunctionModuleForbidEForbidModuleType_EnumRef = -1;

	private int AzurGameplayGameEventEGamepadFocusTaskUI_TypeID = -1;

	private int AzurGameplayGameEventEGamepadFocusTaskUI_EnumRef = -1;

	private int AzurGameplayGameEventEMainCityLeftHudFocusEvent_TypeID = -1;

	private int AzurGameplayGameEventEMainCityLeftHudFocusEvent_EnumRef = -1;

	private static XLua_Gen_Initer_Register__ s_gen_reg_dumb_obj = new XLua_Gen_Initer_Register__();

	public int delegateCount => delegate_bridges.Count;

	private static IniterAdderUnityEngineVector2 IniterAdderUnityEngineVector2_dumb_obj => s_IniterAdderUnityEngineVector2_dumb_obj;

	private static XLua_Gen_Initer_Register__ gen_reg_dumb_obj => s_gen_reg_dumb_obj;

	public void DelayWrapLoader(Type type, Action<IntPtr> loader)
	{
		delayWrap.set_Item(type, loader);
	}

	public void AddInterfaceBridgeCreator(Type type, Func<int, LuaEnv, LuaBase> creator)
	{
		interfaceBridgeCreators.Add(type, creator);
	}

	public bool TryDelayWrapLoader(IntPtr L, Type type)
	{
		if (loaded_types.ContainsKey(type))
		{
			return true;
		}
		loaded_types.Add(type, value: true);
		LuaRef.luaL_newmetatable(L, type.FullName);
		Lua.lua_pop(L, 1);
		int num = LuaRef.lua_gettop(L);
		if (delayWrap.TryGetValue(type, out var value))
		{
			delayWrap.Remove(type);
			value(L);
		}
		else
		{
			Utils.ReflectionWrap(L, type, privateAccessibleFlags.Contains(type));
		}
		if (num != LuaRef.lua_gettop(L))
		{
			throw new Exception("top change, before:" + num + ", after:" + LuaRef.lua_gettop(L));
		}
		Type[] nestedTypes = type.GetNestedTypes(BindingFlags.Public);
		foreach (Type type2 in nestedTypes)
		{
			if (!TypeExtensions.IsGenericTypeDefinition(type2))
			{
				GetTypeId(L, type2);
			}
		}
		return true;
	}

	public void Alias(Type type, string alias)
	{
		Type type2 = FindType(alias);
		if (type2 == null)
		{
			throw new ArgumentException("Can not find " + alias);
		}
		aliasCfg.set_Item(type2, type);
	}

	private void addAssemblieByName(IEnumerable<Assembly> assemblies_usorted, string name)
	{
		foreach (Assembly item in assemblies_usorted)
		{
			if (item.FullName.StartsWith(name) && !assemblies.Contains(item))
			{
				assemblies.Add(item);
				break;
			}
		}
	}

	public ObjectTranslator(LuaEnv luaenv, IntPtr L)
	{
		assemblies = new List<Assembly>();
		assemblies.Add(Assembly.GetExecutingAssembly());
		Assembly[] array = AppDomain.CurrentDomain.GetAssemblies();
		addAssemblieByName(array, "mscorlib,");
		addAssemblieByName(array, "System,");
		addAssemblieByName(array, "System.Core,");
		Assembly[] array2 = array;
		foreach (Assembly item in array2)
		{
			if (!assemblies.Contains(item))
			{
				assemblies.Add(item);
			}
		}
		luaEnv = luaenv;
		objectCasters = new ObjectCasters(this);
		objectCheckers = new ObjectCheckers(this);
		methodWrapsCache = new MethodWrapsCache(this, objectCheckers, objectCasters);
		metaFunctions = new StaticLuaCallbacks();
		importTypeFunction = StaticLuaCallbacks.ImportType;
		loadAssemblyFunction = StaticLuaCallbacks.LoadAssembly;
		castFunction = StaticLuaCallbacks.Cast;
		Lua.lua_newtable(L);
		Lua.lua_newtable(L);
		Lua.xlua_pushasciistring(L, "__mode");
		Lua.xlua_pushasciistring(L, "v");
		LuaRef.lua_rawset(L, -3);
		LuaRef.lua_setmetatable(L, -2);
		cacheRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
		initCSharpCallLua();
	}

	private void initCSharpCallLua()
	{
	}

	private Func<DelegateBridgeBase, Delegate> getCreatorUsingGeneric(DelegateBridgeBase bridge, Type delegateType, MethodInfo delegateMethod)
	{
		Func<DelegateBridgeBase, Delegate> func = null;
		if (genericAction == null)
		{
			MethodInfo[] methods = typeof(DelegateBridge).GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			genericAction = (from m in methods
				where m.Name == "Action"
				orderby m.GetParameters().Length
				select m).ToArray();
			genericFunc = (from m in methods
				where m.Name == "Func"
				orderby m.GetParameters().Length
				select m).ToArray();
		}
		if (genericAction.Length != 5 || genericFunc.Length != 5)
		{
			return null;
		}
		ParameterInfo[] parameters = delegateMethod.GetParameters();
		if ((TypeExtensions.IsValueType(delegateMethod.ReturnType) && delegateMethod.ReturnType != typeof(void)) || parameters.Length > 4)
		{
			func = (DelegateBridgeBase x) => (Delegate)null;
		}
		else
		{
			ParameterInfo[] array = parameters;
			foreach (ParameterInfo parameterInfo in array)
			{
				if (TypeExtensions.IsValueType(parameterInfo.ParameterType) || parameterInfo.IsOut || parameterInfo.ParameterType.IsByRef)
				{
					func = (DelegateBridgeBase x) => (Delegate)null;
					break;
				}
			}
			if (func == null)
			{
				IEnumerable<Type> enumerable = parameters.Select((ParameterInfo pinfo) => pinfo.ParameterType);
				MethodInfo genericMethodInfo = null;
				if (delegateMethod.ReturnType == typeof(void))
				{
					genericMethodInfo = genericAction[parameters.Length];
				}
				else
				{
					genericMethodInfo = genericFunc[parameters.Length];
					enumerable = enumerable.Concat(new Type[1] { delegateMethod.ReturnType });
				}
				if (genericMethodInfo.IsGenericMethodDefinition)
				{
					MethodInfo methodInfo = genericMethodInfo.MakeGenericMethod(enumerable.ToArray());
					func = (DelegateBridgeBase o) => Delegate.CreateDelegate(delegateType, o, methodInfo);
				}
				else
				{
					func = (DelegateBridgeBase o) => Delegate.CreateDelegate(delegateType, o, genericMethodInfo);
				}
			}
		}
		return func;
	}

	private Delegate getDelegate(DelegateBridgeBase bridge, Type delegateType)
	{
		Delegate delegateByType = bridge.GetDelegateByType(delegateType);
		if ((object)delegateByType != null)
		{
			return delegateByType;
		}
		if (delegateType == typeof(Delegate) || delegateType == typeof(MulticastDelegate))
		{
			return null;
		}
		if (!delegateCreatorCache.TryGetValue(delegateType, out var value))
		{
			MethodInfo method = delegateType.GetMethod("Invoke");
			MethodInfo[] array = (from m in bridge.GetType().GetMethods(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public)
				where !m.IsGenericMethodDefinition && (m.Name.StartsWith("__Gen_Delegate_Imp") || m.Name == "Action")
				select m).ToArray();
			for (int num = 0; num < array.Length; num++)
			{
				if (!array[num].IsConstructor && Utils.IsParamsMatch(method, array[num]))
				{
					MethodInfo foundMethod = array[num];
					value = (DelegateBridgeBase o) => Delegate.CreateDelegate(delegateType, o, foundMethod);
					break;
				}
			}
			if (value == null)
			{
				value = getCreatorUsingGeneric(bridge, delegateType, method);
			}
			delegateCreatorCache.Add(delegateType, value);
		}
		delegateByType = value(bridge);
		if ((object)delegateByType != null)
		{
			return delegateByType;
		}
		throw new InvalidCastException("This type must add to CSharpCallLua: " + delegateType.GetFriendlyName());
	}

	public object CreateDelegateBridge(IntPtr L, Type delegateType, int idx)
	{
		LuaRef.lua_pushvalue(L, idx);
		LuaRef.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
		if (!Lua.lua_isnil(L, -1))
		{
			int key = LuaRef.xlua_tointeger(L, -1);
			Lua.lua_pop(L, 1);
			if (delegate_bridges.get_Item(key).IsAlive)
			{
				if (delegateType == null)
				{
					return delegate_bridges.get_Item(key).Target;
				}
				DelegateBridgeBase delegateBridgeBase = delegate_bridges.get_Item(key).Target as DelegateBridgeBase;
				if (delegateBridgeBase.TryGetDelegate(delegateType, out var value))
				{
					return value;
				}
				value = getDelegate(delegateBridgeBase, delegateType);
				delegateBridgeBase.AddDelegate(delegateType, value);
				return value;
			}
		}
		else
		{
			Lua.lua_pop(L, 1);
		}
		LuaRef.lua_pushvalue(L, idx);
		int num = Lua.luaL_ref(L);
		LuaRef.lua_pushvalue(L, idx);
		LuaRef.lua_pushnumber(L, num);
		LuaRef.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
		DelegateBridgeBase delegateBridgeBase2;
		try
		{
			delegateBridgeBase2 = new DelegateBridge(num, luaEnv);
		}
		catch (Exception ex)
		{
			LuaRef.lua_pushvalue(L, idx);
			LuaRef.lua_pushnil(L);
			LuaRef.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
			LuaRef.lua_pushnil(L);
			LuaRef.xlua_rawseti(L, LuaIndexes.LUA_REGISTRYINDEX, num);
			throw ex;
		}
		if (delegateType == null)
		{
			delegate_bridges.set_Item(num, new WeakReference(delegateBridgeBase2));
			return delegateBridgeBase2;
		}
		try
		{
			Delegate obj = getDelegate(delegateBridgeBase2, delegateType);
			delegateBridgeBase2.AddDelegate(delegateType, obj);
			delegate_bridges.set_Item(num, new WeakReference(delegateBridgeBase2));
			return obj;
		}
		catch (Exception ex2)
		{
			delegateBridgeBase2.Dispose();
			throw ex2;
		}
	}

	public bool AllDelegateBridgeReleased()
	{
		foreach (KeyValuePair<int, WeakReference> delegate_bridge in delegate_bridges)
		{
			if (delegate_bridge.Value.IsAlive)
			{
				return false;
			}
		}
		return true;
	}

	public void ReleaseLuaBase(IntPtr L, int reference, bool is_delegate)
	{
		if (is_delegate)
		{
			LuaRef.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, reference);
			if (Lua.lua_isnil(L, -1))
			{
				Lua.lua_pop(L, 1);
			}
			else
			{
				LuaRef.lua_pushvalue(L, -1);
				LuaRef.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
				if (LuaRef.lua_type(L, -1) == LuaTypes.LUA_TNUMBER && LuaRef.xlua_tointeger(L, -1) == reference)
				{
					Lua.lua_pop(L, 1);
					LuaRef.lua_pushnil(L);
					LuaRef.lua_rawset(L, LuaIndexes.LUA_REGISTRYINDEX);
				}
				else
				{
					Lua.lua_pop(L, 2);
				}
			}
			Lua.lua_unref(L, reference);
			delegate_bridges.Remove(reference);
		}
		else
		{
			Lua.lua_unref(L, reference);
		}
	}

	public object CreateInterfaceBridge(IntPtr L, Type interfaceType, int idx)
	{
		if (!interfaceBridgeCreators.TryGetValue(interfaceType, out var value))
		{
			throw new InvalidCastException("This type must add to CSharpCallLua: " + interfaceType);
		}
		LuaRef.lua_pushvalue(L, idx);
		return value(Lua.luaL_ref(L), luaEnv);
	}

	public void CreateArrayMetatable(IntPtr L)
	{
		Utils.BeginObjectRegister(null, L, this, 0, 0, 1, 0, common_array_meta);
		Utils.RegisterFunc(L, -2, "Length", StaticLuaCallbacks.ArrayLength);
		Utils.EndObjectRegister(null, L, this, null, null, typeof(Array), StaticLuaCallbacks.ArrayIndexer, StaticLuaCallbacks.ArrayNewIndexer);
	}

	public void CreateDelegateMetatable(IntPtr L)
	{
		Utils.BeginObjectRegister(null, L, this, 3, 0, 0, 0, common_delegate_meta);
		Utils.RegisterFunc(L, -4, "__call", StaticLuaCallbacks.DelegateCall);
		Utils.RegisterFunc(L, -4, "__add", StaticLuaCallbacks.DelegateCombine);
		Utils.RegisterFunc(L, -4, "__sub", StaticLuaCallbacks.DelegateRemove);
		Utils.EndObjectRegister(null, L, this, null, null, typeof(MulticastDelegate), null, null);
	}

	public void CreateEnumerablePairs(IntPtr L)
	{
		LuaFunction obj = luaEnv.DoString("\n                return function(obj)\n                    local isKeyValuePair\n                    local function lua_iter(cs_iter, k)\n                        if cs_iter:MoveNext() then\n                            local current = cs_iter.Current\n                            if isKeyValuePair == nil then\n                                if type(current) == 'userdata' then\n                                    local t = current:GetType()\n                                    isKeyValuePair = t.Name == 'KeyValuePair`2' and t.Namespace == 'System.Collections.Generic'\n                                 else\n                                    isKeyValuePair = false\n                                 end\n                                 --print(current, isKeyValuePair)\n                            end\n                            if isKeyValuePair then\n                                return current.Key, current.Value\n                            else\n                                return k + 1, current\n                            end\n                        end\n                    end\n                    return lua_iter, obj:GetEnumerator(), -1\n                end\n            ")[0] as LuaFunction;
		obj.push(L);
		enumerable_pairs_func = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
		obj.Dispose();
	}

	public void OpenLib(IntPtr L)
	{
		if (LuaRef.xlua_getglobal(L, "xlua") != 0)
		{
			throw new Exception("call xlua_getglobal fail!" + Lua.lua_tostring(L, -1));
		}
		Lua.xlua_pushasciistring(L, "import_type");
		Lua.lua_pushstdcallcfunction(L, importTypeFunction);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "import_generic_type");
		Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.ImportGenericType);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "cast");
		Lua.lua_pushstdcallcfunction(L, castFunction);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "load_assembly");
		Lua.lua_pushstdcallcfunction(L, loadAssemblyFunction);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "access");
		Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.XLuaAccess);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "private_accessible");
		Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.XLuaPrivateAccessible);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "metatable_operation");
		Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.XLuaMetatableOperation);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "tofunction");
		Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.ToFunction);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "get_generic_method");
		Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.GetGenericMethod);
		LuaRef.lua_rawset(L, -3);
		Lua.xlua_pushasciistring(L, "release");
		Lua.lua_pushstdcallcfunction(L, StaticLuaCallbacks.ReleaseCsObject);
		LuaRef.lua_rawset(L, -3);
		Lua.lua_pop(L, 1);
		LuaRef.lua_createtable(L, 1, 4);
		common_array_meta = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
		LuaRef.lua_createtable(L, 1, 4);
		common_delegate_meta = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
	}

	public void createFunctionMetatable(IntPtr L)
	{
		Lua.lua_newtable(L);
		Lua.xlua_pushasciistring(L, "__gc");
		Lua.lua_pushstdcallcfunction(L, metaFunctions.GcMeta);
		LuaRef.lua_rawset(L, -3);
		LuaRef.lua_pushlightuserdata(L, LuaRef.xlua_tag());
		LuaRef.lua_pushnumber(L, 1.0);
		LuaRef.lua_rawset(L, -3);
		LuaRef.lua_pushvalue(L, -1);
		int num = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
		LuaRef.lua_pushnumber(L, num);
		LuaRef.xlua_rawseti(L, -2, 1L);
		Lua.lua_pop(L, 1);
		typeIdMap.Add(typeof(lua_CSFunction), num);
	}

	public Type FindType(string className, bool isQualifiedName = false)
	{
		foreach (Assembly assembly in assemblies)
		{
			Type type = assembly.GetType(className);
			if (type != null)
			{
				return type;
			}
		}
		int num = className.IndexOf('[');
		if (num > 0 && !isQualifiedName)
		{
			string text = className.Substring(0, num + 1);
			string[] array = className.Substring(num + 1, className.Length - text.Length - 1).Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				Type type2 = FindType(array[i].Trim());
				if (type2 == null)
				{
					return null;
				}
				if (i != 0)
				{
					text += ", ";
				}
				text = text + "[" + type2.AssemblyQualifiedName + "]";
			}
			text += "]";
			return FindType(text, isQualifiedName: true);
		}
		return null;
	}

	private bool hasMethod(Type type, string methodName)
	{
		MethodInfo[] methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		for (int i = 0; i < methods.Length; i++)
		{
			if (methods[i].Name == methodName)
			{
				return true;
			}
		}
		return false;
	}

	public void collectObject(int obj_index_to_collect)
	{
		if (!objects.TryGetValue(obj_index_to_collect, out var obj))
		{
			return;
		}
		objects.Remove(obj_index_to_collect);
		if (obj == null)
		{
			return;
		}
		bool flag = TypeExtensions.IsEnum(obj.GetType());
		if ((flag ? enumMap.TryGetValue(obj, out var value) : reverseMap.TryGetValue(obj, out value)) && value == obj_index_to_collect)
		{
			if (flag)
			{
				enumMap.Remove(obj);
			}
			else
			{
				reverseMap.Remove(obj);
			}
		}
	}

	private int addObject(object obj, bool is_valuetype, bool is_enum)
	{
		int num = objects.Add(obj);
		if (is_enum)
		{
			enumMap.set_Item(obj, num);
		}
		else if (!is_valuetype)
		{
			reverseMap.set_Item(obj, num);
		}
		return num;
	}

	public object GetObject(IntPtr L, int index)
	{
		return objectCasters.GetCaster(typeof(object))(L, index, null);
	}

	public Type GetTypeOf(IntPtr L, int idx)
	{
		Type value = null;
		int num = LuaRef.xlua_gettypeid(L, idx);
		if (num != -1)
		{
			typeMap.TryGetValue(num, out value);
		}
		return value;
	}

	public bool Assignable<T>(IntPtr L, int index)
	{
		return Assignable(L, index, typeof(T));
	}

	public bool Assignable(IntPtr L, int index, Type type)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			int num = LuaRef.xlua_tocsobj_safe(L, index);
			if (num != -1 && objects.TryGetValue(num, out var obj))
			{
				if (obj is RawObject rawObject)
				{
					obj = rawObject.Target;
				}
				if (obj == null)
				{
					return !TypeExtensions.IsValueType(type);
				}
				return type.IsAssignableFrom(obj.GetType());
			}
			int num2 = LuaRef.xlua_gettypeid(L, index);
			if (num2 != -1 && typeMap.TryGetValue(num2, out var value))
			{
				return type.IsAssignableFrom(value);
			}
		}
		return objectCheckers.GetChecker(type)(L, index);
	}

	public object GetObject(IntPtr L, int index, Type type)
	{
		int num = LuaRef.xlua_tocsobj_safe(L, index);
		if (num != -1)
		{
			object obj = objects.Get(num);
			if (obj is RawObject rawObject)
			{
				return rawObject.Target;
			}
			return obj;
		}
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			int num2 = LuaRef.xlua_gettypeid(L, index);
			if (num2 != -1 && num2 == decimal_type_id)
			{
				Get(L, index, out decimal val);
				return val;
			}
			if (num2 != -1 && typeMap.TryGetValue(num2, out var value) && type.IsAssignableFrom(value) && custom_get_funcs.TryGetValue(type, out var value2))
			{
				return value2(L, index);
			}
		}
		return objectCasters.GetCaster(type)(L, index, null);
	}

	public void Get<T>(IntPtr L, int index, out T v)
	{
		if (tryGetGetFuncByType<Func<IntPtr, int, T>>(typeof(T), out var func))
		{
			v = func(L, index);
		}
		else
		{
			v = (T)GetObject(L, index, typeof(T));
		}
	}

	public void PushByType<T>(IntPtr L, T v)
	{
		if (tryGetPushFuncByType<Action<IntPtr, T>>(typeof(T), out var func))
		{
			func(L, v);
		}
		else
		{
			PushAny(L, v);
		}
	}

	public T[] GetParams<T>(IntPtr L, int index)
	{
		T[] array = new T[Math.Max(LuaRef.lua_gettop(L) - index + 1, 0)];
		for (int i = 0; i < array.Length; i++)
		{
			Get(L, index + i, out array[i]);
		}
		return array;
	}

	public Array GetParams(IntPtr L, int index, Type type)
	{
		Array array = Array.CreateInstance(type, Math.Max(LuaRef.lua_gettop(L) - index + 1, 0));
		for (int i = 0; i < array.Length; i++)
		{
			array.SetValue(GetObject(L, index + i, type), i);
		}
		return array;
	}

	public T GetDelegate<T>(IntPtr L, int index) where T : class
	{
		if (Lua.lua_isfunction(L, index))
		{
			return CreateDelegateBridge(L, typeof(T), index) as T;
		}
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			return (T)SafeGetCSObj(L, index);
		}
		return null;
	}

	public int GetTypeId(IntPtr L, Type type)
	{
		bool is_first;
		return getTypeId(L, type, out is_first);
	}

	public void PrivateAccessible(IntPtr L, Type type)
	{
		if (!privateAccessibleFlags.Contains(type))
		{
			privateAccessibleFlags.Add(type);
			if (typeIdMap.ContainsKey(type))
			{
				Utils.MakePrivateAccessible(L, type);
			}
		}
	}

	public int getTypeId(IntPtr L, Type type, out bool is_first, LOGLEVEL log_level = LOGLEVEL.WARN)
	{
		is_first = false;
		if (!typeIdMap.TryGetValue(type, out var value))
		{
			if (type.IsArray)
			{
				if (common_array_meta == -1)
				{
					throw new Exception("Fatal Exception! Array Metatable not inited!");
				}
				return common_array_meta;
			}
			if (typeof(MulticastDelegate).IsAssignableFrom(type))
			{
				if (common_delegate_meta == -1)
				{
					throw new Exception("Fatal Exception! Delegate Metatable not inited!");
				}
				TryDelayWrapLoader(L, type);
				return common_delegate_meta;
			}
			is_first = true;
			Type value2 = null;
			aliasCfg.TryGetValue(type, out value2);
			Lua.luaL_getmetatable(L, (value2 == null) ? type.FullName : value2.FullName);
			if (Lua.lua_isnil(L, -1))
			{
				Lua.lua_pop(L, 1);
				if (!TryDelayWrapLoader(L, (value2 == null) ? type : value2))
				{
					throw new Exception("Fatal: can not load metatable of type:" + type);
				}
				Lua.luaL_getmetatable(L, (value2 == null) ? type.FullName : value2.FullName);
			}
			if (typeIdMap.TryGetValue(type, out value))
			{
				Lua.lua_pop(L, 1);
			}
			else
			{
				if (TypeExtensions.IsEnum(type))
				{
					Lua.xlua_pushasciistring(L, "__band");
					Lua.lua_pushstdcallcfunction(L, metaFunctions.EnumAndMeta);
					LuaRef.lua_rawset(L, -3);
					Lua.xlua_pushasciistring(L, "__bor");
					Lua.lua_pushstdcallcfunction(L, metaFunctions.EnumOrMeta);
					LuaRef.lua_rawset(L, -3);
				}
				if (typeof(IEnumerable).IsAssignableFrom(type))
				{
					Lua.xlua_pushasciistring(L, "__pairs");
					Lua.lua_getref(L, enumerable_pairs_func);
					LuaRef.lua_rawset(L, -3);
				}
				LuaRef.lua_pushvalue(L, -1);
				value = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
				LuaRef.lua_pushnumber(L, value);
				LuaRef.xlua_rawseti(L, -2, 1L);
				Lua.lua_pop(L, 1);
				if (TypeExtensions.IsValueType(type))
				{
					typeMap.Add(value, type);
				}
				typeIdMap.Add(type, value);
			}
		}
		return value;
	}

	private void pushPrimitive(IntPtr L, object o)
	{
		if (o is sbyte || o is byte || o is short || o is ushort || o is int)
		{
			int value = Convert.ToInt32(o);
			LuaRef.xlua_pushinteger(L, value);
			return;
		}
		if (o is uint)
		{
			LuaRef.xlua_pushuint(L, (uint)o);
			return;
		}
		if (o is float || o is double)
		{
			double number = Convert.ToDouble(o);
			LuaRef.lua_pushnumber(L, number);
			return;
		}
		if (o is IntPtr)
		{
			LuaRef.lua_pushlightuserdata(L, (IntPtr)o);
			return;
		}
		if (o is char)
		{
			LuaRef.xlua_pushinteger(L, (char)o);
			return;
		}
		if (o is long)
		{
			LuaRef.lua_pushint64(L, Convert.ToInt64(o));
			return;
		}
		if (o is ulong)
		{
			LuaRef.lua_pushuint64(L, Convert.ToUInt64(o));
			return;
		}
		if (o is bool value2)
		{
			LuaRef.lua_pushboolean(L, value2);
			return;
		}
		throw new Exception("No support type " + o.GetType());
	}

	public void PushAny(IntPtr L, object o)
	{
		if (o == null)
		{
			LuaRef.lua_pushnil(L);
			return;
		}
		Type type = o.GetType();
		if (TypeExtensions.IsPrimitive(type))
		{
			pushPrimitive(L, o);
		}
		else if (o is string)
		{
			Lua.lua_pushstring(L, o as string);
		}
		else if (type == typeof(byte[]))
		{
			Lua.lua_pushstring(L, o as byte[]);
		}
		else if (o is decimal)
		{
			PushDecimal(L, (decimal)o);
		}
		else if (o is LuaBase)
		{
			((LuaBase)o).push(L);
		}
		else if (o is lua_CSFunction)
		{
			Push(L, o as lua_CSFunction);
		}
		else if (o is ValueType)
		{
			if (custom_push_funcs.TryGetValue(o.GetType(), out var value))
			{
				value(L, o);
			}
			else
			{
				Push(L, o);
			}
		}
		else
		{
			Push(L, o);
		}
	}

	public int TranslateToEnumToTop(IntPtr L, Type type, int idx)
	{
		object obj = null;
		switch (LuaRef.lua_type(L, idx))
		{
		case LuaTypes.LUA_TNUMBER:
		{
			int value2 = (int)LuaRef.lua_tonumber(L, idx);
			obj = Enum.ToObject(type, value2);
			break;
		}
		case LuaTypes.LUA_TSTRING:
		{
			string value = Lua.lua_tostring(L, idx);
			obj = Enum.Parse(type, value);
			break;
		}
		default:
			return Lua.luaL_error(L, "#1 argument must be a integer or a string");
		}
		PushAny(L, obj);
		return 1;
	}

	public void Push(IntPtr L, lua_CSFunction o)
	{
		if (Utils.IsStaticPInvokeCSFunction(o))
		{
			Lua.lua_pushstdcallcfunction(L, o);
			return;
		}
		Push(L, (object)o);
		Lua.lua_pushstdcallcfunction(L, metaFunctions.StaticCSFunctionWraper, 1);
	}

	public void Push(IntPtr L, LuaBase o)
	{
		if (o == null)
		{
			LuaRef.lua_pushnil(L);
		}
		else
		{
			o.push(L);
		}
	}

	public void Push(IntPtr L, object o)
	{
		if (o == null)
		{
			LuaRef.lua_pushnil(L);
			return;
		}
		int value = -1;
		Type type = o.GetType();
		bool isEnum = type.IsEnum;
		bool isValueType = type.IsValueType;
		bool flag = !isValueType | isEnum;
		if (!flag || !(isEnum ? enumMap.TryGetValue(o, out value) : reverseMap.TryGetValue(o, out value)) || LuaRef.xlua_tryget_cachedud(L, value, cacheRef) != 1)
		{
			int typeId = getTypeId(L, type, out var is_first);
			if (!(is_first & flag) || !(isEnum ? enumMap.TryGetValue(o, out value) : reverseMap.TryGetValue(o, out value)) || LuaRef.xlua_tryget_cachedud(L, value, cacheRef) != 1)
			{
				value = addObject(o, isValueType, isEnum);
				LuaRef.xlua_pushcsobj(L, value, typeId, flag, cacheRef);
			}
		}
	}

	public void PushObject(IntPtr L, object o, int type_id)
	{
		if (o == null)
		{
			LuaRef.lua_pushnil(L);
			return;
		}
		int value = -1;
		if (!reverseMap.TryGetValue(o, out value) || LuaRef.xlua_tryget_cachedud(L, value, cacheRef) != 1)
		{
			value = addObject(o, is_valuetype: false, is_enum: false);
			LuaRef.xlua_pushcsobj(L, value, type_id, need_cache: true, cacheRef);
		}
	}

	public void Update(IntPtr L, int index, object obj)
	{
		int num = LuaRef.xlua_tocsobj_fast(L, index);
		if (num != -1)
		{
			objects.Replace(num, obj);
			return;
		}
		if (custom_update_funcs.TryGetValue(obj.GetType(), out var value))
		{
			value(L, index, obj);
			return;
		}
		throw new Exception("can not update [" + obj?.ToString() + "]");
	}

	private object getCsObj(IntPtr L, int index, int udata)
	{
		if (udata == -1)
		{
			if (LuaRef.lua_type(L, index) != LuaTypes.LUA_TUSERDATA)
			{
				return null;
			}
			Type typeOf = GetTypeOf(L, index);
			if (typeOf == typeof(decimal))
			{
				Get(L, index, out decimal val);
				return val;
			}
			if (typeOf != null && custom_get_funcs.TryGetValue(typeOf, out var value))
			{
				return value(L, index);
			}
			return null;
		}
		if (objects.TryGetValue(udata, out var obj))
		{
			return obj;
		}
		return null;
	}

	public object SafeGetCSObj(IntPtr L, int index)
	{
		return getCsObj(L, index, LuaRef.xlua_tocsobj_safe(L, index));
	}

	public object FastGetCSObj(IntPtr L, int index)
	{
		return getCsObj(L, index, LuaRef.xlua_tocsobj_fast(L, index));
	}

	public void ReleaseCSObj(IntPtr L, int index)
	{
		int num = LuaRef.xlua_tocsobj_safe(L, index);
		if (num != -1)
		{
			object obj = objects.Replace(num, null);
			if (obj != null && reverseMap.ContainsKey(obj))
			{
				reverseMap.Remove(obj);
			}
		}
	}

	public lua_CSFunction GetFixCSFunction(int index)
	{
		return fix_cs_functions.get_Item(index);
	}

	public void PushFixCSFunction(IntPtr L, lua_CSFunction func)
	{
		if (func == null)
		{
			LuaRef.lua_pushnil(L);
			return;
		}
		LuaRef.xlua_pushinteger(L, fix_cs_functions.Count);
		fix_cs_functions.Add(func);
		Lua.lua_pushstdcallcfunction(L, metaFunctions.FixCSFunctionWraper, 1);
	}

	public object[] popValues(IntPtr L, int oldTop)
	{
		int num = LuaRef.lua_gettop(L);
		if (oldTop == num)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		for (int i = oldTop + 1; i <= num; i++)
		{
			arrayList.Add(GetObject(L, i));
		}
		LuaRef.lua_settop(L, oldTop);
		return arrayList.ToArray();
	}

	public object[] popValues(IntPtr L, int oldTop, Type[] popTypes)
	{
		int num = LuaRef.lua_gettop(L);
		if (oldTop == num)
		{
			return null;
		}
		ArrayList arrayList = new ArrayList();
		int num2 = ((popTypes[0] == typeof(void)) ? 1 : 0);
		for (int i = oldTop + 1; i <= num; i++)
		{
			arrayList.Add(GetObject(L, i, popTypes[num2]));
			num2++;
		}
		LuaRef.lua_settop(L, oldTop);
		return arrayList.ToArray();
	}

	private void registerCustomOp(Type type, PushCSObject push, GetCSObject get, UpdateCSObject update)
	{
		if (push != null)
		{
			custom_push_funcs.Add(type, push);
		}
		if (get != null)
		{
			custom_get_funcs.Add(type, get);
		}
		if (update != null)
		{
			custom_update_funcs.Add(type, update);
		}
	}

	public bool HasCustomOp(Type type)
	{
		return custom_push_funcs.ContainsKey(type);
	}

	private bool tryGetPushFuncByType<T>(Type type, out T func) where T : class
	{
		if (push_func_with_type == null)
		{
			push_func_with_type = new Dictionary<Type, Delegate>
			{
				{
					typeof(int),
					new Action<IntPtr, int>(LuaRef.xlua_pushinteger)
				},
				{
					typeof(double),
					new Action<IntPtr, double>(LuaRef.lua_pushnumber)
				},
				{
					typeof(string),
					new Action<IntPtr, string>(Lua.lua_pushstring)
				},
				{
					typeof(byte[]),
					new Action<IntPtr, byte[]>(Lua.lua_pushstring)
				},
				{
					typeof(bool),
					new Action<IntPtr, bool>(LuaRef.lua_pushboolean)
				},
				{
					typeof(long),
					new Action<IntPtr, long>(LuaRef.lua_pushint64)
				},
				{
					typeof(ulong),
					new Action<IntPtr, ulong>(LuaRef.lua_pushuint64)
				},
				{
					typeof(IntPtr),
					new Action<IntPtr, IntPtr>(LuaRef.lua_pushlightuserdata)
				},
				{
					typeof(decimal),
					new Action<IntPtr, decimal>(PushDecimal)
				},
				{
					typeof(byte),
					(Action<IntPtr, byte>)((IntPtr L, byte v) =>
					{
						LuaRef.xlua_pushinteger(L, v);
					})
				},
				{
					typeof(sbyte),
					(Action<IntPtr, sbyte>)((IntPtr L, sbyte v) =>
					{
						LuaRef.xlua_pushinteger(L, v);
					})
				},
				{
					typeof(char),
					(Action<IntPtr, char>)((IntPtr L, char v) =>
					{
						LuaRef.xlua_pushinteger(L, v);
					})
				},
				{
					typeof(short),
					(Action<IntPtr, short>)((IntPtr L, short v) =>
					{
						LuaRef.xlua_pushinteger(L, v);
					})
				},
				{
					typeof(ushort),
					(Action<IntPtr, ushort>)((IntPtr L, ushort v) =>
					{
						LuaRef.xlua_pushinteger(L, v);
					})
				},
				{
					typeof(uint),
					new Action<IntPtr, uint>(LuaRef.xlua_pushuint)
				},
				{
					typeof(float),
					(Action<IntPtr, float>)((IntPtr L, float v) =>
					{
						LuaRef.lua_pushnumber(L, v);
					})
				}
			};
		}
		if (push_func_with_type.TryGetValue(type, out var value))
		{
			func = value as T;
			return true;
		}
		func = null;
		return false;
	}

	private bool tryGetGetFuncByType<T>(Type type, out T func) where T : class
	{
		if (get_func_with_type == null)
		{
			get_func_with_type = new Dictionary<Type, Delegate>
			{
				{
					typeof(int),
					new Func<IntPtr, int, int>(LuaRef.xlua_tointeger)
				},
				{
					typeof(double),
					new Func<IntPtr, int, double>(LuaRef.lua_tonumber)
				},
				{
					typeof(string),
					new Func<IntPtr, int, string>(Lua.lua_tostring)
				},
				{
					typeof(byte[]),
					new Func<IntPtr, int, byte[]>(Lua.lua_tobytes)
				},
				{
					typeof(bool),
					new Func<IntPtr, int, bool>(LuaRef.lua_toboolean)
				},
				{
					typeof(long),
					new Func<IntPtr, int, long>(LuaRef.lua_toint64)
				},
				{
					typeof(ulong),
					new Func<IntPtr, int, ulong>(LuaRef.lua_touint64)
				},
				{
					typeof(IntPtr),
					new Func<IntPtr, int, IntPtr>(LuaRef.lua_touserdata)
				},
				{
					typeof(decimal),
					(Func<IntPtr, int, decimal>)((IntPtr L, int idx) =>
					{
						Get(L, idx, out decimal val);
						return val;
					})
				},
				{
					typeof(byte),
					(Func<IntPtr, int, byte>)((IntPtr L, int idx) => (byte)LuaRef.xlua_tointeger(L, idx))
				},
				{
					typeof(sbyte),
					(Func<IntPtr, int, sbyte>)((IntPtr L, int idx) => (sbyte)LuaRef.xlua_tointeger(L, idx))
				},
				{
					typeof(char),
					(Func<IntPtr, int, char>)((IntPtr L, int idx) => (char)LuaRef.xlua_tointeger(L, idx))
				},
				{
					typeof(short),
					(Func<IntPtr, int, short>)((IntPtr L, int idx) => (short)LuaRef.xlua_tointeger(L, idx))
				},
				{
					typeof(ushort),
					(Func<IntPtr, int, ushort>)((IntPtr L, int idx) => (ushort)LuaRef.xlua_tointeger(L, idx))
				},
				{
					typeof(uint),
					new Func<IntPtr, int, uint>(LuaRef.xlua_touint)
				},
				{
					typeof(float),
					(Func<IntPtr, int, float>)((IntPtr L, int idx) => (float)LuaRef.lua_tonumber(L, idx))
				}
			};
		}
		if (get_func_with_type.TryGetValue(type, out var value))
		{
			func = value as T;
			return true;
		}
		func = null;
		return false;
	}

	public void RegisterPushAndGetAndUpdate<T>(Action<IntPtr, T> push, GetFunc<T> get, Action<IntPtr, int, T> update)
	{
		Type typeFromHandle = typeof(T);
		if (tryGetPushFuncByType<Action<IntPtr, T>>(typeFromHandle, out var _) || tryGetGetFuncByType<Func<IntPtr, int, T>>(typeFromHandle, out var _))
		{
			throw new InvalidOperationException("push or get of " + typeFromHandle?.ToString() + " has register!");
		}
		push_func_with_type.Add(typeFromHandle, push);
		get_func_with_type.Add(typeFromHandle, (Func<IntPtr, int, T>)((IntPtr L, int idx) =>
		{
			get(L, idx, out var val);
			return val;
		}));
		registerCustomOp(typeFromHandle, (IntPtr L, object obj) =>
		{
			push(L, (T)obj);
		}, (IntPtr L, int idx) =>
		{
			get(L, idx, out var val);
			return val;
		}, (IntPtr L, int idx, object obj) =>
		{
			update(L, idx, (T)obj);
		});
	}

	public void RegisterCaster<T>(GetFunc<T> get)
	{
		objectCasters.AddCaster(typeof(T), (IntPtr L, int idx, object o) =>
		{
			get(L, idx, out var val);
			return val;
		});
	}

	public void PushDecimal(IntPtr L, decimal val)
	{
		if (decimal_type_id == -1)
		{
			decimal_type_id = getTypeId(L, typeof(decimal), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 16u, decimal_type_id), 0, val))
		{
			throw new Exception("pack fail for decimal ,value=" + val);
		}
	}

	public bool IsDecimal(IntPtr L, int index)
	{
		if (decimal_type_id == -1)
		{
			return false;
		}
		return LuaRef.xlua_gettypeid(L, index) == decimal_type_id;
	}

	public decimal GetDecimal(IntPtr L, int index)
	{
		Get(L, index, out decimal val);
		return val;
	}

	public void Get(IntPtr L, int index, out decimal val)
	{
		LuaTypes luaTypes = LuaRef.lua_type(L, index);
		switch (luaTypes)
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != decimal_type_id)
			{
				throw new Exception("invalid userdata for decimal!");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack decimal fail!");
			}
			break;
		case LuaTypes.LUA_TNUMBER:
			if (LuaRef.lua_isint64(L, index))
			{
				val = LuaRef.lua_toint64(L, index);
			}
			else
			{
				val = (decimal)LuaRef.lua_tonumber(L, index);
			}
			break;
		default:
			throw new Exception("invalid lua value for decimal, LuaType=" + luaTypes);
		}
	}

	public int GetLuaCSCount(IntPtr L)
	{
		if (L == IntPtr.Zero)
		{
			return -1;
		}
		if (cacheRef == -1)
		{
			return -2;
		}
		return reverseMap.Count;
	}

	public void PushUnityEngineVector2(IntPtr L, Vector2 val)
	{
		if (UnityEngineVector2_TypeID == -1)
		{
			UnityEngineVector2_TypeID = getTypeId(L, typeof(Vector2), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 8u, UnityEngineVector2_TypeID), 0, val))
		{
			Vector2 vector = val;
			throw new Exception("pack fail fail for UnityEngine.Vector2 ,value=" + vector.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Vector2 val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineVector2_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Vector2");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Vector2");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Vector2)objectCasters.GetCaster(typeof(Vector2))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineVector2(IntPtr L, int index, Vector2 val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineVector2_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Vector2");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Vector2 vector = val;
				throw new Exception("pack fail for UnityEngine.Vector2 ,value=" + vector.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineVector3(IntPtr L, Vector3 val)
	{
		if (UnityEngineVector3_TypeID == -1)
		{
			UnityEngineVector3_TypeID = getTypeId(L, typeof(Vector3), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 12u, UnityEngineVector3_TypeID), 0, val))
		{
			Vector3 vector = val;
			throw new Exception("pack fail fail for UnityEngine.Vector3 ,value=" + vector.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Vector3 val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineVector3_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Vector3");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Vector3");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Vector3)objectCasters.GetCaster(typeof(Vector3))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineVector3(IntPtr L, int index, Vector3 val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineVector3_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Vector3");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Vector3 vector = val;
				throw new Exception("pack fail for UnityEngine.Vector3 ,value=" + vector.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineVector4(IntPtr L, Vector4 val)
	{
		if (UnityEngineVector4_TypeID == -1)
		{
			UnityEngineVector4_TypeID = getTypeId(L, typeof(Vector4), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 16u, UnityEngineVector4_TypeID), 0, val))
		{
			Vector4 vector = val;
			throw new Exception("pack fail fail for UnityEngine.Vector4 ,value=" + vector.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Vector4 val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineVector4_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Vector4");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Vector4");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Vector4)objectCasters.GetCaster(typeof(Vector4))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineVector4(IntPtr L, int index, Vector4 val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineVector4_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Vector4");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Vector4 vector = val;
				throw new Exception("pack fail for UnityEngine.Vector4 ,value=" + vector.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineColor(IntPtr L, Color val)
	{
		if (UnityEngineColor_TypeID == -1)
		{
			UnityEngineColor_TypeID = getTypeId(L, typeof(Color), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 16u, UnityEngineColor_TypeID), 0, val))
		{
			Color color = val;
			throw new Exception("pack fail fail for UnityEngine.Color ,value=" + color.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Color val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineColor_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Color");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Color");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Color)objectCasters.GetCaster(typeof(Color))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineColor(IntPtr L, int index, Color val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineColor_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Color");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Color color = val;
				throw new Exception("pack fail for UnityEngine.Color ,value=" + color.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineQuaternion(IntPtr L, Quaternion val)
	{
		if (UnityEngineQuaternion_TypeID == -1)
		{
			UnityEngineQuaternion_TypeID = getTypeId(L, typeof(Quaternion), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 16u, UnityEngineQuaternion_TypeID), 0, val))
		{
			Quaternion quaternion = val;
			throw new Exception("pack fail fail for UnityEngine.Quaternion ,value=" + quaternion.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Quaternion val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineQuaternion_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Quaternion");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Quaternion");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Quaternion)objectCasters.GetCaster(typeof(Quaternion))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineQuaternion(IntPtr L, int index, Quaternion val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineQuaternion_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Quaternion");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Quaternion quaternion = val;
				throw new Exception("pack fail for UnityEngine.Quaternion ,value=" + quaternion.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineRay(IntPtr L, Ray val)
	{
		if (UnityEngineRay_TypeID == -1)
		{
			UnityEngineRay_TypeID = getTypeId(L, typeof(Ray), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 24u, UnityEngineRay_TypeID), 0, val))
		{
			Ray ray = val;
			throw new Exception("pack fail fail for UnityEngine.Ray ,value=" + ray.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Ray val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRay_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Ray");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Ray");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Ray)objectCasters.GetCaster(typeof(Ray))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineRay(IntPtr L, int index, Ray val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRay_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Ray");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Ray ray = val;
				throw new Exception("pack fail for UnityEngine.Ray ,value=" + ray.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineBounds(IntPtr L, Bounds val)
	{
		if (UnityEngineBounds_TypeID == -1)
		{
			UnityEngineBounds_TypeID = getTypeId(L, typeof(Bounds), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 24u, UnityEngineBounds_TypeID), 0, val))
		{
			Bounds bounds = val;
			throw new Exception("pack fail fail for UnityEngine.Bounds ,value=" + bounds.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Bounds val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineBounds_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Bounds");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Bounds");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Bounds)objectCasters.GetCaster(typeof(Bounds))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineBounds(IntPtr L, int index, Bounds val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineBounds_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Bounds");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Bounds bounds = val;
				throw new Exception("pack fail for UnityEngine.Bounds ,value=" + bounds.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineRay2D(IntPtr L, Ray2D val)
	{
		if (UnityEngineRay2D_TypeID == -1)
		{
			UnityEngineRay2D_TypeID = getTypeId(L, typeof(Ray2D), out var _);
		}
		if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 16u, UnityEngineRay2D_TypeID), 0, val))
		{
			Ray2D ray2D = val;
			throw new Exception("pack fail fail for UnityEngine.Ray2D ,value=" + ray2D.ToString());
		}
	}

	public void Get(IntPtr L, int index, out Ray2D val)
	{
		switch (LuaRef.lua_type(L, index))
		{
		case LuaTypes.LUA_TUSERDATA:
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRay2D_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Ray2D");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out val))
			{
				throw new Exception("unpack fail for UnityEngine.Ray2D");
			}
			break;
		case LuaTypes.LUA_TTABLE:
			CopyByValue.UnPack(this, L, index, out val);
			break;
		default:
			val = (Ray2D)objectCasters.GetCaster(typeof(Ray2D))(L, index, null);
			break;
		}
	}

	public void UpdateUnityEngineRay2D(IntPtr L, int index, Ray2D val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRay2D_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Ray2D");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, val))
			{
				Ray2D ray2D = val;
				throw new Exception("pack fail for UnityEngine.Ray2D ,value=" + ray2D.ToString());
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAssetsScriptsGameplayEPopperPartyEvent(IntPtr L, EPopperPartyEvent val)
	{
		if (AssetsScriptsGameplayEPopperPartyEvent_TypeID == -1)
		{
			AssetsScriptsGameplayEPopperPartyEvent_TypeID = getTypeId(L, typeof(EPopperPartyEvent), out var _);
			if (AssetsScriptsGameplayEPopperPartyEvent_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EPopperPartyEvent));
				AssetsScriptsGameplayEPopperPartyEvent_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AssetsScriptsGameplayEPopperPartyEvent_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AssetsScriptsGameplayEPopperPartyEvent_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Assets.Scripts.Gameplay.EPopperPartyEvent ,value=" + val);
			}
			Lua.lua_getref(L, AssetsScriptsGameplayEPopperPartyEvent_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EPopperPartyEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AssetsScriptsGameplayEPopperPartyEvent_TypeID)
			{
				throw new Exception("invalid userdata for Assets.Scripts.Gameplay.EPopperPartyEvent");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Assets.Scripts.Gameplay.EPopperPartyEvent");
			}
			val = (EPopperPartyEvent)field;
		}
		else
		{
			val = (EPopperPartyEvent)objectCasters.GetCaster(typeof(EPopperPartyEvent))(L, index, null);
		}
	}

	public void UpdateAssetsScriptsGameplayEPopperPartyEvent(IntPtr L, int index, EPopperPartyEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AssetsScriptsGameplayEPopperPartyEvent_TypeID)
			{
				throw new Exception("invalid userdata for Assets.Scripts.Gameplay.EPopperPartyEvent");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Assets.Scripts.Gameplay.EPopperPartyEvent ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensFrameworkManagersForbidTagManagerEForbidType(IntPtr L, ForbidTagManager.EForbidType val)
	{
		if (LensFrameworkManagersForbidTagManagerEForbidType_TypeID == -1)
		{
			LensFrameworkManagersForbidTagManagerEForbidType_TypeID = getTypeId(L, typeof(ForbidTagManager.EForbidType), out var _);
			if (LensFrameworkManagersForbidTagManagerEForbidType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ForbidTagManager.EForbidType));
				LensFrameworkManagersForbidTagManagerEForbidType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensFrameworkManagersForbidTagManagerEForbidType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensFrameworkManagersForbidTagManagerEForbidType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Framework.Managers.ForbidTagManager.EForbidType ,value=" + val);
			}
			Lua.lua_getref(L, LensFrameworkManagersForbidTagManagerEForbidType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ForbidTagManager.EForbidType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensFrameworkManagersForbidTagManagerEForbidType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Framework.Managers.ForbidTagManager.EForbidType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Framework.Managers.ForbidTagManager.EForbidType");
			}
			val = (ForbidTagManager.EForbidType)field;
		}
		else
		{
			val = (ForbidTagManager.EForbidType)objectCasters.GetCaster(typeof(ForbidTagManager.EForbidType))(L, index, null);
		}
	}

	public void UpdateLensFrameworkManagersForbidTagManagerEForbidType(IntPtr L, int index, ForbidTagManager.EForbidType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensFrameworkManagersForbidTagManagerEForbidType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Framework.Managers.ForbidTagManager.EForbidType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Framework.Managers.ForbidTagManager.EForbidType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensFrameworkManagersForbidTagManagerEForbidTagType(IntPtr L, ForbidTagManager.EForbidTagType val)
	{
		if (LensFrameworkManagersForbidTagManagerEForbidTagType_TypeID == -1)
		{
			LensFrameworkManagersForbidTagManagerEForbidTagType_TypeID = getTypeId(L, typeof(ForbidTagManager.EForbidTagType), out var _);
			if (LensFrameworkManagersForbidTagManagerEForbidTagType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ForbidTagManager.EForbidTagType));
				LensFrameworkManagersForbidTagManagerEForbidTagType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensFrameworkManagersForbidTagManagerEForbidTagType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensFrameworkManagersForbidTagManagerEForbidTagType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Framework.Managers.ForbidTagManager.EForbidTagType ,value=" + val);
			}
			Lua.lua_getref(L, LensFrameworkManagersForbidTagManagerEForbidTagType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ForbidTagManager.EForbidTagType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensFrameworkManagersForbidTagManagerEForbidTagType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Framework.Managers.ForbidTagManager.EForbidTagType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Framework.Managers.ForbidTagManager.EForbidTagType");
			}
			val = (ForbidTagManager.EForbidTagType)field;
		}
		else
		{
			val = (ForbidTagManager.EForbidTagType)objectCasters.GetCaster(typeof(ForbidTagManager.EForbidTagType))(L, index, null);
		}
	}

	public void UpdateLensFrameworkManagersForbidTagManagerEForbidTagType(IntPtr L, int index, ForbidTagManager.EForbidTagType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensFrameworkManagersForbidTagManagerEForbidTagType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Framework.Managers.ForbidTagManager.EForbidTagType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Framework.Managers.ForbidTagManager.EForbidTagType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayManagersEventFlymsg(IntPtr L, EventFlymsg val)
	{
		if (LensGameplayManagersEventFlymsg_TypeID == -1)
		{
			LensGameplayManagersEventFlymsg_TypeID = getTypeId(L, typeof(EventFlymsg), out var _);
			if (LensGameplayManagersEventFlymsg_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EventFlymsg));
				LensGameplayManagersEventFlymsg_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayManagersEventFlymsg_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayManagersEventFlymsg_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Managers.EventFlymsg ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayManagersEventFlymsg_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EventFlymsg val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayManagersEventFlymsg_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Managers.EventFlymsg");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Managers.EventFlymsg");
			}
			val = (EventFlymsg)field;
		}
		else
		{
			val = (EventFlymsg)objectCasters.GetCaster(typeof(EventFlymsg))(L, index, null);
		}
	}

	public void UpdateLensGameplayManagersEventFlymsg(IntPtr L, int index, EventFlymsg val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayManagersEventFlymsg_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Managers.EventFlymsg");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Managers.EventFlymsg ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayUIELImageLoadType(IntPtr L, ELImageLoadType val)
	{
		if (AzurGameplayUIELImageLoadType_TypeID == -1)
		{
			AzurGameplayUIELImageLoadType_TypeID = getTypeId(L, typeof(ELImageLoadType), out var _);
			if (AzurGameplayUIELImageLoadType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ELImageLoadType));
				AzurGameplayUIELImageLoadType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayUIELImageLoadType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayUIELImageLoadType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.UI.ELImageLoadType ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayUIELImageLoadType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ELImageLoadType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayUIELImageLoadType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.UI.ELImageLoadType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.UI.ELImageLoadType");
			}
			val = (ELImageLoadType)field;
		}
		else
		{
			val = (ELImageLoadType)objectCasters.GetCaster(typeof(ELImageLoadType))(L, index, null);
		}
	}

	public void UpdateAzurGameplayUIELImageLoadType(IntPtr L, int index, ELImageLoadType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayUIELImageLoadType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.UI.ELImageLoadType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.UI.ELImageLoadType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayPlayerModuleEMountType(IntPtr L, EMountType val)
	{
		if (AzurGameplayPlayerModuleEMountType_TypeID == -1)
		{
			AzurGameplayPlayerModuleEMountType_TypeID = getTypeId(L, typeof(EMountType), out var _);
			if (AzurGameplayPlayerModuleEMountType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EMountType));
				AzurGameplayPlayerModuleEMountType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayPlayerModuleEMountType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayPlayerModuleEMountType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.PlayerModule.EMountType ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayPlayerModuleEMountType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EMountType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayPlayerModuleEMountType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.PlayerModule.EMountType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.PlayerModule.EMountType");
			}
			val = (EMountType)field;
		}
		else
		{
			val = (EMountType)objectCasters.GetCaster(typeof(EMountType))(L, index, null);
		}
	}

	public void UpdateAzurGameplayPlayerModuleEMountType(IntPtr L, int index, EMountType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayPlayerModuleEMountType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.PlayerModule.EMountType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.PlayerModule.EMountType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldEPetCatchEvent(IntPtr L, EPetCatchEvent val)
	{
		if (LensGameplayModulesBigWorldEPetCatchEvent_TypeID == -1)
		{
			LensGameplayModulesBigWorldEPetCatchEvent_TypeID = getTypeId(L, typeof(EPetCatchEvent), out var _);
			if (LensGameplayModulesBigWorldEPetCatchEvent_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EPetCatchEvent));
				LensGameplayModulesBigWorldEPetCatchEvent_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldEPetCatchEvent_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldEPetCatchEvent_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.EPetCatchEvent ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldEPetCatchEvent_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EPetCatchEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEPetCatchEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EPetCatchEvent");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.EPetCatchEvent");
			}
			val = (EPetCatchEvent)field;
		}
		else
		{
			val = (EPetCatchEvent)objectCasters.GetCaster(typeof(EPetCatchEvent))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldEPetCatchEvent(IntPtr L, int index, EPetCatchEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEPetCatchEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EPetCatchEvent");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.EPetCatchEvent ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesAzurWorldAreaEventDefine(IntPtr L, WorldAreaEventDefine val)
	{
		if (LensGameplayModulesAzurWorldAreaEventDefine_TypeID == -1)
		{
			LensGameplayModulesAzurWorldAreaEventDefine_TypeID = getTypeId(L, typeof(WorldAreaEventDefine), out var _);
			if (LensGameplayModulesAzurWorldAreaEventDefine_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(WorldAreaEventDefine));
				LensGameplayModulesAzurWorldAreaEventDefine_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesAzurWorldAreaEventDefine_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesAzurWorldAreaEventDefine_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.Azur.WorldAreaEventDefine ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesAzurWorldAreaEventDefine_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out WorldAreaEventDefine val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesAzurWorldAreaEventDefine_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.Azur.WorldAreaEventDefine");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.Azur.WorldAreaEventDefine");
			}
			val = (WorldAreaEventDefine)field;
		}
		else
		{
			val = (WorldAreaEventDefine)objectCasters.GetCaster(typeof(WorldAreaEventDefine))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesAzurWorldAreaEventDefine(IntPtr L, int index, WorldAreaEventDefine val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesAzurWorldAreaEventDefine_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.Azur.WorldAreaEventDefine");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.Azur.WorldAreaEventDefine ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIBattlePassEBattlePassStoreEvent(IntPtr L, EBattlePassStoreEvent val)
	{
		if (LensGameplayUIBattlePassEBattlePassStoreEvent_TypeID == -1)
		{
			LensGameplayUIBattlePassEBattlePassStoreEvent_TypeID = getTypeId(L, typeof(EBattlePassStoreEvent), out var _);
			if (LensGameplayUIBattlePassEBattlePassStoreEvent_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EBattlePassStoreEvent));
				LensGameplayUIBattlePassEBattlePassStoreEvent_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIBattlePassEBattlePassStoreEvent_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIBattlePassEBattlePassStoreEvent_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.BattlePass.EBattlePassStoreEvent ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIBattlePassEBattlePassStoreEvent_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EBattlePassStoreEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIBattlePassEBattlePassStoreEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.BattlePass.EBattlePassStoreEvent");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.BattlePass.EBattlePassStoreEvent");
			}
			val = (EBattlePassStoreEvent)field;
		}
		else
		{
			val = (EBattlePassStoreEvent)objectCasters.GetCaster(typeof(EBattlePassStoreEvent))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIBattlePassEBattlePassStoreEvent(IntPtr L, int index, EBattlePassStoreEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIBattlePassEBattlePassStoreEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.BattlePass.EBattlePassStoreEvent");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.BattlePass.EBattlePassStoreEvent ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIECollectionToolStoreEvent(IntPtr L, ECollectionToolStoreEvent val)
	{
		if (LensGameplayUIECollectionToolStoreEvent_TypeID == -1)
		{
			LensGameplayUIECollectionToolStoreEvent_TypeID = getTypeId(L, typeof(ECollectionToolStoreEvent), out var _);
			if (LensGameplayUIECollectionToolStoreEvent_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ECollectionToolStoreEvent));
				LensGameplayUIECollectionToolStoreEvent_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIECollectionToolStoreEvent_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIECollectionToolStoreEvent_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.ECollectionToolStoreEvent ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIECollectionToolStoreEvent_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ECollectionToolStoreEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIECollectionToolStoreEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.ECollectionToolStoreEvent");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.ECollectionToolStoreEvent");
			}
			val = (ECollectionToolStoreEvent)field;
		}
		else
		{
			val = (ECollectionToolStoreEvent)objectCasters.GetCaster(typeof(ECollectionToolStoreEvent))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIECollectionToolStoreEvent(IntPtr L, int index, ECollectionToolStoreEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIECollectionToolStoreEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.ECollectionToolStoreEvent");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.ECollectionToolStoreEvent ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting(IntPtr L, HomeStoreModule_Crop.EHomeCorpSetting val)
	{
		if (LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_TypeID == -1)
		{
			LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_TypeID = getTypeId(L, typeof(HomeStoreModule_Crop.EHomeCorpSetting), out var _);
			if (LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(HomeStoreModule_Crop.EHomeCorpSetting));
				LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.Home.HomeStoreModule_Crop.EHomeCorpSetting ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out HomeStoreModule_Crop.EHomeCorpSetting val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.Home.HomeStoreModule_Crop.EHomeCorpSetting");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.Home.HomeStoreModule_Crop.EHomeCorpSetting");
			}
			val = (HomeStoreModule_Crop.EHomeCorpSetting)field;
		}
		else
		{
			val = (HomeStoreModule_Crop.EHomeCorpSetting)objectCasters.GetCaster(typeof(HomeStoreModule_Crop.EHomeCorpSetting))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting(IntPtr L, int index, HomeStoreModule_Crop.EHomeCorpSetting val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIHomeHomeStoreModule_CropEHomeCorpSetting_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.Home.HomeStoreModule_Crop.EHomeCorpSetting");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.Home.HomeStoreModule_Crop.EHomeCorpSetting ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayManagersEShareType(IntPtr L, EShareType val)
	{
		if (LensGameplayManagersEShareType_TypeID == -1)
		{
			LensGameplayManagersEShareType_TypeID = getTypeId(L, typeof(EShareType), out var _);
			if (LensGameplayManagersEShareType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EShareType));
				LensGameplayManagersEShareType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayManagersEShareType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayManagersEShareType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Managers.EShareType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayManagersEShareType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EShareType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayManagersEShareType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Managers.EShareType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Managers.EShareType");
			}
			val = (EShareType)field;
		}
		else
		{
			val = (EShareType)objectCasters.GetCaster(typeof(EShareType))(L, index, null);
		}
	}

	public void UpdateLensGameplayManagersEShareType(IntPtr L, int index, EShareType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayManagersEShareType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Managers.EShareType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Managers.EShareType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineRenderingAzurCameraSourceType(IntPtr L, CameraSourceType val)
	{
		if (UnityEngineRenderingAzurCameraSourceType_TypeID == -1)
		{
			UnityEngineRenderingAzurCameraSourceType_TypeID = getTypeId(L, typeof(CameraSourceType), out var _);
			if (UnityEngineRenderingAzurCameraSourceType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(CameraSourceType));
				UnityEngineRenderingAzurCameraSourceType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, UnityEngineRenderingAzurCameraSourceType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, UnityEngineRenderingAzurCameraSourceType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for UnityEngine.Rendering.Azur.CameraSourceType ,value=" + val);
			}
			Lua.lua_getref(L, UnityEngineRenderingAzurCameraSourceType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out CameraSourceType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRenderingAzurCameraSourceType_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Rendering.Azur.CameraSourceType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for UnityEngine.Rendering.Azur.CameraSourceType");
			}
			val = (CameraSourceType)field;
		}
		else
		{
			val = (CameraSourceType)objectCasters.GetCaster(typeof(CameraSourceType))(L, index, null);
		}
	}

	public void UpdateUnityEngineRenderingAzurCameraSourceType(IntPtr L, int index, CameraSourceType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRenderingAzurCameraSourceType_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.Rendering.Azur.CameraSourceType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for UnityEngine.Rendering.Azur.CameraSourceType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayManagersEAnimationType(IntPtr L, EAnimationType val)
	{
		if (LensGameplayManagersEAnimationType_TypeID == -1)
		{
			LensGameplayManagersEAnimationType_TypeID = getTypeId(L, typeof(EAnimationType), out var _);
			if (LensGameplayManagersEAnimationType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EAnimationType));
				LensGameplayManagersEAnimationType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayManagersEAnimationType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayManagersEAnimationType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Managers.EAnimationType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayManagersEAnimationType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EAnimationType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayManagersEAnimationType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Managers.EAnimationType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Managers.EAnimationType");
			}
			val = (EAnimationType)field;
		}
		else
		{
			val = (EAnimationType)objectCasters.GetCaster(typeof(EAnimationType))(L, index, null);
		}
	}

	public void UpdateLensGameplayManagersEAnimationType(IntPtr L, int index, EAnimationType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayManagersEAnimationType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Managers.EAnimationType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Managers.EAnimationType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(IntPtr L, StateNotifyType val)
	{
		if (LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_TypeID == -1)
		{
			LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_TypeID = getTypeId(L, typeof(StateNotifyType), out var _);
			if (LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(StateNotifyType));
				LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out StateNotifyType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType");
			}
			val = (StateNotifyType)field;
		}
		else
		{
			val = (StateNotifyType)objectCasters.GetCaster(typeof(StateNotifyType))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldPlayableAnimatorStateNotifyType(IntPtr L, int index, StateNotifyType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldPlayableAnimatorStateNotifyType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.PlayableAnimator.StateNotifyType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldEFsmStateType(IntPtr L, EFsmStateType val)
	{
		if (LensGameplayModulesBigWorldEFsmStateType_TypeID == -1)
		{
			LensGameplayModulesBigWorldEFsmStateType_TypeID = getTypeId(L, typeof(EFsmStateType), out var _);
			if (LensGameplayModulesBigWorldEFsmStateType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EFsmStateType));
				LensGameplayModulesBigWorldEFsmStateType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldEFsmStateType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldEFsmStateType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.EFsmStateType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldEFsmStateType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EFsmStateType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEFsmStateType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EFsmStateType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.EFsmStateType");
			}
			val = (EFsmStateType)field;
		}
		else
		{
			val = (EFsmStateType)objectCasters.GetCaster(typeof(EFsmStateType))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldEFsmStateType(IntPtr L, int index, EFsmStateType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEFsmStateType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EFsmStateType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.EFsmStateType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushGameplayModulesBigWorldCoreEnumEStackElementTriggerType(IntPtr L, EStackElementTriggerType val)
	{
		if (GameplayModulesBigWorldCoreEnumEStackElementTriggerType_TypeID == -1)
		{
			GameplayModulesBigWorldCoreEnumEStackElementTriggerType_TypeID = getTypeId(L, typeof(EStackElementTriggerType), out var _);
			if (GameplayModulesBigWorldCoreEnumEStackElementTriggerType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EStackElementTriggerType));
				GameplayModulesBigWorldCoreEnumEStackElementTriggerType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, GameplayModulesBigWorldCoreEnumEStackElementTriggerType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, GameplayModulesBigWorldCoreEnumEStackElementTriggerType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Gameplay.Modules.BigWorld.Core.Enum.EStackElementTriggerType ,value=" + val);
			}
			Lua.lua_getref(L, GameplayModulesBigWorldCoreEnumEStackElementTriggerType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EStackElementTriggerType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != GameplayModulesBigWorldCoreEnumEStackElementTriggerType_TypeID)
			{
				throw new Exception("invalid userdata for Gameplay.Modules.BigWorld.Core.Enum.EStackElementTriggerType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Gameplay.Modules.BigWorld.Core.Enum.EStackElementTriggerType");
			}
			val = (EStackElementTriggerType)field;
		}
		else
		{
			val = (EStackElementTriggerType)objectCasters.GetCaster(typeof(EStackElementTriggerType))(L, index, null);
		}
	}

	public void UpdateGameplayModulesBigWorldCoreEnumEStackElementTriggerType(IntPtr L, int index, EStackElementTriggerType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != GameplayModulesBigWorldCoreEnumEStackElementTriggerType_TypeID)
			{
				throw new Exception("invalid userdata for Gameplay.Modules.BigWorld.Core.Enum.EStackElementTriggerType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Gameplay.Modules.BigWorld.Core.Enum.EStackElementTriggerType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldEUIEventType(IntPtr L, EUIEventType val)
	{
		if (LensGameplayModulesBigWorldEUIEventType_TypeID == -1)
		{
			LensGameplayModulesBigWorldEUIEventType_TypeID = getTypeId(L, typeof(EUIEventType), out var _);
			if (LensGameplayModulesBigWorldEUIEventType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EUIEventType));
				LensGameplayModulesBigWorldEUIEventType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldEUIEventType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldEUIEventType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.EUIEventType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldEUIEventType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EUIEventType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEUIEventType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EUIEventType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.EUIEventType");
			}
			val = (EUIEventType)field;
		}
		else
		{
			val = (EUIEventType)objectCasters.GetCaster(typeof(EUIEventType))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldEUIEventType(IntPtr L, int index, EUIEventType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEUIEventType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EUIEventType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.EUIEventType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldEExternalEventType(IntPtr L, EExternalEventType val)
	{
		if (LensGameplayModulesBigWorldEExternalEventType_TypeID == -1)
		{
			LensGameplayModulesBigWorldEExternalEventType_TypeID = getTypeId(L, typeof(EExternalEventType), out var _);
			if (LensGameplayModulesBigWorldEExternalEventType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EExternalEventType));
				LensGameplayModulesBigWorldEExternalEventType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldEExternalEventType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldEExternalEventType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.EExternalEventType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldEExternalEventType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EExternalEventType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEExternalEventType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EExternalEventType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.EExternalEventType");
			}
			val = (EExternalEventType)field;
		}
		else
		{
			val = (EExternalEventType)objectCasters.GetCaster(typeof(EExternalEventType))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldEExternalEventType(IntPtr L, int index, EExternalEventType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEExternalEventType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EExternalEventType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.EExternalEventType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldEBoardCastEventType(IntPtr L, EBoardCastEventType val)
	{
		if (LensGameplayModulesBigWorldEBoardCastEventType_TypeID == -1)
		{
			LensGameplayModulesBigWorldEBoardCastEventType_TypeID = getTypeId(L, typeof(EBoardCastEventType), out var _);
			if (LensGameplayModulesBigWorldEBoardCastEventType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EBoardCastEventType));
				LensGameplayModulesBigWorldEBoardCastEventType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldEBoardCastEventType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldEBoardCastEventType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.EBoardCastEventType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldEBoardCastEventType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EBoardCastEventType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEBoardCastEventType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EBoardCastEventType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.EBoardCastEventType");
			}
			val = (EBoardCastEventType)field;
		}
		else
		{
			val = (EBoardCastEventType)objectCasters.GetCaster(typeof(EBoardCastEventType))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldEBoardCastEventType(IntPtr L, int index, EBoardCastEventType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEBoardCastEventType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EBoardCastEventType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.EBoardCastEventType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayTaskTaskTargetChangeType(IntPtr L, TaskTargetChangeType val)
	{
		if (AzurGameplayTaskTaskTargetChangeType_TypeID == -1)
		{
			AzurGameplayTaskTaskTargetChangeType_TypeID = getTypeId(L, typeof(TaskTargetChangeType), out var _);
			if (AzurGameplayTaskTaskTargetChangeType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(TaskTargetChangeType));
				AzurGameplayTaskTaskTargetChangeType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayTaskTaskTargetChangeType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayTaskTaskTargetChangeType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.Task.TaskTargetChangeType ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayTaskTaskTargetChangeType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out TaskTargetChangeType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayTaskTaskTargetChangeType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.Task.TaskTargetChangeType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.Task.TaskTargetChangeType");
			}
			val = (TaskTargetChangeType)field;
		}
		else
		{
			val = (TaskTargetChangeType)objectCasters.GetCaster(typeof(TaskTargetChangeType))(L, index, null);
		}
	}

	public void UpdateAzurGameplayTaskTaskTargetChangeType(IntPtr L, int index, TaskTargetChangeType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayTaskTaskTargetChangeType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.Task.TaskTargetChangeType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.Task.TaskTargetChangeType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayTaskTaskChangeStateType(IntPtr L, TaskChangeStateType val)
	{
		if (AzurGameplayTaskTaskChangeStateType_TypeID == -1)
		{
			AzurGameplayTaskTaskChangeStateType_TypeID = getTypeId(L, typeof(TaskChangeStateType), out var _);
			if (AzurGameplayTaskTaskChangeStateType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(TaskChangeStateType));
				AzurGameplayTaskTaskChangeStateType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayTaskTaskChangeStateType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayTaskTaskChangeStateType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.Task.TaskChangeStateType ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayTaskTaskChangeStateType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out TaskChangeStateType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayTaskTaskChangeStateType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.Task.TaskChangeStateType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.Task.TaskChangeStateType");
			}
			val = (TaskChangeStateType)field;
		}
		else
		{
			val = (TaskChangeStateType)objectCasters.GetCaster(typeof(TaskChangeStateType))(L, index, null);
		}
	}

	public void UpdateAzurGameplayTaskTaskChangeStateType(IntPtr L, int index, TaskChangeStateType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayTaskTaskChangeStateType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.Task.TaskChangeStateType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.Task.TaskChangeStateType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayWorldProxyEWorldType(IntPtr L, EWorldType val)
	{
		if (AzurGameplayWorldProxyEWorldType_TypeID == -1)
		{
			AzurGameplayWorldProxyEWorldType_TypeID = getTypeId(L, typeof(EWorldType), out var _);
			if (AzurGameplayWorldProxyEWorldType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EWorldType));
				AzurGameplayWorldProxyEWorldType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayWorldProxyEWorldType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayWorldProxyEWorldType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.World.Proxy.EWorldType ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayWorldProxyEWorldType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EWorldType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayWorldProxyEWorldType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.World.Proxy.EWorldType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.World.Proxy.EWorldType");
			}
			val = (EWorldType)field;
		}
		else
		{
			val = (EWorldType)objectCasters.GetCaster(typeof(EWorldType))(L, index, null);
		}
	}

	public void UpdateAzurGameplayWorldProxyEWorldType(IntPtr L, int index, EWorldType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayWorldProxyEWorldType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.World.Proxy.EWorldType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.World.Proxy.EWorldType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIEDayState(IntPtr L, EDayState val)
	{
		if (LensGameplayUIEDayState_TypeID == -1)
		{
			LensGameplayUIEDayState_TypeID = getTypeId(L, typeof(EDayState), out var _);
			if (LensGameplayUIEDayState_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EDayState));
				LensGameplayUIEDayState_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIEDayState_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIEDayState_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.EDayState ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIEDayState_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EDayState val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIEDayState_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.EDayState");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.EDayState");
			}
			val = (EDayState)field;
		}
		else
		{
			val = (EDayState)objectCasters.GetCaster(typeof(EDayState))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIEDayState(IntPtr L, int index, EDayState val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIEDayState_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.EDayState");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.EDayState ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIETargetState(IntPtr L, ETargetState val)
	{
		if (LensGameplayUIETargetState_TypeID == -1)
		{
			LensGameplayUIETargetState_TypeID = getTypeId(L, typeof(ETargetState), out var _);
			if (LensGameplayUIETargetState_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ETargetState));
				LensGameplayUIETargetState_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIETargetState_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIETargetState_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.ETargetState ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIETargetState_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ETargetState val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIETargetState_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.ETargetState");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.ETargetState");
			}
			val = (ETargetState)field;
		}
		else
		{
			val = (ETargetState)objectCasters.GetCaster(typeof(ETargetState))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIETargetState(IntPtr L, int index, ETargetState val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIETargetState_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.ETargetState");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.ETargetState ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIETotalRewardState(IntPtr L, ETotalRewardState val)
	{
		if (LensGameplayUIETotalRewardState_TypeID == -1)
		{
			LensGameplayUIETotalRewardState_TypeID = getTypeId(L, typeof(ETotalRewardState), out var _);
			if (LensGameplayUIETotalRewardState_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ETotalRewardState));
				LensGameplayUIETotalRewardState_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIETotalRewardState_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIETotalRewardState_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.ETotalRewardState ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIETotalRewardState_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ETotalRewardState val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIETotalRewardState_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.ETotalRewardState");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.ETotalRewardState");
			}
			val = (ETotalRewardState)field;
		}
		else
		{
			val = (ETotalRewardState)objectCasters.GetCaster(typeof(ETotalRewardState))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIETotalRewardState(IntPtr L, int index, ETotalRewardState val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIETotalRewardState_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.ETotalRewardState");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.ETotalRewardState ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIEMultiTeamType(IntPtr L, EMultiTeamType val)
	{
		if (LensGameplayUIEMultiTeamType_TypeID == -1)
		{
			LensGameplayUIEMultiTeamType_TypeID = getTypeId(L, typeof(EMultiTeamType), out var _);
			if (LensGameplayUIEMultiTeamType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EMultiTeamType));
				LensGameplayUIEMultiTeamType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIEMultiTeamType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIEMultiTeamType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.EMultiTeamType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIEMultiTeamType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EMultiTeamType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIEMultiTeamType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.EMultiTeamType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.EMultiTeamType");
			}
			val = (EMultiTeamType)field;
		}
		else
		{
			val = (EMultiTeamType)objectCasters.GetCaster(typeof(EMultiTeamType))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIEMultiTeamType(IntPtr L, int index, EMultiTeamType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIEMultiTeamType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.EMultiTeamType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.EMultiTeamType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIMultiTeamApplySrc(IntPtr L, MultiTeamApplySrc val)
	{
		if (LensGameplayUIMultiTeamApplySrc_TypeID == -1)
		{
			LensGameplayUIMultiTeamApplySrc_TypeID = getTypeId(L, typeof(MultiTeamApplySrc), out var _);
			if (LensGameplayUIMultiTeamApplySrc_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(MultiTeamApplySrc));
				LensGameplayUIMultiTeamApplySrc_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIMultiTeamApplySrc_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIMultiTeamApplySrc_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.MultiTeamApplySrc ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIMultiTeamApplySrc_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out MultiTeamApplySrc val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIMultiTeamApplySrc_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.MultiTeamApplySrc");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.MultiTeamApplySrc");
			}
			val = (MultiTeamApplySrc)field;
		}
		else
		{
			val = (MultiTeamApplySrc)objectCasters.GetCaster(typeof(MultiTeamApplySrc))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIMultiTeamApplySrc(IntPtr L, int index, MultiTeamApplySrc val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIMultiTeamApplySrc_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.MultiTeamApplySrc");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.MultiTeamApplySrc ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensFrameworkUtilityEPlatform(IntPtr L, EPlatform val)
	{
		if (LensFrameworkUtilityEPlatform_TypeID == -1)
		{
			LensFrameworkUtilityEPlatform_TypeID = getTypeId(L, typeof(EPlatform), out var _);
			if (LensFrameworkUtilityEPlatform_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EPlatform));
				LensFrameworkUtilityEPlatform_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensFrameworkUtilityEPlatform_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensFrameworkUtilityEPlatform_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Framework.Utility.EPlatform ,value=" + val);
			}
			Lua.lua_getref(L, LensFrameworkUtilityEPlatform_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EPlatform val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensFrameworkUtilityEPlatform_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Framework.Utility.EPlatform");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Framework.Utility.EPlatform");
			}
			val = (EPlatform)field;
		}
		else
		{
			val = (EPlatform)objectCasters.GetCaster(typeof(EPlatform))(L, index, null);
		}
	}

	public void UpdateLensFrameworkUtilityEPlatform(IntPtr L, int index, EPlatform val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensFrameworkUtilityEPlatform_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Framework.Utility.EPlatform");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Framework.Utility.EPlatform ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayWorldProxyETranslateLoadingType(IntPtr L, ETranslateLoadingType val)
	{
		if (AzurGameplayWorldProxyETranslateLoadingType_TypeID == -1)
		{
			AzurGameplayWorldProxyETranslateLoadingType_TypeID = getTypeId(L, typeof(ETranslateLoadingType), out var _);
			if (AzurGameplayWorldProxyETranslateLoadingType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ETranslateLoadingType));
				AzurGameplayWorldProxyETranslateLoadingType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayWorldProxyETranslateLoadingType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayWorldProxyETranslateLoadingType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.World.Proxy.ETranslateLoadingType ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayWorldProxyETranslateLoadingType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ETranslateLoadingType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayWorldProxyETranslateLoadingType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.World.Proxy.ETranslateLoadingType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.World.Proxy.ETranslateLoadingType");
			}
			val = (ETranslateLoadingType)field;
		}
		else
		{
			val = (ETranslateLoadingType)objectCasters.GetCaster(typeof(ETranslateLoadingType))(L, index, null);
		}
	}

	public void UpdateAzurGameplayWorldProxyETranslateLoadingType(IntPtr L, int index, ETranslateLoadingType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayWorldProxyETranslateLoadingType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.World.Proxy.ETranslateLoadingType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.World.Proxy.ETranslateLoadingType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldCharacterMovementMovementMode(IntPtr L, MovementMode val)
	{
		if (LensGameplayModulesBigWorldCharacterMovementMovementMode_TypeID == -1)
		{
			LensGameplayModulesBigWorldCharacterMovementMovementMode_TypeID = getTypeId(L, typeof(MovementMode), out var _);
			if (LensGameplayModulesBigWorldCharacterMovementMovementMode_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(MovementMode));
				LensGameplayModulesBigWorldCharacterMovementMovementMode_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldCharacterMovementMovementMode_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldCharacterMovementMovementMode_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.CharacterMovement.MovementMode ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldCharacterMovementMovementMode_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out MovementMode val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldCharacterMovementMovementMode_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.CharacterMovement.MovementMode");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.CharacterMovement.MovementMode");
			}
			val = (MovementMode)field;
		}
		else
		{
			val = (MovementMode)objectCasters.GetCaster(typeof(MovementMode))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldCharacterMovementMovementMode(IntPtr L, int index, MovementMode val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldCharacterMovementMovementMode_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.CharacterMovement.MovementMode");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.CharacterMovement.MovementMode ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineRenderMode(IntPtr L, RenderMode val)
	{
		if (UnityEngineRenderMode_TypeID == -1)
		{
			UnityEngineRenderMode_TypeID = getTypeId(L, typeof(RenderMode), out var _);
			if (UnityEngineRenderMode_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(RenderMode));
				UnityEngineRenderMode_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, UnityEngineRenderMode_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, UnityEngineRenderMode_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for UnityEngine.RenderMode ,value=" + val);
			}
			Lua.lua_getref(L, UnityEngineRenderMode_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out RenderMode val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRenderMode_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.RenderMode");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for UnityEngine.RenderMode");
			}
			val = (RenderMode)field;
		}
		else
		{
			val = (RenderMode)objectCasters.GetCaster(typeof(RenderMode))(L, index, null);
		}
	}

	public void UpdateUnityEngineRenderMode(IntPtr L, int index, RenderMode val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineRenderMode_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.RenderMode");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for UnityEngine.RenderMode ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineCameraClearFlags(IntPtr L, CameraClearFlags val)
	{
		if (UnityEngineCameraClearFlags_TypeID == -1)
		{
			UnityEngineCameraClearFlags_TypeID = getTypeId(L, typeof(CameraClearFlags), out var _);
			if (UnityEngineCameraClearFlags_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(CameraClearFlags));
				UnityEngineCameraClearFlags_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, UnityEngineCameraClearFlags_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, UnityEngineCameraClearFlags_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for UnityEngine.CameraClearFlags ,value=" + val);
			}
			Lua.lua_getref(L, UnityEngineCameraClearFlags_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out CameraClearFlags val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineCameraClearFlags_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.CameraClearFlags");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for UnityEngine.CameraClearFlags");
			}
			val = (CameraClearFlags)field;
		}
		else
		{
			val = (CameraClearFlags)objectCasters.GetCaster(typeof(CameraClearFlags))(L, index, null);
		}
	}

	public void UpdateUnityEngineCameraClearFlags(IntPtr L, int index, CameraClearFlags val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineCameraClearFlags_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.CameraClearFlags");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for UnityEngine.CameraClearFlags ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushUnityEngineAIObstacleAvoidanceType(IntPtr L, ObstacleAvoidanceType val)
	{
		if (UnityEngineAIObstacleAvoidanceType_TypeID == -1)
		{
			UnityEngineAIObstacleAvoidanceType_TypeID = getTypeId(L, typeof(ObstacleAvoidanceType), out var _);
			if (UnityEngineAIObstacleAvoidanceType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(ObstacleAvoidanceType));
				UnityEngineAIObstacleAvoidanceType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, UnityEngineAIObstacleAvoidanceType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, UnityEngineAIObstacleAvoidanceType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for UnityEngine.AI.ObstacleAvoidanceType ,value=" + val);
			}
			Lua.lua_getref(L, UnityEngineAIObstacleAvoidanceType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out ObstacleAvoidanceType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineAIObstacleAvoidanceType_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.AI.ObstacleAvoidanceType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for UnityEngine.AI.ObstacleAvoidanceType");
			}
			val = (ObstacleAvoidanceType)field;
		}
		else
		{
			val = (ObstacleAvoidanceType)objectCasters.GetCaster(typeof(ObstacleAvoidanceType))(L, index, null);
		}
	}

	public void UpdateUnityEngineAIObstacleAvoidanceType(IntPtr L, int index, ObstacleAvoidanceType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != UnityEngineAIObstacleAvoidanceType_TypeID)
			{
				throw new Exception("invalid userdata for UnityEngine.AI.ObstacleAvoidanceType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for UnityEngine.AI.ObstacleAvoidanceType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushCinemachineCinemachineCoreStage(IntPtr L, CinemachineCore.Stage val)
	{
		if (CinemachineCinemachineCoreStage_TypeID == -1)
		{
			CinemachineCinemachineCoreStage_TypeID = getTypeId(L, typeof(CinemachineCore.Stage), out var _);
			if (CinemachineCinemachineCoreStage_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(CinemachineCore.Stage));
				CinemachineCinemachineCoreStage_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, CinemachineCinemachineCoreStage_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, CinemachineCinemachineCoreStage_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Cinemachine.CinemachineCore.Stage ,value=" + val);
			}
			Lua.lua_getref(L, CinemachineCinemachineCoreStage_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out CinemachineCore.Stage val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != CinemachineCinemachineCoreStage_TypeID)
			{
				throw new Exception("invalid userdata for Cinemachine.CinemachineCore.Stage");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Cinemachine.CinemachineCore.Stage");
			}
			val = (CinemachineCore.Stage)field;
		}
		else
		{
			val = (CinemachineCore.Stage)objectCasters.GetCaster(typeof(CinemachineCore.Stage))(L, index, null);
		}
	}

	public void UpdateCinemachineCinemachineCoreStage(IntPtr L, int index, CinemachineCore.Stage val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != CinemachineCinemachineCoreStage_TypeID)
			{
				throw new Exception("invalid userdata for Cinemachine.CinemachineCore.Stage");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Cinemachine.CinemachineCore.Stage ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushDGTweeningEase(IntPtr L, Ease val)
	{
		if (DGTweeningEase_TypeID == -1)
		{
			DGTweeningEase_TypeID = getTypeId(L, typeof(Ease), out var _);
			if (DGTweeningEase_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(Ease));
				DGTweeningEase_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, DGTweeningEase_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, DGTweeningEase_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for DG.Tweening.Ease ,value=" + val);
			}
			Lua.lua_getref(L, DGTweeningEase_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out Ease val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != DGTweeningEase_TypeID)
			{
				throw new Exception("invalid userdata for DG.Tweening.Ease");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for DG.Tweening.Ease");
			}
			val = (Ease)field;
		}
		else
		{
			val = (Ease)objectCasters.GetCaster(typeof(Ease))(L, index, null);
		}
	}

	public void UpdateDGTweeningEase(IntPtr L, int index, Ease val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != DGTweeningEase_TypeID)
			{
				throw new Exception("invalid userdata for DG.Tweening.Ease");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for DG.Tweening.Ease ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayModulesBigWorldEL2CType(IntPtr L, EL2CType val)
	{
		if (LensGameplayModulesBigWorldEL2CType_TypeID == -1)
		{
			LensGameplayModulesBigWorldEL2CType_TypeID = getTypeId(L, typeof(EL2CType), out var _);
			if (LensGameplayModulesBigWorldEL2CType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EL2CType));
				LensGameplayModulesBigWorldEL2CType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayModulesBigWorldEL2CType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayModulesBigWorldEL2CType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.Modules.BigWorld.EL2CType ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayModulesBigWorldEL2CType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EL2CType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEL2CType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EL2CType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.Modules.BigWorld.EL2CType");
			}
			val = (EL2CType)field;
		}
		else
		{
			val = (EL2CType)objectCasters.GetCaster(typeof(EL2CType))(L, index, null);
		}
	}

	public void UpdateLensGameplayModulesBigWorldEL2CType(IntPtr L, int index, EL2CType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayModulesBigWorldEL2CType_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.Modules.BigWorld.EL2CType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.Modules.BigWorld.EL2CType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushLensGameplayUIEAchievementEvent(IntPtr L, EAchievementEvent val)
	{
		if (LensGameplayUIEAchievementEvent_TypeID == -1)
		{
			LensGameplayUIEAchievementEvent_TypeID = getTypeId(L, typeof(EAchievementEvent), out var _);
			if (LensGameplayUIEAchievementEvent_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EAchievementEvent));
				LensGameplayUIEAchievementEvent_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, LensGameplayUIEAchievementEvent_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, LensGameplayUIEAchievementEvent_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Lens.Gameplay.UI.EAchievementEvent ,value=" + val);
			}
			Lua.lua_getref(L, LensGameplayUIEAchievementEvent_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EAchievementEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIEAchievementEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.EAchievementEvent");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Lens.Gameplay.UI.EAchievementEvent");
			}
			val = (EAchievementEvent)field;
		}
		else
		{
			val = (EAchievementEvent)objectCasters.GetCaster(typeof(EAchievementEvent))(L, index, null);
		}
	}

	public void UpdateLensGameplayUIEAchievementEvent(IntPtr L, int index, EAchievementEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != LensGameplayUIEAchievementEvent_TypeID)
			{
				throw new Exception("invalid userdata for Lens.Gameplay.UI.EAchievementEvent");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Lens.Gameplay.UI.EAchievementEvent ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayFunctionModuleForbidEForbidModuleType(IntPtr L, EForbidModuleType val)
	{
		if (AzurGameplayFunctionModuleForbidEForbidModuleType_TypeID == -1)
		{
			AzurGameplayFunctionModuleForbidEForbidModuleType_TypeID = getTypeId(L, typeof(EForbidModuleType), out var _);
			if (AzurGameplayFunctionModuleForbidEForbidModuleType_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EForbidModuleType));
				AzurGameplayFunctionModuleForbidEForbidModuleType_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayFunctionModuleForbidEForbidModuleType_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayFunctionModuleForbidEForbidModuleType_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.FunctionModuleForbid.EForbidModuleType ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayFunctionModuleForbidEForbidModuleType_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EForbidModuleType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayFunctionModuleForbidEForbidModuleType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.FunctionModuleForbid.EForbidModuleType");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.FunctionModuleForbid.EForbidModuleType");
			}
			val = (EForbidModuleType)field;
		}
		else
		{
			val = (EForbidModuleType)objectCasters.GetCaster(typeof(EForbidModuleType))(L, index, null);
		}
	}

	public void UpdateAzurGameplayFunctionModuleForbidEForbidModuleType(IntPtr L, int index, EForbidModuleType val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayFunctionModuleForbidEForbidModuleType_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.FunctionModuleForbid.EForbidModuleType");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.FunctionModuleForbid.EForbidModuleType ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayGameEventEGamepadFocusTaskUI(IntPtr L, EGamepadFocusTaskUI val)
	{
		if (AzurGameplayGameEventEGamepadFocusTaskUI_TypeID == -1)
		{
			AzurGameplayGameEventEGamepadFocusTaskUI_TypeID = getTypeId(L, typeof(EGamepadFocusTaskUI), out var _);
			if (AzurGameplayGameEventEGamepadFocusTaskUI_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EGamepadFocusTaskUI));
				AzurGameplayGameEventEGamepadFocusTaskUI_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayGameEventEGamepadFocusTaskUI_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayGameEventEGamepadFocusTaskUI_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.GameEvent.EGamepadFocusTaskUI ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayGameEventEGamepadFocusTaskUI_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EGamepadFocusTaskUI val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayGameEventEGamepadFocusTaskUI_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.GameEvent.EGamepadFocusTaskUI");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.GameEvent.EGamepadFocusTaskUI");
			}
			val = (EGamepadFocusTaskUI)field;
		}
		else
		{
			val = (EGamepadFocusTaskUI)objectCasters.GetCaster(typeof(EGamepadFocusTaskUI))(L, index, null);
		}
	}

	public void UpdateAzurGameplayGameEventEGamepadFocusTaskUI(IntPtr L, int index, EGamepadFocusTaskUI val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayGameEventEGamepadFocusTaskUI_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.GameEvent.EGamepadFocusTaskUI");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.GameEvent.EGamepadFocusTaskUI ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}

	public void PushAzurGameplayGameEventEMainCityLeftHudFocusEvent(IntPtr L, EMainCityLeftHudFocusEvent val)
	{
		if (AzurGameplayGameEventEMainCityLeftHudFocusEvent_TypeID == -1)
		{
			AzurGameplayGameEventEMainCityLeftHudFocusEvent_TypeID = getTypeId(L, typeof(EMainCityLeftHudFocusEvent), out var _);
			if (AzurGameplayGameEventEMainCityLeftHudFocusEvent_EnumRef == -1)
			{
				Utils.LoadCSTable(L, typeof(EMainCityLeftHudFocusEvent));
				AzurGameplayGameEventEMainCityLeftHudFocusEvent_EnumRef = LuaRef.luaL_ref(L, LuaIndexes.LUA_REGISTRYINDEX);
			}
		}
		if (LuaRef.xlua_tryget_cachedud(L, (int)val, AzurGameplayGameEventEMainCityLeftHudFocusEvent_EnumRef) != 1)
		{
			if (!CopyByValue.Pack(LuaRef.xlua_pushstruct(L, 4u, AzurGameplayGameEventEMainCityLeftHudFocusEvent_TypeID), 0, (int)val))
			{
				throw new Exception("pack fail fail for Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent ,value=" + val);
			}
			Lua.lua_getref(L, AzurGameplayGameEventEMainCityLeftHudFocusEvent_EnumRef);
			LuaRef.lua_pushvalue(L, -2);
			LuaRef.xlua_rawseti(L, -2, (long)val);
			Lua.lua_pop(L, 1);
		}
	}

	public void Get(IntPtr L, int index, out EMainCityLeftHudFocusEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayGameEventEMainCityLeftHudFocusEvent_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent");
			}
			if (!CopyByValue.UnPack(LuaRef.lua_touserdata(L, index), 0, out int field))
			{
				throw new Exception("unpack fail for Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent");
			}
			val = (EMainCityLeftHudFocusEvent)field;
		}
		else
		{
			val = (EMainCityLeftHudFocusEvent)objectCasters.GetCaster(typeof(EMainCityLeftHudFocusEvent))(L, index, null);
		}
	}

	public void UpdateAzurGameplayGameEventEMainCityLeftHudFocusEvent(IntPtr L, int index, EMainCityLeftHudFocusEvent val)
	{
		if (LuaRef.lua_type(L, index) == LuaTypes.LUA_TUSERDATA)
		{
			if (LuaRef.xlua_gettypeid(L, index) != AzurGameplayGameEventEMainCityLeftHudFocusEvent_TypeID)
			{
				throw new Exception("invalid userdata for Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent");
			}
			if (!CopyByValue.Pack(LuaRef.lua_touserdata(L, index), 0, (int)val))
			{
				throw new Exception("pack fail for Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent ,value=" + val);
			}
			return;
		}
		throw new Exception("try to update a data with lua type:" + LuaRef.lua_type(L, index));
	}
}
