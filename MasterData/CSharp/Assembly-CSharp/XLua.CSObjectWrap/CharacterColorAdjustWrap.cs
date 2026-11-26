using System;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class CharacterColorAdjustWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CharacterColorAdjust);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 17, 16);
		Utils.RegisterFunc(L, -3, "ReTarget", _m_ReTarget);
		Utils.RegisterFunc(L, -3, "GetCharacterRoot", _m_GetCharacterRoot);
		Utils.RegisterFunc(L, -3, "SetValue", _m_SetValue);
		Utils.RegisterFunc(L, -3, "Disable", _m_Disable);
		Utils.RegisterFunc(L, -3, "GetRenderers", _m_GetRenderers);
		Utils.RegisterFunc(L, -2, "IsTimelineMainCharacter", _g_get_IsTimelineMainCharacter);
		Utils.RegisterFunc(L, -2, "target", _g_get_target);
		Utils.RegisterFunc(L, -2, "targetRenderers", _g_get_targetRenderers);
		Utils.RegisterFunc(L, -2, "colorTint", _g_get_colorTint);
		Utils.RegisterFunc(L, -2, "saturation", _g_get_saturation);
		Utils.RegisterFunc(L, -2, "contrast", _g_get_contrast);
		Utils.RegisterFunc(L, -2, "brightness", _g_get_brightness);
		Utils.RegisterFunc(L, -2, "backRimIntensity", _g_get_backRimIntensity);
		Utils.RegisterFunc(L, -2, "backFresnelMin", _g_get_backFresnelMin);
		Utils.RegisterFunc(L, -2, "backFresnelMax", _g_get_backFresnelMax);
		Utils.RegisterFunc(L, -2, "darkFaceThreshold", _g_get_darkFaceThreshold);
		Utils.RegisterFunc(L, -2, "darkFaceSmoothness", _g_get_darkFaceSmoothness);
		Utils.RegisterFunc(L, -2, "brightFaceColor", _g_get_brightFaceColor);
		Utils.RegisterFunc(L, -2, "darkFaceColor", _g_get_darkFaceColor);
		Utils.RegisterFunc(L, -2, "darkFaceIntensity", _g_get_darkFaceIntensity);
		Utils.RegisterFunc(L, -2, "outlineColor", _g_get_outlineColor);
		Utils.RegisterFunc(L, -2, "outlineWidth", _g_get_outlineWidth);
		Utils.RegisterFunc(L, -1, "target", _s_set_target);
		Utils.RegisterFunc(L, -1, "targetRenderers", _s_set_targetRenderers);
		Utils.RegisterFunc(L, -1, "colorTint", _s_set_colorTint);
		Utils.RegisterFunc(L, -1, "saturation", _s_set_saturation);
		Utils.RegisterFunc(L, -1, "contrast", _s_set_contrast);
		Utils.RegisterFunc(L, -1, "brightness", _s_set_brightness);
		Utils.RegisterFunc(L, -1, "backRimIntensity", _s_set_backRimIntensity);
		Utils.RegisterFunc(L, -1, "backFresnelMin", _s_set_backFresnelMin);
		Utils.RegisterFunc(L, -1, "backFresnelMax", _s_set_backFresnelMax);
		Utils.RegisterFunc(L, -1, "darkFaceThreshold", _s_set_darkFaceThreshold);
		Utils.RegisterFunc(L, -1, "darkFaceSmoothness", _s_set_darkFaceSmoothness);
		Utils.RegisterFunc(L, -1, "brightFaceColor", _s_set_brightFaceColor);
		Utils.RegisterFunc(L, -1, "darkFaceColor", _s_set_darkFaceColor);
		Utils.RegisterFunc(L, -1, "darkFaceIntensity", _s_set_darkFaceIntensity);
		Utils.RegisterFunc(L, -1, "outlineColor", _s_set_outlineColor);
		Utils.RegisterFunc(L, -1, "outlineWidth", _s_set_outlineWidth);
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
				CharacterColorAdjust o = new CharacterColorAdjust();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to CharacterColorAdjust constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			GameObject newTarget = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			characterColorAdjust.ReTarget(newTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject characterRoot = ((CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1)).GetCharacterRoot();
			objectTranslator.Push(L, characterRoot);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetValue(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetValue();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Disable(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Disable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRenderers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Transform>(L, 2))
			{
				Transform trs = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
				characterColorAdjust.GetRenderers(trs);
				return 0;
			}
			if (num == 1)
			{
				characterColorAdjust.GetRenderers();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to CharacterColorAdjust.GetRenderers!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsTimelineMainCharacter(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterColorAdjust.IsTimelineMainCharacter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterColorAdjust.target);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_targetRenderers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterColorAdjust.targetRenderers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colorTint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, characterColorAdjust.colorTint);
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
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.saturation);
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
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.contrast);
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
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.brightness);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_backRimIntensity(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.backRimIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_backFresnelMin(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.backFresnelMin);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_backFresnelMax(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.backFresnelMax);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_darkFaceThreshold(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.darkFaceThreshold);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_darkFaceSmoothness(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.darkFaceSmoothness);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_brightFaceColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, characterColorAdjust.brightFaceColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_darkFaceColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, characterColorAdjust.darkFaceColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_darkFaceIntensity(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.darkFaceIntensity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_outlineColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, characterColorAdjust.outlineColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_outlineWidth(IntPtr L)
	{
		try
		{
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterColorAdjust.outlineWidth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_target(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1)).target = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_targetRenderers(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1)).targetRenderers = (Renderer[])objectTranslator.GetObject(L, 2, typeof(Renderer[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_colorTint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			characterColorAdjust.colorTint = val;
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
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).saturation = (float)LuaRef.lua_tonumber(L, 2);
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
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).contrast = (float)LuaRef.lua_tonumber(L, 2);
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
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).brightness = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_backRimIntensity(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).backRimIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_backFresnelMin(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).backFresnelMin = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_backFresnelMax(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).backFresnelMax = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_darkFaceThreshold(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).darkFaceThreshold = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_darkFaceSmoothness(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).darkFaceSmoothness = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_brightFaceColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			characterColorAdjust.brightFaceColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_darkFaceColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			characterColorAdjust.darkFaceColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_darkFaceIntensity(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).darkFaceIntensity = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_outlineColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterColorAdjust characterColorAdjust = (CharacterColorAdjust)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			characterColorAdjust.outlineColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_outlineWidth(IntPtr L)
	{
		try
		{
			((CharacterColorAdjust)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).outlineWidth = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
