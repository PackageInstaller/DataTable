using System;
using Azur.Gameplay.Modules.AzurSystem;
using Lens.Gameplay.Login;
using MJUnionSDK;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayLoginLoginManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LoginManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 22, 1, 1);
		Utils.RegisterFunc(L, -4, "InitializeListener", _m_InitializeListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqEnterGame", _m_ReqEnterGame_xlua_st_);
		Utils.RegisterFunc(L, -4, "SdkLogout", _m_SdkLogout_xlua_st_);
		Utils.RegisterFunc(L, -4, "SdkLoginin", _m_SdkLoginin_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsSeverOpen", _m_GetIsSeverOpen_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogoutAccount", _m_LogoutAccount_xlua_st_);
		Utils.RegisterFunc(L, -4, "CloseAccount", _m_CloseAccount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsSeverToken", _m_GetIsSeverToken_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsSeverOpenAllCheck", _m_GetIsSeverOpenAllCheck_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetIsOpenInterim", _m_SetIsOpenInterim_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetOpenInterim", _m_GetOpenInterim_xlua_st_);
		Utils.RegisterFunc(L, -4, "NotOpenInterim", _m_NotOpenInterim_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExitGame", _m_ExitGame_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsDevLogin", _m_GetIsDevLogin_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAnnouncementOnLogin", _m_GetAnnouncementOnLogin_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGateWayData", _m_GetGateWayData_xlua_st_);
		Utils.RegisterFunc(L, -4, "Back2Login", _m_Back2Login_xlua_st_);
		Utils.RegisterFunc(L, -4, "LoginStart", _m_LoginStart_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCsEnterGame", _m_GetCsEnterGame_xlua_st_);
		Utils.RegisterFunc(L, -4, "SdkAbort", _m_SdkAbort_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqKcpReconnectLogin", _m_ReqKcpReconnectLogin_xlua_st_);
		Utils.RegisterFunc(L, -2, "lineId", _g_get_lineId);
		Utils.RegisterFunc(L, -1, "lineId", _s_set_lineId);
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
				LoginManager o = new LoginManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitializeListener_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.InitializeListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEnterGame_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				bool reconnect = LuaRef.lua_toboolean(L, 1);
				uint ntfSeq = LuaRef.xlua_touint(L, 2);
				bool isIndicator = LuaRef.lua_toboolean(L, 3);
				LoginManager.ReqEnterGame(reconnect, ntfSeq, isIndicator);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				bool reconnect2 = LuaRef.lua_toboolean(L, 1);
				uint ntfSeq2 = LuaRef.xlua_touint(L, 2);
				LoginManager.ReqEnterGame(reconnect2, ntfSeq2);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				LoginManager.ReqEnterGame(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
			if (num == 0)
			{
				LoginManager.ReqEnterGame();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager.ReqEnterGame!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SdkLogout_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.SdkLogout();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SdkLoginin_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.SdkLoginin();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsSeverOpen_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.GetIsSeverOpen(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<bool>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogoutAccount_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.LogoutAccount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseAccount_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.CloseAccount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsSeverToken_xlua_st_(IntPtr L)
	{
		try
		{
			string isSeverToken = LoginManager.GetIsSeverToken();
			Lua.lua_pushstring(L, isSeverToken);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsSeverOpenAllCheck_xlua_st_(IntPtr L)
	{
		try
		{
			bool isSeverOpenAllCheck = LoginManager.GetIsSeverOpenAllCheck();
			LuaRef.lua_pushboolean(L, isSeverOpenAllCheck);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsOpenInterim_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.SetIsOpenInterim(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOpenInterim_xlua_st_(IntPtr L)
	{
		try
		{
			bool openInterim = LoginManager.GetOpenInterim();
			LuaRef.lua_pushboolean(L, openInterim);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NotOpenInterim_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.NotOpenInterim();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsDevLogin_xlua_st_(IntPtr L)
	{
		try
		{
			bool isDevLogin = LoginManager.GetIsDevLogin();
			LuaRef.lua_pushboolean(L, isDevLogin);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAnnouncementOnLogin_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<AnnouncementRespond, int>>(L, 1))
			{
				LoginManager.GetAnnouncementOnLogin(objectTranslator.GetDelegate<Action<AnnouncementRespond, int>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				LoginManager.GetAnnouncementOnLogin();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager.GetAnnouncementOnLogin!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGateWayData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<AnnouncementRespond, int>>(L, 1))
			{
				LoginManager.GetGateWayData(objectTranslator.GetDelegate<Action<AnnouncementRespond, int>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				LoginManager.GetGateWayData();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager.GetGateWayData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Back2Login_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<MJSDKData>(L, 1))
			{
				LoginManager.Back2Login((MJSDKData)objectTranslator.GetObject(L, 1, typeof(MJSDKData)));
				return 0;
			}
			if (num == 0)
			{
				LoginManager.Back2Login();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager.Back2Login!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoginStart_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<MJSDKData>(L, 1))
			{
				LoginManager.LoginStart((MJSDKData)objectTranslator.GetObject(L, 1, typeof(MJSDKData)));
				return 0;
			}
			if (num == 0)
			{
				LoginManager.LoginStart();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager.LoginStart!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCsEnterGame_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool reconnect = LuaRef.lua_toboolean(L, 1);
				bool isIndicator = LuaRef.lua_toboolean(L, 2);
				CSEnterGame csEnterGame = LoginManager.GetCsEnterGame(reconnect, isIndicator);
				objectTranslator.Push(L, csEnterGame);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				CSEnterGame csEnterGame2 = LoginManager.GetCsEnterGame(LuaRef.lua_toboolean(L, 1));
				objectTranslator.Push(L, csEnterGame2);
				return 1;
			}
			if (num == 0)
			{
				CSEnterGame csEnterGame3 = LoginManager.GetCsEnterGame();
				objectTranslator.Push(L, csEnterGame3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager.GetCsEnterGame!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SdkAbort_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<MJSDKData>(L, 1))
			{
				LoginManager.SdkAbort((MJSDKData)objectTranslator.GetObject(L, 1, typeof(MJSDKData)));
				return 0;
			}
			if (num == 0)
			{
				LoginManager.SdkAbort();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Login.LoginManager.SdkAbort!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqKcpReconnectLogin_xlua_st_(IntPtr L)
	{
		try
		{
			LoginManager.ReqKcpReconnectLogin(LuaRef.xlua_touint(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lineId(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushuint(L, LoginManager.lineId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lineId(IntPtr L)
	{
		try
		{
			LoginManager.lineId = LuaRef.xlua_touint(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
