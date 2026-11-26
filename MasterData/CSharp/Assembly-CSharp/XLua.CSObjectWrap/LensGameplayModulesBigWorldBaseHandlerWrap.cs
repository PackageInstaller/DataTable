using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBaseHandlerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BaseHandler);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 18, 18);
		Utils.RegisterFunc(L, -3, "AddUIEventHandler", _m_AddUIEventHandler);
		Utils.RegisterFunc(L, -3, "RemoveUIEventHandler", _m_RemoveUIEventHandler);
		Utils.RegisterFunc(L, -3, "AddEnterStateHandler", _m_AddEnterStateHandler);
		Utils.RegisterFunc(L, -3, "RemoveEnterStateHandler", _m_RemoveEnterStateHandler);
		Utils.RegisterFunc(L, -3, "AddExitStateHandler", _m_AddExitStateHandler);
		Utils.RegisterFunc(L, -3, "RemoveExitStateHandler", _m_RemoveExitStateHandler);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "shakerHandler", _g_get_shakerHandler);
		Utils.RegisterFunc(L, -2, "customShakerHandler", _g_get_customShakerHandler);
		Utils.RegisterFunc(L, -2, "moveHandler", _g_get_moveHandler);
		Utils.RegisterFunc(L, -2, "checkMoveTarget", _g_get_checkMoveTarget);
		Utils.RegisterFunc(L, -2, "setPreVelocityHandler", _g_get_setPreVelocityHandler);
		Utils.RegisterFunc(L, -2, "stateChange", _g_get_stateChange);
		Utils.RegisterFunc(L, -2, "aliveStateChangeHandler", _g_get_aliveStateChangeHandler);
		Utils.RegisterFunc(L, -2, "lookAtHandle", _g_get_lookAtHandle);
		Utils.RegisterFunc(L, -2, "uiEventHandler", _g_get_uiEventHandler);
		Utils.RegisterFunc(L, -2, "boardCastEventHandler", _g_get_boardCastEventHandler);
		Utils.RegisterFunc(L, -2, "boardCastEventPerfectHandler", _g_get_boardCastEventPerfectHandler);
		Utils.RegisterFunc(L, -2, "customElementExecuteRuleHandler", _g_get_customElementExecuteRuleHandler);
		Utils.RegisterFunc(L, -2, "enterStateHandler", _g_get_enterStateHandler);
		Utils.RegisterFunc(L, -2, "exitStateHandler", _g_get_exitStateHandler);
		Utils.RegisterFunc(L, -2, "animatorStateChangeHandler", _g_get_animatorStateChangeHandler);
		Utils.RegisterFunc(L, -2, "onFsmStateChange", _g_get_onFsmStateChange);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "shakerHandler", _s_set_shakerHandler);
		Utils.RegisterFunc(L, -1, "customShakerHandler", _s_set_customShakerHandler);
		Utils.RegisterFunc(L, -1, "moveHandler", _s_set_moveHandler);
		Utils.RegisterFunc(L, -1, "checkMoveTarget", _s_set_checkMoveTarget);
		Utils.RegisterFunc(L, -1, "setPreVelocityHandler", _s_set_setPreVelocityHandler);
		Utils.RegisterFunc(L, -1, "stateChange", _s_set_stateChange);
		Utils.RegisterFunc(L, -1, "aliveStateChangeHandler", _s_set_aliveStateChangeHandler);
		Utils.RegisterFunc(L, -1, "lookAtHandle", _s_set_lookAtHandle);
		Utils.RegisterFunc(L, -1, "uiEventHandler", _s_set_uiEventHandler);
		Utils.RegisterFunc(L, -1, "boardCastEventHandler", _s_set_boardCastEventHandler);
		Utils.RegisterFunc(L, -1, "boardCastEventPerfectHandler", _s_set_boardCastEventPerfectHandler);
		Utils.RegisterFunc(L, -1, "customElementExecuteRuleHandler", _s_set_customElementExecuteRuleHandler);
		Utils.RegisterFunc(L, -1, "enterStateHandler", _s_set_enterStateHandler);
		Utils.RegisterFunc(L, -1, "exitStateHandler", _s_set_exitStateHandler);
		Utils.RegisterFunc(L, -1, "animatorStateChangeHandler", _s_set_animatorStateChangeHandler);
		Utils.RegisterFunc(L, -1, "onFsmStateChange", _s_set_onFsmStateChange);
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
				BaseHandler o = new BaseHandler();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BaseHandler constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddUIEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EUIEventType, BaseEventArgs> item = objectTranslator.GetDelegate<Action<EUIEventType, BaseEventArgs>>(L, 2);
			baseHandler.AddUIEventHandler(item);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveUIEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EUIEventType, BaseEventArgs> item = objectTranslator.GetDelegate<Action<EUIEventType, BaseEventArgs>>(L, 2);
			baseHandler.RemoveUIEventHandler(item);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEnterStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EAnimationType> handler = objectTranslator.GetDelegate<Action<EAnimationType>>(L, 2);
			baseHandler.AddEnterStateHandler(handler);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEnterStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EAnimationType> handler = objectTranslator.GetDelegate<Action<EAnimationType>>(L, 2);
			baseHandler.RemoveEnterStateHandler(handler);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddExitStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EAnimationType> handler = objectTranslator.GetDelegate<Action<EAnimationType>>(L, 2);
			baseHandler.AddExitStateHandler(handler);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveExitStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			Action<EAnimationType> handler = objectTranslator.GetDelegate<Action<EAnimationType>>(L, 2);
			baseHandler.RemoveExitStateHandler(handler);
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
			((BaseHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			BaseHandler baseHandler = (BaseHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseHandler.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			BaseHandler baseHandler = (BaseHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseHandler.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shakerHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.shakerHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customShakerHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.customShakerHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.moveHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_checkMoveTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.checkMoveTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setPreVelocityHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.setPreVelocityHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stateChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.stateChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aliveStateChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.aliveStateChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.lookAtHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.uiEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_boardCastEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.boardCastEventHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_boardCastEventPerfectHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.boardCastEventPerfectHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_customElementExecuteRuleHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.customElementExecuteRuleHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enterStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.enterStateHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_exitStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.exitStateHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animatorStateChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.animatorStateChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onFsmStateChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseHandler baseHandler = (BaseHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseHandler.onFsmStateChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((BaseHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((BaseHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_shakerHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).shakerHandler = objectTranslator.GetDelegate<Action<CameraShakeData, MyFloat>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_customShakerHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).customShakerHandler = objectTranslator.GetDelegate<Action<List<MyVector3>, List<MyVector3>, List<MyVector3>, MyFloat, int>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).moveHandler = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_checkMoveTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).checkMoveTarget = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setPreVelocityHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).setPreVelocityHandler = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stateChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).stateChange = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_aliveStateChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).aliveStateChangeHandler = (EventListHandler<EEntityAliveState>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EEntityAliveState>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookAtHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).lookAtHandle = objectTranslator.GetDelegate<Action<int, MyFloat, bool>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_uiEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).uiEventHandler = (EventListHandler<EUIEventType, BaseEventArgs>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EUIEventType, BaseEventArgs>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_boardCastEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).boardCastEventHandler = (EventListHandler<EBoardCastEventType, int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EBoardCastEventType, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_boardCastEventPerfectHandler(IntPtr L)
	{
		throw new NotImplementedException();
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_customElementExecuteRuleHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).customElementExecuteRuleHandler = objectTranslator.GetDelegate<BaseHandler.CustomElementExecuteDelegate>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enterStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).enterStateHandler = objectTranslator.GetDelegate<Action<EAnimationType>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_exitStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).exitStateHandler = objectTranslator.GetDelegate<Action<EAnimationType>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animatorStateChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).animatorStateChangeHandler = (EventListHandler<int, StateNotifyType, string>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int, StateNotifyType, string>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onFsmStateChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseHandler)objectTranslator.FastGetCSObj(L, 1)).onFsmStateChange = (EventListHandler<EFsmStateType, EFsmStateType>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EFsmStateType, EFsmStateType>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
