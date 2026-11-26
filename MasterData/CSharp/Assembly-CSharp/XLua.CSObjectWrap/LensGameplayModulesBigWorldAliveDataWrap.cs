using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Service;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Modules.BigWorld;
using Pathfinding.RVO;
using SpaceNavigation;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldAliveDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AliveData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 31, 42, 8);
		Utils.RegisterFunc(L, -3, "SetPopperPartyObserveState", _m_SetPopperPartyObserveState);
		Utils.RegisterFunc(L, -3, "SetEntityId", _m_SetEntityId);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "SetPlayerNetworkState", _m_SetPlayerNetworkState);
		Utils.RegisterFunc(L, -3, "GetModelScale", _m_GetModelScale);
		Utils.RegisterFunc(L, -3, "SetOwner", _m_SetOwner);
		Utils.RegisterFunc(L, -3, "SetIsLocalLogic", _m_SetIsLocalLogic);
		Utils.RegisterFunc(L, -3, "SetOwnSkillId", _m_SetOwnSkillId);
		Utils.RegisterFunc(L, -3, "SetUnitConfig", _m_SetUnitConfig);
		Utils.RegisterFunc(L, -3, "SetUnitPropertyConfig", _m_SetUnitPropertyConfig);
		Utils.RegisterFunc(L, -3, "SetAllPropertyValue", _m_SetAllPropertyValue);
		Utils.RegisterFunc(L, -3, "SetAllBasePropertyValue", _m_SetAllBasePropertyValue);
		Utils.RegisterFunc(L, -3, "InvokeElementCountChangedHandle", _m_InvokeElementCountChangedHandle);
		Utils.RegisterFunc(L, -3, "AddElementCountChangedHandle", _m_AddElementCountChangedHandle);
		Utils.RegisterFunc(L, -3, "RemoveElementCountChangedHandle", _m_RemoveElementCountChangedHandle);
		Utils.RegisterFunc(L, -3, "AddElementSyncInfo", _m_AddElementSyncInfo);
		Utils.RegisterFunc(L, -3, "RemoveElementSyncInfo", _m_RemoveElementSyncInfo);
		Utils.RegisterFunc(L, -3, "SetFluentBehaviorType", _m_SetFluentBehaviorType);
		Utils.RegisterFunc(L, -3, "SetAliveState", _m_SetAliveState);
		Utils.RegisterFunc(L, -3, "SetOnMount", _m_SetOnMount);
		Utils.RegisterFunc(L, -3, "GetShieldId", _m_GetShieldId);
		Utils.RegisterFunc(L, -3, "SetRVOController", _m_SetRVOController);
		Utils.RegisterFunc(L, -3, "InvokePlayAudioHandler", _m_InvokePlayAudioHandler);
		Utils.RegisterFunc(L, -3, "OnSyncServerData", _m_OnSyncServerData);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -3, "SyncServerBaseData", _m_SyncServerBaseData);
		Utils.RegisterFunc(L, -3, "elementAddHandler", _e_elementAddHandler);
		Utils.RegisterFunc(L, -3, "elementRemoveHandler", _e_elementRemoveHandler);
		Utils.RegisterFunc(L, -3, "playAudioHandler", _e_playAudioHandler);
		Utils.RegisterFunc(L, -3, "elementCountChangedHandler", _e_elementCountChangedHandler);
		Utils.RegisterFunc(L, -2, "elementProperty", _g_get_elementProperty);
		Utils.RegisterFunc(L, -2, "skillSyncInfo", _g_get_skillSyncInfo);
		Utils.RegisterFunc(L, -2, "aliveProperty", _g_get_aliveProperty);
		Utils.RegisterFunc(L, -2, "controlProperty", _g_get_controlProperty);
		Utils.RegisterFunc(L, -2, "elementControlTagDecayProperty", _g_get_elementControlTagDecayProperty);
		Utils.RegisterFunc(L, -2, "characterControlProperty", _g_get_characterControlProperty);
		Utils.RegisterFunc(L, -2, "aliveState", _g_get_aliveState);
		Utils.RegisterFunc(L, -2, "aiProperty", _g_get_aiProperty);
		Utils.RegisterFunc(L, -2, "elementSyncList", _g_get_elementSyncList);
		Utils.RegisterFunc(L, -2, "skillProperty", _g_get_skillProperty);
		Utils.RegisterFunc(L, -2, "damageRecordProperty", _g_get_damageRecordProperty);
		Utils.RegisterFunc(L, -2, "hitRecordProperty", _g_get_hitRecordProperty);
		Utils.RegisterFunc(L, -2, "consumeRecordProperty", _g_get_consumeRecordProperty);
		Utils.RegisterFunc(L, -2, "bloodDecayRecordProperty", _g_get_bloodDecayRecordProperty);
		Utils.RegisterFunc(L, -2, "moveProperty", _g_get_moveProperty);
		Utils.RegisterFunc(L, -2, "summonProperty", _g_get_summonProperty);
		Utils.RegisterFunc(L, -2, "banishProperty", _g_get_banishProperty);
		Utils.RegisterFunc(L, -2, "weaponProperty", _g_get_weaponProperty);
		Utils.RegisterFunc(L, -2, "accessoryProperty", _g_get_accessoryProperty);
		Utils.RegisterFunc(L, -2, "kiBoCardProperty", _g_get_kiBoCardProperty);
		Utils.RegisterFunc(L, -2, "collectProperty", _g_get_collectProperty);
		Utils.RegisterFunc(L, -2, "fluentBehaviorType", _g_get_fluentBehaviorType);
		Utils.RegisterFunc(L, -2, "OnMount", _g_get_OnMount);
		Utils.RegisterFunc(L, -2, "onWalk", _g_get_onWalk);
		Utils.RegisterFunc(L, -2, "unitConfig", _g_get_unitConfig);
		Utils.RegisterFunc(L, -2, "unitPropertyConfig", _g_get_unitPropertyConfig);
		Utils.RegisterFunc(L, -2, "owner", _g_get_owner);
		Utils.RegisterFunc(L, -2, "ownSkillId", _g_get_ownSkillId);
		Utils.RegisterFunc(L, -2, "RVOCtrl", _g_get_RVOCtrl);
		Utils.RegisterFunc(L, -2, "SpaceRVOAgent", _g_get_SpaceRVOAgent);
		Utils.RegisterFunc(L, -2, "source_pet_guid", _g_get_source_pet_guid);
		Utils.RegisterFunc(L, -2, "onlineMode", _g_get_onlineMode);
		Utils.RegisterFunc(L, -2, "isMainControl", _g_get_isMainControl);
		Utils.RegisterFunc(L, -2, "isLocalLogic", _g_get_isLocalLogic);
		Utils.RegisterFunc(L, -2, "doMoveProperty", _g_get_doMoveProperty);
		Utils.RegisterFunc(L, -2, "IsInPopperPartyObserveState", _g_get_IsInPopperPartyObserveState);
		Utils.RegisterFunc(L, -2, "inputVector", _g_get_inputVector);
		Utils.RegisterFunc(L, -2, "changePlayerNetworkStateHandler", _g_get_changePlayerNetworkStateHandler);
		Utils.RegisterFunc(L, -2, "UUID", _g_get_UUID);
		Utils.RegisterFunc(L, -2, "playerNetworkState", _g_get_playerNetworkState);
		Utils.RegisterFunc(L, -2, "IsBeKill", _g_get_IsBeKill);
		Utils.RegisterFunc(L, -2, "isFading", _g_get_isFading);
		Utils.RegisterFunc(L, -1, "onWalk", _s_set_onWalk);
		Utils.RegisterFunc(L, -1, "source_pet_guid", _s_set_source_pet_guid);
		Utils.RegisterFunc(L, -1, "inputVector", _s_set_inputVector);
		Utils.RegisterFunc(L, -1, "changePlayerNetworkStateHandler", _s_set_changePlayerNetworkStateHandler);
		Utils.RegisterFunc(L, -1, "UUID", _s_set_UUID);
		Utils.RegisterFunc(L, -1, "playerNetworkState", _s_set_playerNetworkState);
		Utils.RegisterFunc(L, -1, "IsBeKill", _s_set_IsBeKill);
		Utils.RegisterFunc(L, -1, "isFading", _s_set_isFading);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (LuaRef.lua_gettop(L) == 1)
			{
				AliveData o = new AliveData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPopperPartyObserveState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			bool isIn = LuaRef.lua_toboolean(L, 3);
			aliveData.SetPopperPartyObserveState(handle, isIn);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityId(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			aliveData.SetEntityId(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			aliveData.Init(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerNetworkState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerNetworkState v);
			aliveData.SetPlayerNetworkState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetModelScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 modelScale = ((AliveData)objectTranslator.FastGetCSObj(L, 1)).GetModelScale();
			objectTranslator.PushUnityEngineVector3(L, modelScale);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOwner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle owner = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			aliveData.SetOwner(owner);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsLocalLogic(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isLocalLogic = LuaRef.lua_toboolean(L, 2);
			aliveData.SetIsLocalLogic(isLocalLogic);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOwnSkillId(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int ownSkillId = LuaRef.xlua_tointeger(L, 2);
			aliveData.SetOwnSkillId(ownSkillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUnitConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDUnit v);
			aliveData.SetUnitConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUnitPropertyConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TDUnitProperty v);
			aliveData.SetUnitPropertyConfig(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllPropertyValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, BattlePropertyData> allPropertyValue = (Dictionary<int, BattlePropertyData>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, BattlePropertyData>));
			aliveData.SetAllPropertyValue(allPropertyValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllBasePropertyValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<Dictionary<int, AttrInfo>>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				Dictionary<int, AttrInfo> baseAttritube = (Dictionary<int, AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, AttrInfo>));
				bool isLocal = LuaRef.lua_toboolean(L, 3);
				bool serverSync = LuaRef.lua_toboolean(L, 4);
				aliveData.SetAllBasePropertyValue(baseAttritube, isLocal, serverSync);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Dictionary<int, AttrInfo>>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Dictionary<int, AttrInfo> baseAttritube2 = (Dictionary<int, AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, AttrInfo>));
				bool isLocal2 = LuaRef.lua_toboolean(L, 3);
				aliveData.SetAllBasePropertyValue(baseAttritube2, isLocal2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Dictionary<int, AttrInfo>>(L, 2))
			{
				Dictionary<int, AttrInfo> baseAttritube3 = (Dictionary<int, AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, AttrInfo>));
				aliveData.SetAllBasePropertyValue(baseAttritube3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData.SetAllBasePropertyValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeElementCountChangedHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EElementCountChangedEvent v);
			int cnt = LuaRef.xlua_tointeger(L, 3);
			aliveData.InvokeElementCountChangedHandle(v, cnt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddElementCountChangedHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			Action<EElementCountChangedEvent, int> handle = objectTranslator.GetDelegate<Action<EElementCountChangedEvent, int>>(L, 2);
			aliveData.AddElementCountChangedHandle(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveElementCountChangedHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			Action<EElementCountChangedEvent, int> handle = objectTranslator.GetDelegate<Action<EElementCountChangedEvent, int>>(L, 2);
			aliveData.RemoveElementCountChangedHandle(handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddElementSyncInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			ElementSyncInfo data = (ElementSyncInfo)objectTranslator.GetObject(L, 2, typeof(ElementSyncInfo));
			aliveData.AddElementSyncInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveElementSyncInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			ElementSyncInfo data = (ElementSyncInfo)objectTranslator.GetObject(L, 2, typeof(ElementSyncInfo));
			aliveData.RemoveElementSyncInfo(data);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFluentBehaviorType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFluentBehaviorType v);
			aliveData.SetFluentBehaviorType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAliveState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EEntityAliveState v);
			aliveData.SetAliveState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOnMount(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool onMount = LuaRef.lua_toboolean(L, 2);
			aliveData.SetOnMount(onMount);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShieldId(IntPtr L)
	{
		try
		{
			int shieldId = ((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetShieldId();
			LuaRef.xlua_pushinteger(L, shieldId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRVOController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			RVOController rvoController = (RVOController)objectTranslator.GetObject(L, 2, typeof(RVOController));
			SpaceRVOAgent spaceRvoAgent = (SpaceRVOAgent)objectTranslator.GetObject(L, 3, typeof(SpaceRVOAgent));
			aliveData.SetRVOController(rvoController, spaceRvoAgent);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokePlayAudioHandler(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			aliveData.InvokePlayAudioHandler(path);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSyncServerData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<BaseServerData>(L, 2))
			{
				BaseServerData serverData = (BaseServerData)objectTranslator.GetObject(L, 2, typeof(BaseServerData));
				aliveData.OnSyncServerData(serverData);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<ESyncServerDataType>(L, 2) && objectTranslator.Assignable<BaseServerData>(L, 3))
			{
				objectTranslator.Get(L, 2, out ESyncServerDataType v);
				BaseServerData serverData2 = (BaseServerData)objectTranslator.GetObject(L, 3, typeof(BaseServerData));
				aliveData.OnSyncServerData(v, serverData2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData.OnSyncServerData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReborn(IntPtr L)
	{
		try
		{
			((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncServerBaseData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Dictionary<int, AttrInfo>>(L, 2))
			{
				Dictionary<int, AttrInfo> d = (Dictionary<int, AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, AttrInfo>));
				aliveData.SyncServerBaseData(d);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EntitySyncBlock>(L, 2))
			{
				objectTranslator.Get(L, 2, out EntitySyncBlock v);
				aliveData.SyncServerBaseData(v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData.SyncServerBaseData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.elementProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillSyncInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.skillSyncInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aliveProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.aliveProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controlProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.controlProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementControlTagDecayProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.elementControlTagDecayProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterControlProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.characterControlProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aliveState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.aliveState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aiProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.aiProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementSyncList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.elementSyncList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.skillProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_damageRecordProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.damageRecordProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hitRecordProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.hitRecordProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_consumeRecordProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.consumeRecordProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bloodDecayRecordProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.bloodDecayRecordProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.moveProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_summonProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.summonProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_banishProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.banishProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_weaponProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.weaponProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_accessoryProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.accessoryProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoCardProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.kiBoCardProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collectProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.collectProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fluentBehaviorType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.fluentBehaviorType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnMount(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveData.OnMount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onWalk(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveData.onWalk);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.unitConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_unitPropertyConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.unitPropertyConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_owner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.owner);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ownSkillId(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, aliveData.ownSkillId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RVOCtrl(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.RVOCtrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SpaceRVOAgent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.SpaceRVOAgent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_source_pet_guid(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, aliveData.source_pet_guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onlineMode(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.onlineMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isMainControl(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveData.isMainControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLocalLogic(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveData.isLocalLogic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_doMoveProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.doMoveProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInPopperPartyObserveState(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveData.IsInPopperPartyObserveState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inputVector(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector2(L, aliveData.inputVector);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_changePlayerNetworkStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.changePlayerNetworkStateHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UUID(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, aliveData.UUID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerNetworkState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveData.playerNetworkState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsBeKill(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveData.IsBeKill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFading(IntPtr L)
	{
		try
		{
			AliveData aliveData = (AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, aliveData.isFading);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onWalk(IntPtr L)
	{
		try
		{
			((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).onWalk = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_source_pet_guid(IntPtr L)
	{
		try
		{
			((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).source_pet_guid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inputVector(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			aliveData.inputVector = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_changePlayerNetworkStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveData)objectTranslator.FastGetCSObj(L, 1)).changePlayerNetworkStateHandler = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UUID(IntPtr L)
	{
		try
		{
			((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UUID = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playerNetworkState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPlayerNetworkState v);
			aliveData.playerNetworkState = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsBeKill(IntPtr L)
	{
		try
		{
			((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsBeKill = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isFading(IntPtr L)
	{
		try
		{
			((AliveData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isFading = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_elementAddHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			Action<ElementSyncInfo> action = objectTranslator.GetDelegate<Action<ElementSyncInfo>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<Lens.Gameplay.Modules.BigWorld.ElementSyncInfo>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					aliveData.elementAddHandler += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					aliveData.elementAddHandler -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData.elementAddHandler!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_elementRemoveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			Action<ElementSyncInfo> action = objectTranslator.GetDelegate<Action<ElementSyncInfo>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<Lens.Gameplay.Modules.BigWorld.ElementSyncInfo>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					aliveData.elementRemoveHandler += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					aliveData.elementRemoveHandler -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData.elementRemoveHandler!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_playAudioHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<string>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					aliveData.playAudioHandler += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					aliveData.playAudioHandler -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData.playAudioHandler!");
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_elementCountChangedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			AliveData aliveData = (AliveData)objectTranslator.FastGetCSObj(L, 1);
			Action<EElementCountChangedEvent, int> action = objectTranslator.GetDelegate<Action<EElementCountChangedEvent, int>>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action<Lens.Gameplay.Modules.BigWorld.EElementCountChangedEvent, int>!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					aliveData.elementCountChangedHandler += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					aliveData.elementCountChangedHandler -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveData.elementCountChangedHandler!");
		return 0;
	}
}
