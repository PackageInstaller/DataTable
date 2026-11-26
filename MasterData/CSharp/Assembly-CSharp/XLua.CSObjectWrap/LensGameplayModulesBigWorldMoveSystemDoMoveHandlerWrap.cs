using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.MoveSystem;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldMoveSystemDoMoveHandlerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DoMoveHandler);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 13, 7, 6);
		Utils.RegisterFunc(L, -3, "CreateOrGetNewBehaviors", _m_CreateOrGetNewBehaviors);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "GetPostPipeline", _m_GetPostPipeline);
		Utils.RegisterFunc(L, -3, "WithTimer", _m_WithTimer);
		Utils.RegisterFunc(L, -3, "WithAutoFinish", _m_WithAutoFinish);
		Utils.RegisterFunc(L, -3, "WithHandlerAutoFinish", _m_WithHandlerAutoFinish);
		Utils.RegisterFunc(L, -3, "WithOnFinishCallback", _m_WithOnFinishCallback);
		Utils.RegisterFunc(L, -3, "WithAngularVelocity", _m_WithAngularVelocity);
		Utils.RegisterFunc(L, -3, "WithDirChangeSlerpTime", _m_WithDirChangeSlerpTime);
		Utils.RegisterFunc(L, -3, "WithSpeedAcceleration", _m_WithSpeedAcceleration);
		Utils.RegisterFunc(L, -3, "IsFinish", _m_IsFinish);
		Utils.RegisterFunc(L, -3, "Kill", _m_Kill);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "CanHandlerAutoFinish", _g_get_CanHandlerAutoFinish);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "IsValid", _g_get_IsValid);
		Utils.RegisterFunc(L, -2, "behaviors", _g_get_behaviors);
		Utils.RegisterFunc(L, -2, "timer", _g_get_timer);
		Utils.RegisterFunc(L, -2, "onKillCB", _g_get_onKillCB);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "IsValid", _s_set_IsValid);
		Utils.RegisterFunc(L, -1, "behaviors", _s_set_behaviors);
		Utils.RegisterFunc(L, -1, "timer", _s_set_timer);
		Utils.RegisterFunc(L, -1, "onKillCB", _s_set_onKillCB);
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
				DoMoveHandler o = new DoMoveHandler();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.MoveSystem.DoMoveHandler constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateOrGetNewBehaviors(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<SteeringBehavior> o = ((DoMoveHandler)objectTranslator.FastGetCSObj(L, 1)).CreateOrGetNewBehaviors();
			objectTranslator.Push(L, o);
			return 1;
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
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			DoMoveHandlerFactory owner = (DoMoveHandlerFactory)objectTranslator.GetObject(L, 2, typeof(DoMoveHandlerFactory));
			List<SteeringBehavior> behaviors = (List<SteeringBehavior>)objectTranslator.GetObject(L, 3, typeof(List<SteeringBehavior>));
			doMoveHandler.Init(owner, behaviors);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPostPipeline(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MovePostPipeline postPipeline = ((DoMoveHandler)objectTranslator.FastGetCSObj(L, 1)).GetPostPipeline();
			objectTranslator.Push(L, postPipeline);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithTimer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			float countDown = (float)LuaRef.lua_tonumber(L, 2);
			DoMoveHandler o = doMoveHandler.WithTimer(countDown);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithAutoFinish(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			bool autoFinish = LuaRef.lua_toboolean(L, 2);
			DoMoveHandler o = doMoveHandler.WithAutoFinish(autoFinish);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithHandlerAutoFinish(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			bool autoFinish = LuaRef.lua_toboolean(L, 2);
			DoMoveHandler o = doMoveHandler.WithHandlerAutoFinish(autoFinish);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithOnFinishCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			Action callback = objectTranslator.GetDelegate<Action>(L, 2);
			DoMoveHandler o = doMoveHandler.WithOnFinishCallback(callback);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithAngularVelocity(IntPtr L)
	{
		try
		{
			DoMoveHandler doMoveHandler = (DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float angularVelocity = (float)LuaRef.lua_tonumber(L, 2);
			doMoveHandler.WithAngularVelocity(angularVelocity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithDirChangeSlerpTime(IntPtr L)
	{
		try
		{
			DoMoveHandler doMoveHandler = (DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float dirChangeSlerpTime = (float)LuaRef.lua_tonumber(L, 2);
			doMoveHandler.WithDirChangeSlerpTime(dirChangeSlerpTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_WithSpeedAcceleration(IntPtr L)
	{
		try
		{
			DoMoveHandler doMoveHandler = (DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float speedAcceleration = (float)LuaRef.lua_tonumber(L, 2);
			doMoveHandler.WithSpeedAcceleration(speedAcceleration);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFinish(IntPtr L)
	{
		try
		{
			bool value = ((DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsFinish();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Kill(IntPtr L)
	{
		try
		{
			((DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Kill();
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
			((DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanHandlerAutoFinish(IntPtr L)
	{
		try
		{
			DoMoveHandler doMoveHandler = (DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, doMoveHandler.CanHandlerAutoFinish);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			DoMoveHandler doMoveHandler = (DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, doMoveHandler.objIndex);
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
			DoMoveHandler doMoveHandler = (DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, doMoveHandler.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsValid(IntPtr L)
	{
		try
		{
			DoMoveHandler doMoveHandler = (DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, doMoveHandler.IsValid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_behaviors(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, doMoveHandler.behaviors);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, doMoveHandler.timer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onKillCB(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DoMoveHandler doMoveHandler = (DoMoveHandler)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, doMoveHandler.onKillCB);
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
			((DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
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
			((DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsValid(IntPtr L)
	{
		try
		{
			((DoMoveHandler)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsValid = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_behaviors(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DoMoveHandler)objectTranslator.FastGetCSObj(L, 1)).behaviors = (List<SteeringBehavior>)objectTranslator.GetObject(L, 2, typeof(List<SteeringBehavior>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DoMoveHandler)objectTranslator.FastGetCSObj(L, 1)).timer = (Timer)objectTranslator.GetObject(L, 2, typeof(Timer));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onKillCB(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((DoMoveHandler)objectTranslator.FastGetCSObj(L, 1)).onKillCB = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
