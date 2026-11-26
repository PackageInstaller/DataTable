using System;
using Azur.Gameplay.Log;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayLogMJLogWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MJLog);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "InitWebUpLoadLog", _m_InitWebUpLoadLog);
		Utils.RegisterFunc(L, -3, "UpdateWebUpLoadLog", _m_UpdateWebUpLoadLog);
		Utils.RegisterFunc(L, -3, "SetLogUrl", _m_SetLogUrl);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 10, 1, 0);
		Utils.RegisterFunc(L, -4, "CreateInstance", _m_CreateInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsGuideDebugEnabled", _m_IsGuideDebugEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsGuideInfoEnabled", _m_IsGuideInfoEnabled_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogDebug", _m_LogDebug_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogInfo", _m_LogInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogWarning", _m_LogWarning_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogImportant", _m_LogImportant_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogError", _m_LogError_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogException", _m_LogException_xlua_st_);
		Utils.RegisterFunc(L, -2, "Instance", _g_get_Instance);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.Log.MJLog does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MJLog o = MJLog.CreateInstance();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MJLog mJLog = (MJLog)objectTranslator.FastGetCSObj(L, 1);
			ILogConfig initConfig = (ILogConfig)objectTranslator.GetObject(L, 2, typeof(ILogConfig));
			mJLog.Initialize(initConfig);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitWebUpLoadLog(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MJLog mJLog = (MJLog)objectTranslator.FastGetCSObj(L, 1);
			WebUpLoadLogInitData initData = (WebUpLoadLogInitData)objectTranslator.GetObject(L, 2, typeof(WebUpLoadLogInitData));
			mJLog.InitWebUpLoadLog(initData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateWebUpLoadLog(IntPtr L)
	{
		try
		{
			MJLog mJLog = (MJLog)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string openId = Lua.lua_tostring(L, 2);
			uint playerId = LuaRef.xlua_touint(L, 3);
			mJLog.UpdateWebUpLoadLog(openId, playerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLogUrl(IntPtr L)
	{
		try
		{
			MJLog mJLog = (MJLog)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string logUrl = Lua.lua_tostring(L, 2);
			mJLog.SetLogUrl(logUrl);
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
			((MJLog)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGuideDebugEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MJLog.IsGuideDebugEnabled();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGuideInfoEnabled_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MJLog.IsGuideInfoEnabled();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogDebug_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2))
			{
				Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule _);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Lua.lua_tostring(L, 1);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule _);
				LuaRef.lua_toboolean(L, 3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Log.MJLog.LogDebug!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2))
			{
				Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule _);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Lua.lua_tostring(L, 1);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule _);
				LuaRef.lua_toboolean(L, 3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Log.MJLog.LogInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogWarning_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2))
			{
				Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule _);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				Lua.lua_tostring(L, 1);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule _);
				LuaRef.lua_toboolean(L, 3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Log.MJLog.LogWarning!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogImportant_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2))
			{
				string format = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule v);
				MJLog.LogImportant(format, v);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				MJLog.LogImportant(Lua.lua_tostring(L, 1));
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string format2 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule v2);
				MJLog.LogImportant(noStacktrace: LuaRef.lua_toboolean(L, 3), format: format2, module: v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Log.MJLog.LogImportant!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogError_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2))
			{
				string format = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule v);
				MJLog.LogError(format, v);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				MJLog.LogError(Lua.lua_tostring(L, 1));
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<ELogModule>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				string format2 = Lua.lua_tostring(L, 1);
				objectTranslator.Get(L, 2, out ELogModule v2);
				MJLog.LogError(noStacktrace: LuaRef.lua_toboolean(L, 3), format: format2, module: v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Log.MJLog.LogError!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogException_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Exception>(L, 1) && objectTranslator.Assignable<ELogModule>(L, 2))
			{
				Exception ex = (Exception)objectTranslator.GetObject(L, 1, typeof(Exception));
				objectTranslator.Get(L, 2, out ELogModule v);
				MJLog.LogException(ex, v);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Exception>(L, 1))
			{
				MJLog.LogException((Exception)objectTranslator.GetObject(L, 1, typeof(Exception)));
				return 0;
			}
		}
		catch (Exception ex2)
		{
			return Lua.luaL_error(L, "c# exception:" + ex2);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Log.MJLog.LogException!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MJLog.Instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
