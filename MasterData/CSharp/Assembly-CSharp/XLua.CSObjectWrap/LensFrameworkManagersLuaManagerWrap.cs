using System;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersLuaManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LuaManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Start", _m_Start);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "Tick", _m_Tick);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 11, 1, 1);
		Utils.RegisterFunc(L, -4, "GetLuaEnv", _m_GetLuaEnv_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReadBytesFiles", _m_ReadBytesFiles_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsLuaStarted", _m_IsLuaStarted_xlua_st_);
		Utils.RegisterFunc(L, -4, "DoString", _m_DoString_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTable", _m_GetTable_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoadLuaLanguage", _m_LoadLuaLanguage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetConfigTable", _m_GetConfigTable_xlua_st_);
		Utils.RegisterFunc(L, -4, "UIOpen", _m_UIOpen_xlua_st_);
		Utils.RegisterFunc(L, -4, "UIClose", _m_UIClose_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckUIOpened", _m_CheckUIOpened_xlua_st_);
		Utils.RegisterFunc(L, -2, "isUseFastReadConfig", _g_get_isUseFastReadConfig);
		Utils.RegisterFunc(L, -1, "isUseFastReadConfig", _s_set_isUseFastReadConfig);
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
				LuaManager o = new LuaManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.LuaManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaManager luaManager = (LuaManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<LuaManager>.Options>(L, 2))
			{
				Singleton<LuaManager>.Options options = (Singleton<LuaManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<LuaManager>.Options));
				luaManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				luaManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.LuaManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLuaEnv_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaEnv luaEnv = LuaManager.GetLuaEnv();
			objectTranslator.Push(L, luaEnv);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReadBytesFiles_xlua_st_(IntPtr L)
	{
		try
		{
			byte[] str = LuaManager.ReadBytesFiles(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLuaStarted_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = LuaManager.IsLuaStarted();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Start(IntPtr L)
	{
		try
		{
			LuaManager luaManager = (LuaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string main = Lua.lua_tostring(L, 2);
				bool isOpenLuaDebug = LuaRef.lua_toboolean(L, 3);
				luaManager.Start(main, isOpenLuaDebug);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string main2 = Lua.lua_tostring(L, 2);
				luaManager.Start(main2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.LuaManager.Start!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((LuaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Tick(IntPtr L)
	{
		try
		{
			((LuaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Tick();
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
			((LuaManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoString_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object[] o = LuaManager.DoString(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTable_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaTable table = LuaManager.GetTable(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, table);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadLuaLanguage_xlua_st_(IntPtr L)
	{
		try
		{
			LuaManager.LoadLuaLanguage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetConfigTable_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LuaTable configTable = LuaManager.GetConfigTable(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, configTable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UIOpen_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				string pageName = Lua.lua_tostring(L, 1);
				LuaTable options = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				LuaManager.UIOpen(pageName, options, callback);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE))
			{
				string pageName2 = Lua.lua_tostring(L, 1);
				LuaTable options2 = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
				LuaManager.UIOpen(pageName2, options2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				LuaManager.UIOpen(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.LuaManager.UIOpen!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UIClose_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				string pageName = Lua.lua_tostring(L, 1);
				LuaTable options = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				LuaManager.UIClose(pageName, options, callback);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE))
			{
				string pageName2 = Lua.lua_tostring(L, 1);
				LuaTable options2 = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
				LuaManager.UIClose(pageName2, options2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				LuaManager.UIClose(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.LuaManager.UIClose!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckUIOpened_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE) && objectTranslator.Assignable<Action<bool>>(L, 3))
			{
				string pageName = Lua.lua_tostring(L, 1);
				LuaTable options = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 3);
				bool value = LuaManager.CheckUIOpened(pageName, options, callback);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TTABLE))
			{
				string pageName2 = Lua.lua_tostring(L, 1);
				LuaTable options2 = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
				bool value2 = LuaManager.CheckUIOpened(pageName2, options2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				bool value3 = LuaManager.CheckUIOpened(Lua.lua_tostring(L, 1));
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.LuaManager.CheckUIOpened!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isUseFastReadConfig(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, LuaManager.isUseFastReadConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isUseFastReadConfig(IntPtr L)
	{
		try
		{
			LuaManager.isUseFastReadConfig = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
