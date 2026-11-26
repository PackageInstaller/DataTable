using System;
using System.Collections.Generic;
using Gameplay.Modules.Service.BigWorld.AttributeService;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldAliveHandlerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AliveHandler);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 22, 34, 33);
		Utils.RegisterFunc(L, -3, "AddOnLogicActiveChangeHandler", _m_AddOnLogicActiveChangeHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnLogicActiveChangeHandler", _m_RemoveOnLogicActiveChangeHandler);
		Utils.RegisterFunc(L, -3, "AddOnShowActiveChangeHandler", _m_AddOnShowActiveChangeHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnShowActiveChangeHandler", _m_RemoveOnShowActiveChangeHandler);
		Utils.RegisterFunc(L, -3, "AddOnColliderActiveChangeHandler", _m_AddOnColliderActiveChangeHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnColliderActiveChangeHandler", _m_RemoveOnColliderActiveChangeHandler);
		Utils.RegisterFunc(L, -3, "AddEffectDataChangeHandler", _m_AddEffectDataChangeHandler);
		Utils.RegisterFunc(L, -3, "RemoveEffectDataChangeHandler", _m_RemoveEffectDataChangeHandler);
		Utils.RegisterFunc(L, -3, "AddOnHudRegisterHandler", _m_AddOnHudRegisterHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnHudRegisterHandler", _m_RemoveOnHudRegisterHandler);
		Utils.RegisterFunc(L, -3, "AddOnHudUnregisterHandler", _m_AddOnHudUnregisterHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnHudUnregisterHandler", _m_RemoveOnHudUnregisterHandler);
		Utils.RegisterFunc(L, -3, "InvokeTriggerEventElementHandler", _m_InvokeTriggerEventElementHandler);
		Utils.RegisterFunc(L, -3, "AddOnRailMoveCompletedHandler", _m_AddOnRailMoveCompletedHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnRailMoveCompletedHandler", _m_RemoveOnRailMoveCompletedHandler);
		Utils.RegisterFunc(L, -3, "AddOnRailMoveChangeControlHandler", _m_AddOnRailMoveChangeControlHandler);
		Utils.RegisterFunc(L, -3, "RemoveOnRailMoveChangeControlHandler", _m_RemoveOnRailMoveChangeControlHandler);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "AddCustomListenerWithIntParam", _m_AddCustomListenerWithIntParam);
		Utils.RegisterFunc(L, -3, "AddAttributeCacheUpdateHandler", _m_AddAttributeCacheUpdateHandler);
		Utils.RegisterFunc(L, -3, "RemoveAttributeCacheUpdateHandler", _m_RemoveAttributeCacheUpdateHandler);
		Utils.RegisterFunc(L, -3, "InvokeAttributeCacheUpdateHandler", _m_InvokeAttributeCacheUpdateHandler);
		Utils.RegisterFunc(L, -2, "elementTriggerHandler", _g_get_elementTriggerHandler);
		Utils.RegisterFunc(L, -2, "onColliderActiveChangeHandler", _g_get_onColliderActiveChangeHandler);
		Utils.RegisterFunc(L, -2, "onShowActiveChangeHandler", _g_get_onShowActiveChangeHandler);
		Utils.RegisterFunc(L, -2, "onLogicActiveChangeHandler", _g_get_onLogicActiveChangeHandler);
		Utils.RegisterFunc(L, -2, "onEffecyHideDataChange", _g_get_onEffecyHideDataChange);
		Utils.RegisterFunc(L, -2, "onDealDamageHandler", _g_get_onDealDamageHandler);
		Utils.RegisterFunc(L, -2, "onDeadHandler", _g_get_onDeadHandler);
		Utils.RegisterFunc(L, -2, "onCommonDamageRecordHandler", _g_get_onCommonDamageRecordHandler);
		Utils.RegisterFunc(L, -2, "onUncommonDamageRecordHandler", _g_get_onUncommonDamageRecordHandler);
		Utils.RegisterFunc(L, -2, "onElementEffectType", _g_get_onElementEffectType);
		Utils.RegisterFunc(L, -2, "onExecuteStackElement", _g_get_onExecuteStackElement);
		Utils.RegisterFunc(L, -2, "OnDodgeElementHandler", _g_get_OnDodgeElementHandler);
		Utils.RegisterFunc(L, -2, "onWeakPointChangeHandler", _g_get_onWeakPointChangeHandler);
		Utils.RegisterFunc(L, -2, "onWeakLastDamageChangeTimeHandler", _g_get_onWeakLastDamageChangeTimeHandler);
		Utils.RegisterFunc(L, -2, "onLevalChangeHandler", _g_get_onLevalChangeHandler);
		Utils.RegisterFunc(L, -2, "customEventHandler", _g_get_customEventHandler);
		Utils.RegisterFunc(L, -2, "fadeHandler", _g_get_fadeHandler);
		Utils.RegisterFunc(L, -2, "onCastSkill", _g_get_onCastSkill);
		Utils.RegisterFunc(L, -2, "JumpedHandler", _g_get_JumpedHandler);
		Utils.RegisterFunc(L, -2, "autoMoveHandler", _g_get_autoMoveHandler);
		Utils.RegisterFunc(L, -2, "hitCollectionStepChangeHandler", _g_get_hitCollectionStepChangeHandler);
		Utils.RegisterFunc(L, -2, "refreshPlayerMoveAxis", _g_get_refreshPlayerMoveAxis);
		Utils.RegisterFunc(L, -2, "skillEventHandler", _g_get_skillEventHandler);
		Utils.RegisterFunc(L, -2, "SkillSyncEventHandler", _g_get_SkillSyncEventHandler);
		Utils.RegisterFunc(L, -2, "elementEventHandler", _g_get_elementEventHandler);
		Utils.RegisterFunc(L, -2, "eggTakeUpHandler", _g_get_eggTakeUpHandler);
		Utils.RegisterFunc(L, -2, "eggDestroyHandler", _g_get_eggDestroyHandler);
		Utils.RegisterFunc(L, -2, "eggTakeUpEndHandler", _g_get_eggTakeUpEndHandler);
		Utils.RegisterFunc(L, -2, "startCalculateDamageHandler", _g_get_startCalculateDamageHandler);
		Utils.RegisterFunc(L, -2, "endCalculateDamageHandler", _g_get_endCalculateDamageHandler);
		Utils.RegisterFunc(L, -2, "hudRegisterHandler", _g_get_hudRegisterHandler);
		Utils.RegisterFunc(L, -2, "hudUnregisterHandler", _g_get_hudUnregisterHandler);
		Utils.RegisterFunc(L, -2, "railMoveCompletedHandler", _g_get_railMoveCompletedHandler);
		Utils.RegisterFunc(L, -2, "railMoveChangeControlHandler", _g_get_railMoveChangeControlHandler);
		Utils.RegisterFunc(L, -1, "elementTriggerHandler", _s_set_elementTriggerHandler);
		Utils.RegisterFunc(L, -1, "onColliderActiveChangeHandler", _s_set_onColliderActiveChangeHandler);
		Utils.RegisterFunc(L, -1, "onShowActiveChangeHandler", _s_set_onShowActiveChangeHandler);
		Utils.RegisterFunc(L, -1, "onLogicActiveChangeHandler", _s_set_onLogicActiveChangeHandler);
		Utils.RegisterFunc(L, -1, "onEffecyHideDataChange", _s_set_onEffecyHideDataChange);
		Utils.RegisterFunc(L, -1, "onDealDamageHandler", _s_set_onDealDamageHandler);
		Utils.RegisterFunc(L, -1, "onDeadHandler", _s_set_onDeadHandler);
		Utils.RegisterFunc(L, -1, "onCommonDamageRecordHandler", _s_set_onCommonDamageRecordHandler);
		Utils.RegisterFunc(L, -1, "onUncommonDamageRecordHandler", _s_set_onUncommonDamageRecordHandler);
		Utils.RegisterFunc(L, -1, "onElementEffectType", _s_set_onElementEffectType);
		Utils.RegisterFunc(L, -1, "onExecuteStackElement", _s_set_onExecuteStackElement);
		Utils.RegisterFunc(L, -1, "OnDodgeElementHandler", _s_set_OnDodgeElementHandler);
		Utils.RegisterFunc(L, -1, "onWeakPointChangeHandler", _s_set_onWeakPointChangeHandler);
		Utils.RegisterFunc(L, -1, "onWeakLastDamageChangeTimeHandler", _s_set_onWeakLastDamageChangeTimeHandler);
		Utils.RegisterFunc(L, -1, "onLevalChangeHandler", _s_set_onLevalChangeHandler);
		Utils.RegisterFunc(L, -1, "fadeHandler", _s_set_fadeHandler);
		Utils.RegisterFunc(L, -1, "onCastSkill", _s_set_onCastSkill);
		Utils.RegisterFunc(L, -1, "JumpedHandler", _s_set_JumpedHandler);
		Utils.RegisterFunc(L, -1, "autoMoveHandler", _s_set_autoMoveHandler);
		Utils.RegisterFunc(L, -1, "hitCollectionStepChangeHandler", _s_set_hitCollectionStepChangeHandler);
		Utils.RegisterFunc(L, -1, "refreshPlayerMoveAxis", _s_set_refreshPlayerMoveAxis);
		Utils.RegisterFunc(L, -1, "skillEventHandler", _s_set_skillEventHandler);
		Utils.RegisterFunc(L, -1, "SkillSyncEventHandler", _s_set_SkillSyncEventHandler);
		Utils.RegisterFunc(L, -1, "elementEventHandler", _s_set_elementEventHandler);
		Utils.RegisterFunc(L, -1, "eggTakeUpHandler", _s_set_eggTakeUpHandler);
		Utils.RegisterFunc(L, -1, "eggDestroyHandler", _s_set_eggDestroyHandler);
		Utils.RegisterFunc(L, -1, "eggTakeUpEndHandler", _s_set_eggTakeUpEndHandler);
		Utils.RegisterFunc(L, -1, "startCalculateDamageHandler", _s_set_startCalculateDamageHandler);
		Utils.RegisterFunc(L, -1, "endCalculateDamageHandler", _s_set_endCalculateDamageHandler);
		Utils.RegisterFunc(L, -1, "hudRegisterHandler", _s_set_hudRegisterHandler);
		Utils.RegisterFunc(L, -1, "hudUnregisterHandler", _s_set_hudUnregisterHandler);
		Utils.RegisterFunc(L, -1, "railMoveCompletedHandler", _s_set_railMoveCompletedHandler);
		Utils.RegisterFunc(L, -1, "railMoveChangeControlHandler", _s_set_railMoveChangeControlHandler);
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
				AliveHandler o = new AliveHandler();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.AliveHandler constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnLogicActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<bool> action = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			aliveHandler.AddOnLogicActiveChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnLogicActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<bool> action = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			aliveHandler.RemoveOnLogicActiveChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnShowActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<bool, int> action = objectTranslator.GetDelegate<Action<bool, int>>(L, 2);
			aliveHandler.AddOnShowActiveChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnShowActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<bool, int> action = objectTranslator.GetDelegate<Action<bool, int>>(L, 2);
			aliveHandler.RemoveOnShowActiveChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnColliderActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<bool> action = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			aliveHandler.AddOnColliderActiveChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnColliderActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<bool> action = objectTranslator.GetDelegate<Action<bool>>(L, 2);
			aliveHandler.RemoveOnColliderActiveChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEffectDataChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			aliveHandler.AddEffectDataChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEffectDataChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			aliveHandler.RemoveEffectDataChangeHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnHudRegisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 2);
			aliveHandler.AddOnHudRegisterHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnHudRegisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 2);
			aliveHandler.RemoveOnHudRegisterHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnHudUnregisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 2);
			aliveHandler.AddOnHudUnregisterHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnHudUnregisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 2);
			aliveHandler.RemoveOnHudUnregisterHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeTriggerEventElementHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			ElementTriggerDataBase triggerData = (ElementTriggerDataBase)objectTranslator.GetObject(L, 2, typeof(ElementTriggerDataBase));
			aliveHandler.InvokeTriggerEventElementHandler(triggerData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnRailMoveCompletedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 2);
			aliveHandler.AddOnRailMoveCompletedHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnRailMoveCompletedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int> action = objectTranslator.GetDelegate<Action<int>>(L, 2);
			aliveHandler.RemoveOnRailMoveCompletedHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnRailMoveChangeControlHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int, int, int> action = objectTranslator.GetDelegate<Action<int, int, int>>(L, 2);
			aliveHandler.AddOnRailMoveChangeControlHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnRailMoveChangeControlHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int, int, int> action = objectTranslator.GetDelegate<Action<int, int, int>>(L, 2);
			aliveHandler.RemoveOnRailMoveChangeControlHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((AliveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCustomListenerWithIntParam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			int eventId = LuaRef.xlua_tointeger(L, 2);
			Action<int> handler = objectTranslator.GetDelegate<Action<int>>(L, 3);
			aliveHandler.AddCustomListenerWithIntParam(eventId, handler);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAttributeCacheUpdateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int, EntryInfo> action = objectTranslator.GetDelegate<Action<int, EntryInfo>>(L, 2);
			aliveHandler.AddAttributeCacheUpdateHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAttributeCacheUpdateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<int, EntryInfo> action = objectTranslator.GetDelegate<Action<int, EntryInfo>>(L, 2);
			aliveHandler.RemoveAttributeCacheUpdateHandler(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InvokeAttributeCacheUpdateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out EntryInfo v);
			aliveHandler.InvokeAttributeCacheUpdateHandler(key, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementTriggerHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.elementTriggerHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onColliderActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onColliderActiveChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onShowActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onShowActiveChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onLogicActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onLogicActiveChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onEffecyHideDataChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onEffecyHideDataChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onDealDamageHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onDealDamageHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onDeadHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onDeadHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onCommonDamageRecordHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onCommonDamageRecordHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onUncommonDamageRecordHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onUncommonDamageRecordHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onElementEffectType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onElementEffectType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onExecuteStackElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onExecuteStackElement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnDodgeElementHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.OnDodgeElementHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onWeakPointChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onWeakPointChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onWeakLastDamageChangeTimeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onWeakLastDamageChangeTimeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onLevalChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onLevalChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.customEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fadeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.fadeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onCastSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.onCastSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_JumpedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.JumpedHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoMoveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.autoMoveHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hitCollectionStepChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.hitCollectionStepChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_refreshPlayerMoveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.refreshPlayerMoveAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.skillEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SkillSyncEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.SkillSyncEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_elementEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.elementEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eggTakeUpHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.eggTakeUpHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eggDestroyHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.eggDestroyHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_eggTakeUpEndHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.eggTakeUpEndHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startCalculateDamageHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.startCalculateDamageHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_endCalculateDamageHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.endCalculateDamageHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hudRegisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.hudRegisterHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hudUnregisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.hudUnregisterHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_railMoveCompletedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.railMoveCompletedHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_railMoveChangeControlHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AliveHandler aliveHandler = (AliveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, aliveHandler.railMoveChangeControlHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementTriggerHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).elementTriggerHandler = (ElementTriggerHandler)objectTranslator.GetObject(L, 2, typeof(ElementTriggerHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onColliderActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onColliderActiveChangeHandler = (EventListHandler<bool>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<bool>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onShowActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onShowActiveChangeHandler = (EventListHandler<bool, int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<bool, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onLogicActiveChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onLogicActiveChangeHandler = (EventListHandler<bool>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<bool>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onEffecyHideDataChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onEffecyHideDataChange = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onDealDamageHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onDealDamageHandler = (EventListHandler<EntityHandle, EntityHandle>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EntityHandle, EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onDeadHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onDeadHandler = (EventListHandler<EntityHandle>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onCommonDamageRecordHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onCommonDamageRecordHandler = (EventListHandler<DamageRecord>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<DamageRecord>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onUncommonDamageRecordHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onUncommonDamageRecordHandler = (EventListHandler<DamageRecord>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<DamageRecord>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onElementEffectType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onElementEffectType = (EventListHandler<AliveData, AliveData, List<int>>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<AliveData, AliveData, List<int>>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onExecuteStackElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onExecuteStackElement = (EventListHandler<EntityHandle, EntityHandle, int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EntityHandle, EntityHandle, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OnDodgeElementHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).OnDodgeElementHandler = (EventListHandler<EntityHandle>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onWeakPointChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onWeakPointChangeHandler = (EventListHandler<EntityHandle>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onWeakLastDamageChangeTimeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onWeakLastDamageChangeTimeHandler = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onLevalChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onLevalChangeHandler = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fadeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).fadeHandler = (EventListHandler<int, float>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int, float>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onCastSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).onCastSkill = (EventListHandler<SkillProperty.Skill>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<SkillProperty.Skill>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_JumpedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).JumpedHandler = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoMoveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).autoMoveHandler = (EventListHandler<EMoveState>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EMoveState>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hitCollectionStepChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).hitCollectionStepChangeHandler = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_refreshPlayerMoveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).refreshPlayerMoveAxis = (EventListHandler<Vector3, Vector2>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<Vector3, Vector2>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).skillEventHandler = (SkillEventHandler)objectTranslator.GetObject(L, 2, typeof(SkillEventHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SkillSyncEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).SkillSyncEventHandler = (SkillSyncEventHandler)objectTranslator.GetObject(L, 2, typeof(SkillSyncEventHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_elementEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).elementEventHandler = (ElementEventHandler)objectTranslator.GetObject(L, 2, typeof(ElementEventHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eggTakeUpHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).eggTakeUpHandler = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eggDestroyHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).eggDestroyHandler = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_eggTakeUpEndHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).eggTakeUpEndHandler = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_startCalculateDamageHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).startCalculateDamageHandler = (EventListHandler<EntityHandle>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_endCalculateDamageHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).endCalculateDamageHandler = (EventListHandler<EntityHandle>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hudRegisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).hudRegisterHandler = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hudUnregisterHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).hudUnregisterHandler = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_railMoveCompletedHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).railMoveCompletedHandler = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_railMoveChangeControlHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((AliveHandler)objectTranslator.FastGetCSObj(L, 1)).railMoveChangeControlHandler = (EventListHandler<int, int, int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int, int, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
