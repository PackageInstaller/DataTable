using System;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersAppConfigManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AppConfigManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 12, 40, 0);
		Utils.RegisterFunc(L, -4, "ParsePlatform", _m_ParsePlatform_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetInputPlatformOverride", _m_SetInputPlatformOverride_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPlatformByStr", _m_SetPlatformByStr_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUIPlatformOverrideByStr", _m_SetUIPlatformOverrideByStr_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetPlatform", _m_SetPlatform_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUIPlatformOverride", _m_SetUIPlatformOverride_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearUIPlatformOverride", _m_ClearUIPlatformOverride_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCloudBuildPipe", _m_IsCloudBuildPipe_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReimportBranchConfig", _m_ReimportBranchConfig_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnPlatformValueChanged", _e_OnPlatformValueChanged);
		Utils.RegisterObject(L, translator, -4, "CloudBuildPipe", 5);
		Utils.RegisterFunc(L, -2, "GameID", _g_get_GameID);
		Utils.RegisterFunc(L, -2, "AppVersion", _g_get_AppVersion);
		Utils.RegisterFunc(L, -2, "AppVersionWithoutJenkinsNum", _g_get_AppVersionWithoutJenkinsNum);
		Utils.RegisterFunc(L, -2, "AssetVersion", _g_get_AssetVersion);
		Utils.RegisterFunc(L, -2, "Channel", _g_get_Channel);
		Utils.RegisterFunc(L, -2, "ChangeList", _g_get_ChangeList);
		Utils.RegisterFunc(L, -2, "VersionCode", _g_get_VersionCode);
		Utils.RegisterFunc(L, -2, "Region", _g_get_Region);
		Utils.RegisterFunc(L, -2, "Language", _g_get_Language);
		Utils.RegisterFunc(L, -2, "SupportedLanguage", _g_get_SupportedLanguage);
		Utils.RegisterFunc(L, -2, "SecretId", _g_get_SecretId);
		Utils.RegisterFunc(L, -2, "SecretKey", _g_get_SecretKey);
		Utils.RegisterFunc(L, -2, "LogUrl", _g_get_LogUrl);
		Utils.RegisterFunc(L, -2, "JobName", _g_get_JobName);
		Utils.RegisterFunc(L, -2, "EnablePay", _g_get_EnablePay);
		Utils.RegisterFunc(L, -2, "IsEditor", _g_get_IsEditor);
		Utils.RegisterFunc(L, -2, "IsMobilePlatform", _g_get_IsMobilePlatform);
		Utils.RegisterFunc(L, -2, "IsMobilePlatformForUI", _g_get_IsMobilePlatformForUI);
		Utils.RegisterFunc(L, -2, "IsMobilePlatformForInput", _g_get_IsMobilePlatformForInput);
		Utils.RegisterFunc(L, -2, "IsPcPlatform", _g_get_IsPcPlatform);
		Utils.RegisterFunc(L, -2, "IsPcPlatformForUI", _g_get_IsPcPlatformForUI);
		Utils.RegisterFunc(L, -2, "IsPcPlatformForInput", _g_get_IsPcPlatformForInput);
		Utils.RegisterFunc(L, -2, "IsConsolePlatform", _g_get_IsConsolePlatform);
		Utils.RegisterFunc(L, -2, "IsConsolePlatformForUI", _g_get_IsConsolePlatformForUI);
		Utils.RegisterFunc(L, -2, "IsConsolePlatformForInput", _g_get_IsConsolePlatformForInput);
		Utils.RegisterFunc(L, -2, "Platform", _g_get_Platform);
		Utils.RegisterFunc(L, -2, "UIPlatform", _g_get_UIPlatform);
		Utils.RegisterFunc(L, -2, "InputPlatform", _g_get_InputPlatform);
		Utils.RegisterFunc(L, -2, "System", _g_get_System);
		Utils.RegisterFunc(L, -2, "SdkChannel", _g_get_SdkChannel);
		Utils.RegisterFunc(L, -2, "SdkConfig", _g_get_SdkConfig);
		Utils.RegisterFunc(L, -2, "PlatformAppSecret", _g_get_PlatformAppSecret);
		Utils.RegisterFunc(L, -2, "IsEnableSDK", _g_get_IsEnableSDK);
		Utils.RegisterFunc(L, -2, "IsCloudGame", _g_get_IsCloudGame);
		Utils.RegisterFunc(L, -2, "RuntimeSettingPolicy", _g_get_RuntimeSettingPolicy);
		Utils.RegisterFunc(L, -2, "LaunchSecret", _g_get_LaunchSecret);
		Utils.RegisterFunc(L, -2, "InnerRegionConfig", _g_get_InnerRegionConfig);
		Utils.RegisterFunc(L, -2, "OuterRegionConfig", _g_get_OuterRegionConfig);
		Utils.RegisterFunc(L, -2, "IsInner", _g_get_IsInner);
		Utils.RegisterFunc(L, -2, "WaterMaskTag", _g_get_WaterMaskTag);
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
				AppConfigManager o = new AppConfigManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.AppConfigManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AppConfigManager appConfigManager = (AppConfigManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<AppConfigManager>.Options>(L, 2))
			{
				Singleton<AppConfigManager>.Options options = (Singleton<AppConfigManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<AppConfigManager>.Options));
				appConfigManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				appConfigManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.AppConfigManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ParsePlatform_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EAppPlatform eAppPlatform = AppConfigManager.ParsePlatform(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, eAppPlatform);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInputPlatformOverride_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EAppPlatform v);
			AppConfigManager.SetInputPlatformOverride(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlatformByStr_xlua_st_(IntPtr L)
	{
		try
		{
			AppConfigManager.SetPlatformByStr(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUIPlatformOverrideByStr_xlua_st_(IntPtr L)
	{
		try
		{
			AppConfigManager.SetUIPlatformOverrideByStr(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlatform_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EAppPlatform v);
			AppConfigManager.SetPlatform(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUIPlatformOverride_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EAppPlatform v);
			AppConfigManager.SetUIPlatformOverride(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearUIPlatformOverride_xlua_st_(IntPtr L)
	{
		try
		{
			AppConfigManager.ClearUIPlatformOverride();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCloudBuildPipe_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = AppConfigManager.IsCloudBuildPipe(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReimportBranchConfig_xlua_st_(IntPtr L)
	{
		try
		{
			AppConfigManager.ReimportBranchConfig(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GameID(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, AppConfigManager.GameID);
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
			Lua.lua_pushstring(L, AppConfigManager.AppVersion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AppVersionWithoutJenkinsNum(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, AppConfigManager.AppVersionWithoutJenkinsNum);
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
			Lua.lua_pushstring(L, AppConfigManager.AssetVersion);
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
			Lua.lua_pushstring(L, AppConfigManager.Channel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ChangeList(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, AppConfigManager.ChangeList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_VersionCode(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, AppConfigManager.VersionCode);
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
			Lua.lua_pushstring(L, AppConfigManager.Region);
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
			Lua.lua_pushstring(L, AppConfigManager.Language);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SupportedLanguage(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.SupportedLanguage);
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
			Lua.lua_pushstring(L, AppConfigManager.SecretId);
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
			Lua.lua_pushstring(L, AppConfigManager.SecretKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LogUrl(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, AppConfigManager.LogUrl);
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
			Lua.lua_pushstring(L, AppConfigManager.JobName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EnablePay(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.EnablePay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEditor(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsEditor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsMobilePlatform(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsMobilePlatform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsMobilePlatformForUI(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsMobilePlatformForUI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsMobilePlatformForInput(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsMobilePlatformForInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPcPlatform(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsPcPlatform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPcPlatformForUI(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsPcPlatformForUI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPcPlatformForInput(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsPcPlatformForInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsConsolePlatform(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsConsolePlatform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsConsolePlatformForUI(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsConsolePlatformForUI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsConsolePlatformForInput(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsConsolePlatformForInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Platform(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.Platform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_UIPlatform(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.UIPlatform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InputPlatform(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.InputPlatform);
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
			Lua.lua_pushstring(L, AppConfigManager.System);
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
			Lua.lua_pushstring(L, AppConfigManager.SdkChannel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SdkConfig(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.SdkConfig);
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
			Lua.lua_pushstring(L, AppConfigManager.PlatformAppSecret);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEnableSDK(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsEnableSDK);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsCloudGame(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsCloudGame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RuntimeSettingPolicy(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.RuntimeSettingPolicy);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LaunchSecret(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, AppConfigManager.LaunchSecret);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InnerRegionConfig(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.InnerRegionConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OuterRegionConfig(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, AppConfigManager.OuterRegionConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInner(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, AppConfigManager.IsInner);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WaterMaskTag(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, AppConfigManager.WaterMaskTag);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnPlatformValueChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			Action<EAppPlatform, EAppPlatform> action = objectTranslator.GetDelegate<Action<EAppPlatform, EAppPlatform>>(L, 2);
			if (action == null)
			{
				return Lua.luaL_error(L, "#2 need System.Action<Lens.Framework.Managers.EAppPlatform, Lens.Framework.Managers.EAppPlatform>!");
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "+"))
			{
				AppConfigManager.OnPlatformValueChanged += action;
				return 0;
			}
			if (num == 2 && Lua.xlua_is_eq_str(L, 1, "-"))
			{
				AppConfigManager.OnPlatformValueChanged -= action;
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.AppConfigManager.OnPlatformValueChanged!");
	}
}
