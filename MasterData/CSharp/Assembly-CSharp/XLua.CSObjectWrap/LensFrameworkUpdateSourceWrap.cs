using System;
using Lens.Framework;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUpdateSourceWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UpdateSource);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 16, 4, 2);
		Utils.RegisterFunc(L, -4, "AddIndependentUpdate", _m_AddIndependentUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddIndependentLateUpdate", _m_AddIndependentLateUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveIndependentUpdate", _m_RemoveIndependentUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddUpdateEventHandler", _m_AddUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveUpdateEventHandler", _m_RemoveUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddFixedUpdateEventHandler", _m_AddFixedUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveFixedUpdateEventHandler", _m_RemoveFixedUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddLateUpdateEventHandler", _m_AddLateUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveLateUpdateEventHandler", _m_RemoveLateUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddAfterLastUpdateEventHandler", _m_AddAfterLastUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveAfterLastUpdateEventHandler", _m_RemoveAfterLastUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddAfterLateUpdateEventHandler", _m_AddAfterLateUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveAfterLateUpdateEventHandler", _m_RemoveAfterLateUpdateEventHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnableLateFixedUpdate", _m_EnableLateFixedUpdate_xlua_st_);
		Utils.RegisterFunc(L, -4, "lateFixedUpdateEventHandler", _e_lateFixedUpdateEventHandler);
		Utils.RegisterFunc(L, -2, "mono", _g_get_mono);
		Utils.RegisterFunc(L, -2, "TotalUpdateCount", _g_get_TotalUpdateCount);
		Utils.RegisterFunc(L, -2, "updatePercent", _g_get_updatePercent);
		Utils.RegisterFunc(L, -2, "UpdateCount", _g_get_UpdateCount);
		Utils.RegisterFunc(L, -1, "updatePercent", _s_set_updatePercent);
		Utils.RegisterFunc(L, -1, "UpdateCount", _s_set_UpdateCount);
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
				UpdateSource o = new UpdateSource();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UpdateSource constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			((UpdateSource)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Initialize();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddIndependentUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			Action action = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
			string remark = Lua.lua_tostring(L, 2);
			UpdateSource.AddIndependentUpdate(action, remark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddIndependentLateUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			Action onLateUpdate = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
			string remark = Lua.lua_tostring(L, 2);
			UpdateSource.AddIndependentLateUpdate(onLateUpdate, remark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveIndependentUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			UpdateSource.RemoveIndependentUpdate(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			Action action = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
			string remark = Lua.lua_tostring(L, 2);
			UpdateSource.AddUpdateEventHandler(action, remark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			UpdateSource.RemoveUpdateEventHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFixedUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			Action action = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
			string remark = Lua.lua_tostring(L, 2);
			UpdateSource.AddFixedUpdateEventHandler(action, remark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveFixedUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			UpdateSource.RemoveFixedUpdateEventHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddLateUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			Action action = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
			string remark = Lua.lua_tostring(L, 2);
			UpdateSource.AddLateUpdateEventHandler(action, remark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveLateUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			UpdateSource.RemoveLateUpdateEventHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAfterLastUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			Action action = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
			string remark = Lua.lua_tostring(L, 2);
			UpdateSource.AddAfterLastUpdateEventHandler(action, remark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAfterLastUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			UpdateSource.RemoveAfterLastUpdateEventHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddAfterLateUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			Action action = ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1);
			string remark = Lua.lua_tostring(L, 2);
			UpdateSource.AddAfterLateUpdateEventHandler(action, remark);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAfterLateUpdateEventHandler_xlua_st_(IntPtr L)
	{
		try
		{
			UpdateSource.RemoveAfterLateUpdateEventHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableLateFixedUpdate_xlua_st_(IntPtr L)
	{
		try
		{
			UpdateSource.EnableLateFixedUpdate(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mono(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, UpdateSource.mono);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TotalUpdateCount(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, UpdateSource.TotalUpdateCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_updatePercent(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, UpdateSource.updatePercent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UpdateCount(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, UpdateSource.UpdateCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_updatePercent(IntPtr L)
	{
		try
		{
			UpdateSource.updatePercent = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_UpdateCount(IntPtr L)
	{
		try
		{
			UpdateSource.UpdateCount = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_lateFixedUpdateEventHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			if (action == null)
			{
				return Lua.luaL_error(L, "#2 need System.Action!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				UpdateSource.lateFixedUpdateEventHandler += action;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				UpdateSource.lateFixedUpdateEventHandler -= action;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UpdateSource.lateFixedUpdateEventHandler!");
	}
}
