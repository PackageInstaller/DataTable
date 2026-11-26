using System;
using UnityEngine;
using UnityEngine.Rendering.Azur;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class PhotoFilterControllerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(PhotoFilterController);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 20, 20);
		Utils.RegisterFunc(L, -3, "ResetParams", _m_ResetParams);
		Utils.RegisterFunc(L, -3, "ResetFilters", _m_ResetFilters);
		Utils.RegisterFunc(L, -2, "photoFilter", _g_get_photoFilter);
		Utils.RegisterFunc(L, -2, "depthOfField", _g_get_depthOfField);
		Utils.RegisterFunc(L, -2, "filterProfile", _g_get_filterProfile);
		Utils.RegisterFunc(L, -2, "postExposure", _g_get_postExposure);
		Utils.RegisterFunc(L, -2, "brightness", _g_get_brightness);
		Utils.RegisterFunc(L, -2, "hightlights", _g_get_hightlights);
		Utils.RegisterFunc(L, -2, "shadows", _g_get_shadows);
		Utils.RegisterFunc(L, -2, "contrast", _g_get_contrast);
		Utils.RegisterFunc(L, -2, "saturation", _g_get_saturation);
		Utils.RegisterFunc(L, -2, "temperature", _g_get_temperature);
		Utils.RegisterFunc(L, -2, "whitebalancetint", _g_get_whitebalancetint);
		Utils.RegisterFunc(L, -2, "softlightIntensity", _g_get_softlightIntensity);
		Utils.RegisterFunc(L, -2, "vignetteIntensity", _g_get_vignetteIntensity);
		Utils.RegisterFunc(L, -2, "vignetteColor", _g_get_vignetteColor);
		Utils.RegisterFunc(L, -2, "grainIntensity", _g_get_grainIntensity);
		Utils.RegisterFunc(L, -2, "enableDof", _g_get_enableDof);
		Utils.RegisterFunc(L, -2, "dofIntensity", _g_get_dofIntensity);
		Utils.RegisterFunc(L, -2, "enableFilter", _g_get_enableFilter);
		Utils.RegisterFunc(L, -2, "filterId", _g_get_filterId);
		Utils.RegisterFunc(L, -2, "filterIntensity", _g_get_filterIntensity);
		Utils.RegisterFunc(L, -1, "photoFilter", _s_set_photoFilter);
		Utils.RegisterFunc(L, -1, "depthOfField", _s_set_depthOfField);
		Utils.RegisterFunc(L, -1, "filterProfile", _s_set_filterProfile);
		Utils.RegisterFunc(L, -1, "postExposure", _s_set_postExposure);
		Utils.RegisterFunc(L, -1, "brightness", _s_set_brightness);
		Utils.RegisterFunc(L, -1, "hightlights", _s_set_hightlights);
		Utils.RegisterFunc(L, -1, "shadows", _s_set_shadows);
		Utils.RegisterFunc(L, -1, "contrast", _s_set_contrast);
		Utils.RegisterFunc(L, -1, "saturation", _s_set_saturation);
		Utils.RegisterFunc(L, -1, "temperature", _s_set_temperature);
		Utils.RegisterFunc(L, -1, "whitebalancetint", _s_set_whitebalancetint);
		Utils.RegisterFunc(L, -1, "softlightIntensity", _s_set_softlightIntensity);
		Utils.RegisterFunc(L, -1, "vignetteIntensity", _s_set_vignetteIntensity);
		Utils.RegisterFunc(L, -1, "vignetteColor", _s_set_vignetteColor);
		Utils.RegisterFunc(L, -1, "grainIntensity", _s_set_grainIntensity);
		Utils.RegisterFunc(L, -1, "enableDof", _s_set_enableDof);
		Utils.RegisterFunc(L, -1, "dofIntensity", _s_set_dofIntensity);
		Utils.RegisterFunc(L, -1, "enableFilter", _s_set_enableFilter);
		Utils.RegisterFunc(L, -1, "filterId", _s_set_filterId);
		Utils.RegisterFunc(L, -1, "filterIntensity", _s_set_filterIntensity);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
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
				PhotoFilterController o = new PhotoFilterController();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to PhotoFilterController constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetParams(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetParams();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetFilters(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetFilters();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_photoFilter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoFilterController photoFilterController = (PhotoFilterController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoFilterController.photoFilter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_depthOfField(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoFilterController photoFilterController = (PhotoFilterController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoFilterController.depthOfField);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_filterProfile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoFilterController photoFilterController = (PhotoFilterController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, photoFilterController.filterProfile);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_postExposure(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.postExposure);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_brightness(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.brightness);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hightlights(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.hightlights);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shadows(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.shadows);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_contrast(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.contrast);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_saturation(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.saturation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_temperature(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.temperature);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_whitebalancetint(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.whitebalancetint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_softlightIntensity(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.softlightIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_vignetteIntensity(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.vignetteIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_vignetteColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoFilterController photoFilterController = (PhotoFilterController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, photoFilterController.vignetteColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_grainIntensity(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.grainIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableDof(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, photoFilterController.enableDof);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dofIntensity(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.dofIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableFilter(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, photoFilterController.enableFilter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_filterId(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, photoFilterController.filterId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_filterIntensity(IntPtr L)
	{
		try
		{
			PhotoFilterController photoFilterController = (PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, photoFilterController.filterIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_photoFilter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PhotoFilterController)objectTranslator.FastGetCSObj(L, 1)).photoFilter = (PhotoFilter)objectTranslator.GetObject(L, 2, typeof(PhotoFilter));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_depthOfField(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PhotoFilterController)objectTranslator.FastGetCSObj(L, 1)).depthOfField = (DepthOfField)objectTranslator.GetObject(L, 2, typeof(DepthOfField));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_filterProfile(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((PhotoFilterController)objectTranslator.FastGetCSObj(L, 1)).filterProfile = (FilterProfile)objectTranslator.GetObject(L, 2, typeof(FilterProfile));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_postExposure(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).postExposure = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_brightness(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).brightness = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hightlights(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hightlights = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_shadows(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).shadows = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_contrast(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).contrast = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_saturation(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).saturation = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_temperature(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).temperature = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_whitebalancetint(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).whitebalancetint = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_softlightIntensity(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).softlightIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_vignetteIntensity(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).vignetteIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_vignetteColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoFilterController photoFilterController = (PhotoFilterController)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			photoFilterController.vignetteColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_grainIntensity(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).grainIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableDof(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableDof = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dofIntensity(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dofIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableFilter(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableFilter = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_filterId(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).filterId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_filterIntensity(IntPtr L)
	{
		try
		{
			((PhotoFilterController)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).filterIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
