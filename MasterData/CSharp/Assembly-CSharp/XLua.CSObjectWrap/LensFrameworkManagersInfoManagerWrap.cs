using System;
using System.Collections.Generic;
using Azur.VersionCheck;
using Lens;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersInfoManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(InfoManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 54, 54, 0);
		Utils.RegisterFunc(L, -4, "SetCdnUrl", _m_SetCdnUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetStandbyCdnUrl", _m_SetStandbyCdnUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWhiteAccount", _m_SetWhiteAccount_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWhiteUuId", _m_SetWhiteUuId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetIsWhiteUser", _m_SetIsWhiteUser_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetServerList", _m_SetServerList_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSdkVersion", _m_SetSdkVersion_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAppId", _m_SetAppId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUpdateUrl", _m_SetUpdateUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetServerIp", _m_SetServerIp_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetServerPort", _m_SetServerPort_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAccountUrl", _m_SetAccountUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAccountKey", _m_SetAccountKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPayUrl", _m_SetPayUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPayKey", _m_SetPayKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetApiUrl", _m_SetApiUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetApiKey", _m_SetApiKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAppVersion", _m_SetAppVersion_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAssetVersion", _m_SetAssetVersion_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetInGameUpdateType", _m_SetInGameUpdateType_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVersionList", _m_SetVersionList_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetChannel", _m_SetChannel_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetInnerNetwork", _m_SetInnerNetwork_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetRegion", _m_SetRegion_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGameId", _m_SetGameId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSecretId", _m_SetSecretId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetToken", _m_SetToken_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetKeyTimeStamp", _m_SetKeyTimeStamp_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSecretKey", _m_SetSecretKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSystem", _m_SetSystem_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetIsDebug", _m_SetIsDebug_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTAAppId", _m_SetTAAppId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetTAServerUrl", _m_SetTAServerUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLanguage", _m_SetLanguage_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPlatformAppSecret", _m_SetPlatformAppSecret_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLaunchKey", _m_SetLaunchKey_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetEnableSdk", _m_SetEnableSdk_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetEnableTLS", _m_SetEnableTLS_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSdkChannel", _m_SetSdkChannel_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWaterMaskAccessKeyId", _m_SetWaterMaskAccessKeyId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWaterMaskAccessKeySecret", _m_SetWaterMaskAccessKeySecret_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWaterMaskUrl", _m_SetWaterMaskUrl_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetGatewayInDev", _m_SetGatewayInDev_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSelectServer", _m_SetSelectServer_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSelectVersion", _m_SetSelectVersion_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetZoneId", _m_SetZoneId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetJobName", _m_SetJobName_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBuildPipe", _m_SetBuildPipe_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVersionType", _m_SetVersionType_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetIsReturnAllUser", _m_SetIsReturnAllUser_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetApiUrlBack", _m_SetApiUrlBack_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetApiUrlBackList", _m_GetApiUrlBackList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHostServerURL", _m_GetHostServerURL_xlua_st_);
		Utils.RegisterFunc(L, -2, "SdkVersion", _g_get_SdkVersion);
		Utils.RegisterFunc(L, -2, "AppId", _g_get_AppId);
		Utils.RegisterFunc(L, -2, "ServerList", _g_get_ServerList);
		Utils.RegisterFunc(L, -2, "VersionList", _g_get_VersionList);
		Utils.RegisterFunc(L, -2, "defaultTag", _g_get_defaultTag);
		Utils.RegisterFunc(L, -2, "CdnUrl", _g_get_CdnUrl);
		Utils.RegisterFunc(L, -2, "StandbyCdnUrl", _g_get_StandbyCdnUrl);
		Utils.RegisterFunc(L, -2, "LaunchKey", _g_get_LaunchKey);
		Utils.RegisterFunc(L, -2, "EnableSdk", _g_get_EnableSdk);
		Utils.RegisterFunc(L, -2, "EnableTLS", _g_get_EnableTLS);
		Utils.RegisterFunc(L, -2, "SdkChannel", _g_get_SdkChannel);
		Utils.RegisterFunc(L, -2, "WhiteUuId", _g_get_WhiteUuId);
		Utils.RegisterFunc(L, -2, "WhiteAccount", _g_get_WhiteAccount);
		Utils.RegisterFunc(L, -2, "IsWhiteUser", _g_get_IsWhiteUser);
		Utils.RegisterFunc(L, -2, "WaterMaskAccessKeyId", _g_get_WaterMaskAccessKeyId);
		Utils.RegisterFunc(L, -2, "WaterMaskAccessKeySecret", _g_get_WaterMaskAccessKeySecret);
		Utils.RegisterFunc(L, -2, "WaterMaskUrl", _g_get_WaterMaskUrl);
		Utils.RegisterFunc(L, -2, "SelectServer", _g_get_SelectServer);
		Utils.RegisterFunc(L, -2, "SelectVersion", _g_get_SelectVersion);
		Utils.RegisterFunc(L, -2, "GatewayInDev", _g_get_GatewayInDev);
		Utils.RegisterFunc(L, -2, "UpdateUrl", _g_get_UpdateUrl);
		Utils.RegisterFunc(L, -2, "ServerIp", _g_get_ServerIp);
		Utils.RegisterFunc(L, -2, "ServerPort", _g_get_ServerPort);
		Utils.RegisterFunc(L, -2, "AccountUrl", _g_get_AccountUrl);
		Utils.RegisterFunc(L, -2, "AccountKey", _g_get_AccountKey);
		Utils.RegisterFunc(L, -2, "PayUrl", _g_get_PayUrl);
		Utils.RegisterFunc(L, -2, "PayKey", _g_get_PayKey);
		Utils.RegisterFunc(L, -2, "ApiUrl", _g_get_ApiUrl);
		Utils.RegisterFunc(L, -2, "ApiKey", _g_get_ApiKey);
		Utils.RegisterFunc(L, -2, "AssetVersion", _g_get_AssetVersion);
		Utils.RegisterFunc(L, -2, "AppVersion", _g_get_AppVersion);
		Utils.RegisterFunc(L, -2, "Channel", _g_get_Channel);
		Utils.RegisterFunc(L, -2, "GameId", _g_get_GameId);
		Utils.RegisterFunc(L, -2, "InnerNetwork", _g_get_InnerNetwork);
		Utils.RegisterFunc(L, -2, "Region", _g_get_Region);
		Utils.RegisterFunc(L, -2, "SecretId", _g_get_SecretId);
		Utils.RegisterFunc(L, -2, "SecretKey", _g_get_SecretKey);
		Utils.RegisterFunc(L, -2, "Token", _g_get_Token);
		Utils.RegisterFunc(L, -2, "KeyTimeStamp", _g_get_KeyTimeStamp);
		Utils.RegisterFunc(L, -2, "System", _g_get_System);
		Utils.RegisterFunc(L, -2, "IsDebug", _g_get_IsDebug);
		Utils.RegisterFunc(L, -2, "TAAppId", _g_get_TAAppId);
		Utils.RegisterFunc(L, -2, "TAServerUrl", _g_get_TAServerUrl);
		Utils.RegisterFunc(L, -2, "Language", _g_get_Language);
		Utils.RegisterFunc(L, -2, "PlatformAppSecret", _g_get_PlatformAppSecret);
		Utils.RegisterFunc(L, -2, "NotRelease", _g_get_NotRelease);
		Utils.RegisterFunc(L, -2, "DownloadType", _g_get_DownloadType);
		Utils.RegisterFunc(L, -2, "ZoneId", _g_get_ZoneId);
		Utils.RegisterFunc(L, -2, "JobName", _g_get_JobName);
		Utils.RegisterFunc(L, -2, "BuildPipe", _g_get_BuildPipe);
		Utils.RegisterFunc(L, -2, "versionType", _g_get_versionType);
		Utils.RegisterFunc(L, -2, "VersionState", _g_get_VersionState);
		Utils.RegisterFunc(L, -2, "IsReturnAllUser", _g_get_IsReturnAllUser);
		Utils.RegisterFunc(L, -2, "ApiUrlBackList", _g_get_ApiUrlBackList);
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
				InfoManager o = new InfoManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.InfoManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCdnUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetCdnUrl(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStandbyCdnUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetStandbyCdnUrl((List<string>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<string>)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWhiteAccount_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetWhiteAccount(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWhiteUuId_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetWhiteUuId(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsWhiteUser_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetIsWhiteUser(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetServerList_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetServerList((List<GameLaunchResponseServer>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<GameLaunchResponseServer>)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSdkVersion_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetSdkVersion(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAppId_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetAppId(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUpdateUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetUpdateUrl(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetServerIp_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetServerIp(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetServerPort_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetServerPort(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAccountUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetAccountUrl(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAccountKey_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetAccountKey(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPayUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetPayUrl(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPayKey_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetPayKey(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetApiUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetApiUrl(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetApiKey_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetApiKey(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAppVersion_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetAppVersion(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAssetVersion_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetAssetVersion(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInGameUpdateType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EInGameUpdateType v);
			InfoManager.SetInGameUpdateType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVersionList_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetVersionList((List<GameLaunchVersion>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<GameLaunchVersion>)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetChannel_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetChannel(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInnerNetwork_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetInnerNetwork(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRegion_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetRegion(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGameId_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetGameId(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSecretId_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetSecretId(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetToken_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetToken(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetKeyTimeStamp_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetKeyTimeStamp(LuaRef.lua_toint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSecretKey_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetSecretKey(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSystem_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetSystem(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsDebug_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetIsDebug(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTAAppId_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetTAAppId(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTAServerUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetTAServerUrl(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLanguage_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetLanguage(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlatformAppSecret_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetPlatformAppSecret(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLaunchKey_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetLaunchKey(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnableSdk_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetEnableSdk(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnableTLS_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetEnableTLS(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSdkChannel_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetSdkChannel(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWaterMaskAccessKeyId_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetWaterMaskAccessKeyId(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWaterMaskAccessKeySecret_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetWaterMaskAccessKeySecret(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWaterMaskUrl_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetWaterMaskUrl(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGatewayInDev_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetGatewayInDev(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSelectServer_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetSelectServer((GameLaunchResponseServer)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameLaunchResponseServer)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSelectVersion_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetSelectVersion((GameLaunchVersion)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameLaunchVersion)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetZoneId_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetZoneId(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetJobName_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetJobName(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBuildPipe_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetBuildPipe(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVersionType_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetVersionType(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsReturnAllUser_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetIsReturnAllUser(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetApiUrlBack_xlua_st_(IntPtr L)
	{
		try
		{
			InfoManager.SetApiUrlBack(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetApiUrlBackList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> apiUrlBackList = InfoManager.GetApiUrlBackList();
			objectTranslator.Push(L, apiUrlBackList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHostServerURL_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string[] hostServerURL = InfoManager.GetHostServerURL();
			objectTranslator.Push(L, hostServerURL);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SdkVersion(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.SdkVersion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AppId(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, InfoManager.AppId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ServerList(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.ServerList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_VersionList(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.VersionList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_defaultTag(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.defaultTag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CdnUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.CdnUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StandbyCdnUrl(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.StandbyCdnUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LaunchKey(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.LaunchKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnableSdk(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InfoManager.EnableSdk);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnableTLS(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InfoManager.EnableTLS);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SdkChannel(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.SdkChannel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WhiteUuId(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.WhiteUuId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WhiteAccount(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.WhiteAccount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsWhiteUser(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InfoManager.IsWhiteUser);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WaterMaskAccessKeyId(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.WaterMaskAccessKeyId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WaterMaskAccessKeySecret(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.WaterMaskAccessKeySecret);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WaterMaskUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.WaterMaskUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SelectServer(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.SelectServer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SelectVersion(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.SelectVersion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GatewayInDev(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InfoManager.GatewayInDev);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UpdateUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.UpdateUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ServerIp(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.ServerIp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ServerPort(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.ServerPort);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AccountUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.AccountUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AccountKey(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.AccountKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PayUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.PayUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PayKey(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.PayKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ApiUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.ApiUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ApiKey(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.ApiKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AssetVersion(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.AssetVersion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AppVersion(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.AppVersion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Channel(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.Channel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GameId(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, InfoManager.GameId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InnerNetwork(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InfoManager.InnerNetwork);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Region(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.Region);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SecretId(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.SecretId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SecretKey(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.SecretKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Token(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.Token);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KeyTimeStamp(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushint64(L, InfoManager.KeyTimeStamp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_System(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.System);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsDebug(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, InfoManager.IsDebug);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TAAppId(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.TAAppId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_TAServerUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.TAServerUrl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Language(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.Language);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PlatformAppSecret(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.PlatformAppSecret);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NotRelease(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InfoManager.NotRelease);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DownloadType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.DownloadType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ZoneId(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, InfoManager.ZoneId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_JobName(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, InfoManager.JobName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BuildPipe(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, InfoManager.BuildPipe);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_versionType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.versionType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_VersionState(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, InfoManager.VersionState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsReturnAllUser(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, InfoManager.IsReturnAllUser);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ApiUrlBackList(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, InfoManager.ApiUrlBackList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
