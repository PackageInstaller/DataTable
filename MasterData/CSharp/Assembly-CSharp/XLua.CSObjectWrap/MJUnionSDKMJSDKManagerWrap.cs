using System;
using System.Collections.Generic;
using Lens.Framework.Core;
using MJUnionSDK;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class MJUnionSDKMJSDKManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MJSDKManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 36, 3, 0);
		Utils.RegisterFunc(L, -4, "Init", _m_Init_xlua_st_);
		Utils.RegisterFunc(L, -4, "Login", _m_Login_xlua_st_);
		Utils.RegisterFunc(L, -4, "Logout", _m_Logout_xlua_st_);
		Utils.RegisterFunc(L, -4, "SdkExit", _m_SdkExit_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetData", _m_SetData_xlua_st_);
		Utils.RegisterFunc(L, -4, "QueryProductInfoList", _m_QueryProductInfoList_xlua_st_);
		Utils.RegisterFunc(L, -4, "Purchase", _m_Purchase_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowUserCenter", _m_ShowUserCenter_xlua_st_);
		Utils.RegisterFunc(L, -4, "HaveUserCenter", _m_HaveUserCenter_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowCustomer", _m_ShowCustomer_xlua_st_);
		Utils.RegisterFunc(L, -4, "HaveCustomer", _m_HaveCustomer_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogEvent", _m_LogEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "CloseAccount", _m_CloseAccount_xlua_st_);
		Utils.RegisterFunc(L, -4, "SdkShare", _m_SdkShare_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddListener", _m_AddListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveListener", _m_RemoveListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSdkVersion", _m_GetSdkVersion_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGameId", _m_GetGameId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAppId", _m_GetAppId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetChannelCode", _m_GetChannelCode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSubChannelCode", _m_GetSubChannelCode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetChannelVersion", _m_GetChannelVersion_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAppVersion", _m_GetAppVersion_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPackageName", _m_GetPackageName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSessionId", _m_GetSessionId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUserDetail", _m_GetUserDetail_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAgreementDic", _m_GetAgreementDic_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDeviceInfo", _m_GetDeviceInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAgreement", _m_GetAgreement_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsAcceptAgreement", _m_GetIsAcceptAgreement_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetInternalContext", _m_GetInternalContext_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetShareList", _m_GetShareList_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPersonalInfoListEnable", _m_IsPersonalInfoListEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPersonalInfoList", _m_GetPersonalInfoList_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnInitParamsReady", _e_OnInitParamsReady);
		Utils.RegisterFunc(L, -2, "IsInitParamsReady", _g_get_IsInitParamsReady);
		Utils.RegisterFunc(L, -2, "userInfo", _g_get_userInfo);
		Utils.RegisterFunc(L, -2, "isLogin", _g_get_isLogin);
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
				MJSDKManager o = new MJSDKManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MJSDKManager mJSDKManager = (MJSDKManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<SingletonMono<MJSDKManager>.Options>(L, 2))
			{
				SingletonMono<MJSDKManager>.Options options = (SingletonMono<MJSDKManager>.Options)objectTranslator.GetObject(L, 2, typeof(SingletonMono<MJSDKManager>.Options));
				mJSDKManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				mJSDKManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((MJSDKManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<MJSDKData>>(L, 1))
			{
				MJSDKManager.Init(objectTranslator.GetDelegate<Action<MJSDKData>>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				MJSDKManager.Init();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.Init!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Login_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<MJSDKData>>(L, 1))
			{
				MJSDKManager.Login(objectTranslator.GetDelegate<Action<MJSDKData>>(L, 1));
				return 0;
			}
			switch (num)
			{
			case 0:
				MJSDKManager.Login();
				return 0;
			case 2:
				if ((Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<MJSDKData>>(L, 2))
				{
					string param = Lua.lua_tostring(L, 1);
					Action<MJSDKData> callback = objectTranslator.GetDelegate<Action<MJSDKData>>(L, 2);
					MJSDKManager.Login(param, callback);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.Login!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Logout_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<MJSDKData>>(L, 1))
			{
				MJSDKManager.Logout(objectTranslator.GetDelegate<Action<MJSDKData>>(L, 1));
				return 0;
			}
			switch (num)
			{
			case 0:
				MJSDKManager.Logout();
				return 0;
			case 2:
				if ((Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<MJSDKData>>(L, 2))
				{
					string param = Lua.lua_tostring(L, 1);
					Action<MJSDKData> callback = objectTranslator.GetDelegate<Action<MJSDKData>>(L, 2);
					MJSDKManager.Logout(param, callback);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.Logout!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SdkExit_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action<MJSDKData>>(L, 1))
			{
				MJSDKManager.SdkExit(objectTranslator.GetDelegate<Action<MJSDKData>>(L, 1));
				return 0;
			}
			switch (num)
			{
			case 0:
				MJSDKManager.SdkExit();
				return 0;
			case 2:
				if ((Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<MJSDKData>>(L, 2))
				{
					string param = Lua.lua_tostring(L, 1);
					Action<MJSDKData> callback = objectTranslator.GetDelegate<Action<MJSDKData>>(L, 2);
					MJSDKManager.SdkExit(param, callback);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.SdkExit!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EMJSDKParamType v);
			string apiArgs = Lua.lua_tostring(L, 2);
			MJSDKManager.SetData(v, apiArgs);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QueryProductInfoList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string productList = Lua.lua_tostring(L, 1);
			Action<MJSDKData> callback = objectTranslator.GetDelegate<Action<MJSDKData>>(L, 2);
			MJSDKManager.QueryProductInfoList(productList, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Purchase_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out PurchaseInfo v);
			Action<MJSDKData> callback = objectTranslator.GetDelegate<Action<MJSDKData>>(L, 2);
			MJSDKManager.Purchase(v, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowUserCenter_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				bool value = MJSDKManager.ShowUserCenter();
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<bool>>(L, 1))
				{
					MJSDKManager.ShowUserCenter(objectTranslator.GetDelegate<Action<bool>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.ShowUserCenter!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HaveUserCenter_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				bool value = MJSDKManager.HaveUserCenter();
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<bool>>(L, 1))
				{
					MJSDKManager.HaveUserCenter(objectTranslator.GetDelegate<Action<bool>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.HaveUserCenter!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowCustomer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				bool value = MJSDKManager.ShowCustomer();
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<bool>>(L, 1))
				{
					MJSDKManager.ShowCustomer(objectTranslator.GetDelegate<Action<bool>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.ShowCustomer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HaveCustomer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				bool value = MJSDKManager.HaveCustomer();
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<bool>>(L, 1))
				{
					MJSDKManager.HaveCustomer(objectTranslator.GetDelegate<Action<bool>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.HaveCustomer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogEvent_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 4) || LuaRef.lua_type(L, 4) == LuaTypes.LUA_TSTRING))
			{
				string eveName = Lua.lua_tostring(L, 1);
				string baseData = Lua.lua_tostring(L, 2);
				string eventData = Lua.lua_tostring(L, 3);
				string customData = Lua.lua_tostring(L, 4);
				MJSDKManager.LogEvent(eveName, baseData, eventData, customData);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string eveName2 = Lua.lua_tostring(L, 1);
				string baseData2 = Lua.lua_tostring(L, 2);
				string eventData2 = Lua.lua_tostring(L, 3);
				MJSDKManager.LogEvent(eveName2, baseData2, eventData2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string eveName3 = Lua.lua_tostring(L, 1);
				string baseData3 = Lua.lua_tostring(L, 2);
				MJSDKManager.LogEvent(eveName3, baseData3);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				MJSDKManager.LogEvent(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.LogEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CloseAccount_xlua_st_(IntPtr L)
	{
		try
		{
			MJSDKManager.CloseAccount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SdkShare_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int shareChannelId = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out MJSDKManager.ShareEnum v);
			string shareTitle = Lua.lua_tostring(L, 3);
			string shareDesc = Lua.lua_tostring(L, 4);
			string resourcePath = Lua.lua_tostring(L, 5);
			MJSDKManager.SdkShare(shareChannelId, v, shareTitle, shareDesc, resourcePath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EMJSDKType v);
			Action<MJSDKData> call = objectTranslator.GetDelegate<Action<MJSDKData>>(L, 2);
			MJSDKManager.AddListener(v, call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EMJSDKType v);
			Action<MJSDKData> call = objectTranslator.GetDelegate<Action<MJSDKData>>(L, 2);
			MJSDKManager.RemoveListener(v, call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSdkVersion_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				string sdkVersion = MJSDKManager.GetSdkVersion();
				Lua.lua_pushstring(L, sdkVersion);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<string>>(L, 1))
				{
					MJSDKManager.GetSdkVersion(objectTranslator.GetDelegate<Action<string>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetSdkVersion!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGameId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				int gameId = MJSDKManager.GetGameId();
				LuaRef.xlua_pushinteger(L, gameId);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<int>>(L, 1))
				{
					MJSDKManager.GetGameId(objectTranslator.GetDelegate<Action<int>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetGameId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAppId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				int appId = MJSDKManager.GetAppId();
				LuaRef.xlua_pushinteger(L, appId);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<int>>(L, 1))
				{
					MJSDKManager.GetAppId(objectTranslator.GetDelegate<Action<int>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetAppId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetChannelCode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				string channelCode = MJSDKManager.GetChannelCode();
				Lua.lua_pushstring(L, channelCode);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<string>>(L, 1))
				{
					MJSDKManager.GetChannelCode(objectTranslator.GetDelegate<Action<string>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetChannelCode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSubChannelCode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				string subChannelCode = MJSDKManager.GetSubChannelCode();
				Lua.lua_pushstring(L, subChannelCode);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<string>>(L, 1))
				{
					MJSDKManager.GetSubChannelCode(objectTranslator.GetDelegate<Action<string>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetSubChannelCode!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetChannelVersion_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				string channelVersion = MJSDKManager.GetChannelVersion();
				Lua.lua_pushstring(L, channelVersion);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<string>>(L, 1))
				{
					MJSDKManager.GetChannelVersion(objectTranslator.GetDelegate<Action<string>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetChannelVersion!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAppVersion_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				string appVersion = MJSDKManager.GetAppVersion();
				Lua.lua_pushstring(L, appVersion);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<string>>(L, 1))
				{
					MJSDKManager.GetAppVersion(objectTranslator.GetDelegate<Action<string>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetAppVersion!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPackageName_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				string packageName = MJSDKManager.GetPackageName();
				Lua.lua_pushstring(L, packageName);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<string>>(L, 1))
				{
					MJSDKManager.GetPackageName(objectTranslator.GetDelegate<Action<string>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetPackageName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSessionId_xlua_st_(IntPtr L)
	{
		try
		{
			string sessionId = MJSDKManager.GetSessionId();
			Lua.lua_pushstring(L, sessionId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUserDetail_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				MJSDKUserDetail userDetail = MJSDKManager.GetUserDetail();
				objectTranslator.Push(L, userDetail);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<MJSDKUserDetail>>(L, 1))
				{
					MJSDKManager.GetUserDetail(objectTranslator.GetDelegate<Action<MJSDKUserDetail>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetUserDetail!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAgreementDic_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				Dictionary<string, MJSDKAgreement> agreementDic = MJSDKManager.GetAgreementDic();
				objectTranslator.Push(L, agreementDic);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<Dictionary<string, MJSDKAgreement>>>(L, 1))
				{
					MJSDKManager.GetAgreementDic(objectTranslator.GetDelegate<Action<Dictionary<string, MJSDKAgreement>>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetAgreementDic!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDeviceInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				MJSDKDeviceInfo deviceInfo = MJSDKManager.GetDeviceInfo();
				objectTranslator.Push(L, deviceInfo);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<MJSDKDeviceInfo>>(L, 1))
				{
					MJSDKManager.GetDeviceInfo(objectTranslator.GetDelegate<Action<MJSDKDeviceInfo>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetDeviceInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAgreement_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				MJSDKAgreement agreement = MJSDKManager.GetAgreement(Lua.lua_tostring(L, 1));
				objectTranslator.Push(L, agreement);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<MJSDKAgreement>>(L, 2))
			{
				string type = Lua.lua_tostring(L, 1);
				Action<MJSDKAgreement> callback = objectTranslator.GetDelegate<Action<MJSDKAgreement>>(L, 2);
				MJSDKManager.GetAgreement(type, callback);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetAgreement!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsAcceptAgreement_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				bool isAcceptAgreement = MJSDKManager.GetIsAcceptAgreement();
				LuaRef.lua_pushboolean(L, isAcceptAgreement);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<Action<string>>(L, 1))
				{
					MJSDKManager.GetIsAcceptAgreement(objectTranslator.GetDelegate<Action<string>>(L, 1));
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetIsAcceptAgreement!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInternalContext_xlua_st_(IntPtr L)
	{
		try
		{
			IntPtr internalContext = MJSDKManager.GetInternalContext();
			LuaRef.lua_pushlightuserdata(L, internalContext);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetShareList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<MJSDKManager.ShareEnum>(L, 1))
			{
				objectTranslator.Get(L, 1, out MJSDKManager.ShareEnum v);
				List<int> shareList = MJSDKManager.GetShareList(v);
				objectTranslator.Push(L, shareList);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<MJSDKManager.ShareEnum>(L, 1) && objectTranslator.Assignable<Action<List<int>>>(L, 2))
			{
				objectTranslator.Get(L, 1, out MJSDKManager.ShareEnum v2);
				Action<List<int>> callback = objectTranslator.GetDelegate<Action<List<int>>>(L, 2);
				MJSDKManager.GetShareList(v2, callback);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.GetShareList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPersonalInfoListEnable_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MJSDKManager.IsPersonalInfoListEnable();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPersonalInfoList_xlua_st_(IntPtr L)
	{
		try
		{
			string personalInfoList = MJSDKManager.GetPersonalInfoList();
			Lua.lua_pushstring(L, personalInfoList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInitParamsReady(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, MJSDKManager.IsInitParamsReady);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_userInfo(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, MJSDKManager.userInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLogin(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, MJSDKManager.isLogin);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnInitParamsReady(IntPtr L)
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
				MJSDKManager.OnInitParamsReady += action;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				MJSDKManager.OnInitParamsReady -= action;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to MJUnionSDK.MJSDKManager.OnInitParamsReady!");
	}
}
