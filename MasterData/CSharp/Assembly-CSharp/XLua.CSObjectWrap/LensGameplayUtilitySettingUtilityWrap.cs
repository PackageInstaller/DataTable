using System;
using Lens.Gameplay.Utility;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUtilitySettingUtilityWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SettingUtility);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 15, 0, 0);
		Utils.RegisterFunc(L, -4, "GetSettingData", _m_GetSettingData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetResolutionData", _m_GetResolutionData_xlua_st_);
		Utils.RegisterFunc(L, -4, "SaveSettingData", _m_SaveSettingData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlatform", _m_GetPlatform_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSupportXeSS", _m_IsSupportXeSS_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSupportDLSS", _m_IsSupportDLSS_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSupportDLSSFg", _m_IsSupportDLSSFg_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSavingBgmVolume", _m_GetSavingBgmVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSavingSeVolume", _m_GetSavingSeVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSavingCvVolume", _m_GetSavingCvVolume_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSavingMute", _m_GetSavingMute_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLastUid", _m_GetLastUid_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGPUMainfacter", _m_GetGPUMainfacter_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsIntegratedGPU", _m_IsIntegratedGPU_xlua_st_);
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
				SettingUtility o = new SettingUtility();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Utility.SettingUtility constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSettingData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GeneralSettingData settingData = SettingUtility.GetSettingData();
			objectTranslator.Push(L, settingData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetResolutionData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ResolutionData resolutionData = SettingUtility.GetResolutionData();
			objectTranslator.Push(L, resolutionData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveSettingData_xlua_st_(IntPtr L)
	{
		try
		{
			SettingUtility.SaveSettingData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlatform_xlua_st_(IntPtr L)
	{
		try
		{
			int platform = SettingUtility.GetPlatform();
			LuaRef.xlua_pushinteger(L, platform);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSupportXeSS_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = SettingUtility.IsSupportXeSS();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSupportDLSS_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = SettingUtility.IsSupportDLSS();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSupportDLSSFg_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = SettingUtility.IsSupportDLSSFg();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSavingBgmVolume_xlua_st_(IntPtr L)
	{
		try
		{
			bool savingBgmVolume = SettingUtility.GetSavingBgmVolume(out var value);
			LuaRef.lua_pushboolean(L, savingBgmVolume);
			LuaRef.xlua_pushinteger(L, value);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSavingSeVolume_xlua_st_(IntPtr L)
	{
		try
		{
			bool savingSeVolume = SettingUtility.GetSavingSeVolume(out var value);
			LuaRef.lua_pushboolean(L, savingSeVolume);
			LuaRef.xlua_pushinteger(L, value);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSavingCvVolume_xlua_st_(IntPtr L)
	{
		try
		{
			bool savingCvVolume = SettingUtility.GetSavingCvVolume(out var value);
			LuaRef.lua_pushboolean(L, savingCvVolume);
			LuaRef.xlua_pushinteger(L, value);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSavingMute_xlua_st_(IntPtr L)
	{
		try
		{
			bool savingMute = SettingUtility.GetSavingMute(out var value);
			LuaRef.lua_pushboolean(L, savingMute);
			LuaRef.lua_pushboolean(L, value);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastUid_xlua_st_(IntPtr L)
	{
		try
		{
			bool lastUid = SettingUtility.GetLastUid(out var uid);
			LuaRef.lua_pushboolean(L, lastUid);
			Lua.lua_pushstring(L, uid);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGPUMainfacter_xlua_st_(IntPtr L)
	{
		try
		{
			string gPUMainfacter = SettingUtility.GetGPUMainfacter();
			Lua.lua_pushstring(L, gPUMainfacter);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsIntegratedGPU_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = SettingUtility.IsIntegratedGPU();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
