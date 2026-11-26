using System;
using Framework.UI.LGui.Runtime;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class FrameworkUILGuiRuntimeLBlurSettingWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LBlurSetting);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 3, 3);
		Utils.RegisterFunc(L, -2, "settings", _g_get_settings);
		Utils.RegisterFunc(L, -2, "blurSetting", _g_get_blurSetting);
		Utils.RegisterFunc(L, -2, "radius", _g_get_radius);
		Utils.RegisterFunc(L, -1, "settings", _s_set_settings);
		Utils.RegisterFunc(L, -1, "blurSetting", _s_set_blurSetting);
		Utils.RegisterFunc(L, -1, "radius", _s_set_radius);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 8, 0, 0);
		Utils.RegisterFunc(L, -4, "GetBlurSetting", _m_GetBlurSetting_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFeatureSetting", _m_GetFeatureSetting_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshBlurSource", _m_RefreshBlurSource_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveBlur", _m_RemoveBlur_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBlurSource", _m_GetBlurSource_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBlurRadius", _m_GetBlurRadius_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBlurRadius", _m_SetBlurRadius_xlua_st_);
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
				LBlurSetting o = new LBlurSetting();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Framework.UI.LGui.Runtime.LBlurSetting constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBlurSetting_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BlurBackgroundFeatureSetting blurSetting = LBlurSetting.GetBlurSetting();
			objectTranslator.Push(L, blurSetting);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFeatureSetting_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FeatureSettings featureSetting = LBlurSetting.GetFeatureSetting();
			objectTranslator.Push(L, featureSetting);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshBlurSource_xlua_st_(IntPtr L)
	{
		try
		{
			LBlurSetting.RefreshBlurSource((RenderTexture)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RenderTexture)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBlur_xlua_st_(IntPtr L)
	{
		try
		{
			LBlurSetting.RemoveBlur();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBlurSource_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RenderTexture blurSource = LBlurSetting.GetBlurSource();
			objectTranslator.Push(L, blurSource);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBlurRadius_xlua_st_(IntPtr L)
	{
		try
		{
			float blurRadius = LBlurSetting.GetBlurRadius();
			LuaRef.lua_pushnumber(L, blurRadius);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBlurRadius_xlua_st_(IntPtr L)
	{
		try
		{
			LBlurSetting.SetBlurRadius((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_settings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlurSetting lBlurSetting = (LBlurSetting)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlurSetting.settings);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blurSetting(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LBlurSetting lBlurSetting = (LBlurSetting)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lBlurSetting.blurSetting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_radius(IntPtr L)
	{
		try
		{
			LBlurSetting lBlurSetting = (LBlurSetting)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lBlurSetting.radius);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_settings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlurSetting)objectTranslator.FastGetCSObj(L, 1)).settings = (FeatureSettings)objectTranslator.GetObject(L, 2, typeof(FeatureSettings));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_blurSetting(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LBlurSetting)objectTranslator.FastGetCSObj(L, 1)).blurSetting = (BlurBackgroundFeatureSetting)objectTranslator.GetObject(L, 2, typeof(BlurBackgroundFeatureSetting));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_radius(IntPtr L)
	{
		try
		{
			((LBlurSetting)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).radius = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
