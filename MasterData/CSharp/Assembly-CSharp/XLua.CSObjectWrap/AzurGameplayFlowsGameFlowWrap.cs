using System;
using Azur.Gameplay.Flows;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayFlowsGameFlowWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GameFlow);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "Ctor", _m_Ctor);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 5, 1);
		Utils.RegisterFunc(L, -4, "StartFlow", _m_StartFlow_xlua_st_);
		Utils.RegisterFunc(L, -4, "InterruptCurrentFlow", _m_InterruptCurrentFlow_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartNextTaskManually", _m_StartNextTaskManually_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGUIPanelEnable", _m_SetGUIPanelEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGUIPanelText", _m_SetGUIPanelText_xlua_st_);
		Utils.RegisterFunc(L, -2, "flowEvent", _g_get_flowEvent);
		Utils.RegisterFunc(L, -2, "pool", _g_get_pool);
		Utils.RegisterFunc(L, -2, "CurRunningFlow", _g_get_CurRunningFlow);
		Utils.RegisterFunc(L, -2, "inLoading", _g_get_inLoading);
		Utils.RegisterFunc(L, -2, "startNextTaskManually", _g_get_startNextTaskManually);
		Utils.RegisterFunc(L, -1, "startNextTaskManually", _s_set_startNextTaskManually);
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
				GameFlow o = new GameFlow();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Flows.GameFlow constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Ctor(IntPtr L)
	{
		try
		{
			((GameFlow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Ctor();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((GameFlow)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartFlow_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EFlowType>(L, 1) && objectTranslator.Assignable<BaseFlowArgs>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out EFlowType v);
				BaseFlowArgs args = (BaseFlowArgs)objectTranslator.GetObject(L, 2, typeof(BaseFlowArgs));
				bool forceRestart = LuaRef.lua_toboolean(L, 3);
				GameFlow.StartFlow(v, args, forceRestart);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EFlowType>(L, 1) && objectTranslator.Assignable<BaseFlowArgs>(L, 2))
			{
				objectTranslator.Get(L, 1, out EFlowType v2);
				BaseFlowArgs args2 = (BaseFlowArgs)objectTranslator.GetObject(L, 2, typeof(BaseFlowArgs));
				GameFlow.StartFlow(v2, args2);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EFlowType>(L, 1))
			{
				objectTranslator.Get(L, 1, out EFlowType v3);
				GameFlow.StartFlow(v3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Flows.GameFlow.StartFlow!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InterruptCurrentFlow_xlua_st_(IntPtr L)
	{
		try
		{
			GameFlow.InterruptCurrentFlow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartNextTaskManually_xlua_st_(IntPtr L)
	{
		try
		{
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGUIPanelEnable_xlua_st_(IntPtr L)
	{
		try
		{
			LuaRef.lua_toboolean(L, 1);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGUIPanelText_xlua_st_(IntPtr L)
	{
		try
		{
			Lua.lua_tostring(L, 1);
			Lua.lua_tostring(L, 2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flowEvent(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, GameFlow.flowEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pool(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, GameFlow.pool);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CurRunningFlow(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, GameFlow.CurRunningFlow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inLoading(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, GameFlow.inLoading);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_startNextTaskManually(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, GameFlow.startNextTaskManually);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_startNextTaskManually(IntPtr L)
	{
		try
		{
			GameFlow.startNextTaskManually = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
