using System;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILTextWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LText);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 11, 20, 20);
		Utils.RegisterFunc(L, -3, "ClearBindings", _m_ClearBindings);
		Utils.RegisterFunc(L, -3, "LoadColorStyle", _m_LoadColorStyle);
		Utils.RegisterFunc(L, -3, "GetTextStyle", _m_GetTextStyle);
		Utils.RegisterFunc(L, -3, "CreateOutlineMaterial", _m_CreateOutlineMaterial);
		Utils.RegisterFunc(L, -3, "SetLangString", _m_SetLangString);
		Utils.RegisterFunc(L, -3, "FreeFormatLangString", _m_FreeFormatLangString);
		Utils.RegisterFunc(L, -3, "GetLanguageResource", _m_GetLanguageResource);
		Utils.RegisterFunc(L, -3, "GetResourcePath", _m_GetResourcePath);
		Utils.RegisterFunc(L, -3, "SetResourcePath", _m_SetResourcePath);
		Utils.RegisterFunc(L, -3, "ShouldCheckRegion", _m_ShouldCheckRegion);
		Utils.RegisterFunc(L, -3, "OnLanguageChange", _m_OnLanguageChange);
		Utils.RegisterFunc(L, -2, "staticTextKey", _g_get_staticTextKey);
		Utils.RegisterFunc(L, -2, "autoGenerateKey", _g_get_autoGenerateKey);
		Utils.RegisterFunc(L, -2, "isNoShareTransKey", _g_get_isNoShareTransKey);
		Utils.RegisterFunc(L, -2, "text", _g_get_text);
		Utils.RegisterFunc(L, -2, "preferredWidth", _g_get_preferredWidth);
		Utils.RegisterFunc(L, -2, "letterSpacing", _g_get_letterSpacing);
		Utils.RegisterFunc(L, -2, "numberMode", _g_get_numberMode);
		Utils.RegisterFunc(L, -2, "format", _g_get_format);
		Utils.RegisterFunc(L, -2, "duration", _g_get_duration);
		Utils.RegisterFunc(L, -2, "onTweenComplete", _g_get_onTweenComplete);
		Utils.RegisterFunc(L, -2, "number", _g_get_number);
		Utils.RegisterFunc(L, -2, "style", _g_get_style);
		Utils.RegisterFunc(L, -2, "fontOutline", _g_get_fontOutline);
		Utils.RegisterFunc(L, -2, "fontOutlineColor", _g_get_fontOutlineColor);
		Utils.RegisterFunc(L, -2, "fontOutlineWidth", _g_get_fontOutlineWidth);
		Utils.RegisterFunc(L, -2, "enable3DUI", _g_get_enable3DUI);
		Utils.RegisterFunc(L, -2, "m_StaticTextKey", _g_get_m_StaticTextKey);
		Utils.RegisterFunc(L, -2, "m_LetterSpacing", _g_get_m_LetterSpacing);
		Utils.RegisterFunc(L, -2, "m_StyleName", _g_get_m_StyleName);
		Utils.RegisterFunc(L, -2, "m_Style", _g_get_m_Style);
		Utils.RegisterFunc(L, -1, "staticTextKey", _s_set_staticTextKey);
		Utils.RegisterFunc(L, -1, "autoGenerateKey", _s_set_autoGenerateKey);
		Utils.RegisterFunc(L, -1, "isNoShareTransKey", _s_set_isNoShareTransKey);
		Utils.RegisterFunc(L, -1, "text", _s_set_text);
		Utils.RegisterFunc(L, -1, "staticText", _s_set_staticText);
		Utils.RegisterFunc(L, -1, "letterSpacing", _s_set_letterSpacing);
		Utils.RegisterFunc(L, -1, "numberMode", _s_set_numberMode);
		Utils.RegisterFunc(L, -1, "format", _s_set_format);
		Utils.RegisterFunc(L, -1, "duration", _s_set_duration);
		Utils.RegisterFunc(L, -1, "onTweenComplete", _s_set_onTweenComplete);
		Utils.RegisterFunc(L, -1, "number", _s_set_number);
		Utils.RegisterFunc(L, -1, "style", _s_set_style);
		Utils.RegisterFunc(L, -1, "fontOutline", _s_set_fontOutline);
		Utils.RegisterFunc(L, -1, "fontOutlineColor", _s_set_fontOutlineColor);
		Utils.RegisterFunc(L, -1, "fontOutlineWidth", _s_set_fontOutlineWidth);
		Utils.RegisterFunc(L, -1, "enable3DUI", _s_set_enable3DUI);
		Utils.RegisterFunc(L, -1, "m_StaticTextKey", _s_set_m_StaticTextKey);
		Utils.RegisterFunc(L, -1, "m_LetterSpacing", _s_set_m_LetterSpacing);
		Utils.RegisterFunc(L, -1, "m_StyleName", _s_set_m_StyleName);
		Utils.RegisterFunc(L, -1, "m_Style", _s_set_m_Style);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.UI.LText does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBindings(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBindings();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LoadColorStyle(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			lText.LoadColorStyle(name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTextStyle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LTextStyle textStyle = ((LText)objectTranslator.FastGetCSObj(L, 1)).GetTextStyle();
			objectTranslator.Push(L, textStyle);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateOutlineMaterial(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Material o = ((LText)objectTranslator.FastGetCSObj(L, 1)).CreateOutlineMaterial();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLangString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LText lText = (LText)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<FormatLangString>(L, 2))
			{
				FormatLangString langString = (FormatLangString)objectTranslator.GetObject(L, 2, typeof(FormatLangString));
				lText.SetLangString(langString);
				return 0;
			}
			if (num >= 2 && objectTranslator.Assignable<LangString>(L, 2) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 3) || objectTranslator.Assignable<object>(L, 3)))
			{
				LangString ls = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object[] param = objectTranslator.GetParams<object>(L, 3);
				lText.SetLangString(ls, param);
				return 0;
			}
			if (num >= 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 4) || objectTranslator.Assignable<object>(L, 4)))
			{
				string text = Lua.lua_tostring(L, 2);
				long langKey = LuaRef.lua_toint64(L, 3);
				object[] param2 = objectTranslator.GetParams<object>(L, 4);
				lText.SetLangString(text, langKey, param2);
				return 0;
			}
			if (num == 8 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7) && objectTranslator.Assignable<object>(L, 8))
			{
				LangString ls2 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param3 = objectTranslator.GetObject(L, 3, typeof(object));
				object param4 = objectTranslator.GetObject(L, 4, typeof(object));
				object param5 = objectTranslator.GetObject(L, 5, typeof(object));
				object param6 = objectTranslator.GetObject(L, 6, typeof(object));
				object param7 = objectTranslator.GetObject(L, 7, typeof(object));
				object param8 = objectTranslator.GetObject(L, 8, typeof(object));
				lText.SetLangString(ls2, param3, param4, param5, param6, param7, param8);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7))
			{
				LangString ls3 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param9 = objectTranslator.GetObject(L, 3, typeof(object));
				object param10 = objectTranslator.GetObject(L, 4, typeof(object));
				object param11 = objectTranslator.GetObject(L, 5, typeof(object));
				object param12 = objectTranslator.GetObject(L, 6, typeof(object));
				object param13 = objectTranslator.GetObject(L, 7, typeof(object));
				lText.SetLangString(ls3, param9, param10, param11, param12, param13);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6))
			{
				LangString ls4 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param14 = objectTranslator.GetObject(L, 3, typeof(object));
				object param15 = objectTranslator.GetObject(L, 4, typeof(object));
				object param16 = objectTranslator.GetObject(L, 5, typeof(object));
				object param17 = objectTranslator.GetObject(L, 6, typeof(object));
				lText.SetLangString(ls4, param14, param15, param16, param17);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5))
			{
				LangString ls5 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param18 = objectTranslator.GetObject(L, 3, typeof(object));
				object param19 = objectTranslator.GetObject(L, 4, typeof(object));
				object param20 = objectTranslator.GetObject(L, 5, typeof(object));
				lText.SetLangString(ls5, param18, param19, param20);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4))
			{
				LangString ls6 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param21 = objectTranslator.GetObject(L, 3, typeof(object));
				object param22 = objectTranslator.GetObject(L, 4, typeof(object));
				lText.SetLangString(ls6, param21, param22);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				LangString ls7 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param23 = objectTranslator.GetObject(L, 3, typeof(object));
				lText.SetLangString(ls7, param23);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LangString>(L, 2))
			{
				LangString ls8 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				lText.SetLangString(ls8);
				return 0;
			}
			if (num == 9 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7) && objectTranslator.Assignable<object>(L, 8) && objectTranslator.Assignable<object>(L, 9))
			{
				string text2 = Lua.lua_tostring(L, 2);
				long langKey2 = LuaRef.lua_toint64(L, 3);
				object param24 = objectTranslator.GetObject(L, 4, typeof(object));
				object param25 = objectTranslator.GetObject(L, 5, typeof(object));
				object param26 = objectTranslator.GetObject(L, 6, typeof(object));
				object param27 = objectTranslator.GetObject(L, 7, typeof(object));
				object param28 = objectTranslator.GetObject(L, 8, typeof(object));
				object param29 = objectTranslator.GetObject(L, 9, typeof(object));
				lText.SetLangString(text2, langKey2, param24, param25, param26, param27, param28, param29);
				return 0;
			}
			if (num == 8 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7) && objectTranslator.Assignable<object>(L, 8))
			{
				string text3 = Lua.lua_tostring(L, 2);
				long langKey3 = LuaRef.lua_toint64(L, 3);
				object param30 = objectTranslator.GetObject(L, 4, typeof(object));
				object param31 = objectTranslator.GetObject(L, 5, typeof(object));
				object param32 = objectTranslator.GetObject(L, 6, typeof(object));
				object param33 = objectTranslator.GetObject(L, 7, typeof(object));
				object param34 = objectTranslator.GetObject(L, 8, typeof(object));
				lText.SetLangString(text3, langKey3, param30, param31, param32, param33, param34);
				return 0;
			}
			if (num == 7 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7))
			{
				string text4 = Lua.lua_tostring(L, 2);
				long langKey4 = LuaRef.lua_toint64(L, 3);
				object param35 = objectTranslator.GetObject(L, 4, typeof(object));
				object param36 = objectTranslator.GetObject(L, 5, typeof(object));
				object param37 = objectTranslator.GetObject(L, 6, typeof(object));
				object param38 = objectTranslator.GetObject(L, 7, typeof(object));
				lText.SetLangString(text4, langKey4, param35, param36, param37, param38);
				return 0;
			}
			if (num == 6 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6))
			{
				string text5 = Lua.lua_tostring(L, 2);
				long langKey5 = LuaRef.lua_toint64(L, 3);
				object param39 = objectTranslator.GetObject(L, 4, typeof(object));
				object param40 = objectTranslator.GetObject(L, 5, typeof(object));
				object param41 = objectTranslator.GetObject(L, 6, typeof(object));
				lText.SetLangString(text5, langKey5, param39, param40, param41);
				return 0;
			}
			if (num == 5 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5))
			{
				string text6 = Lua.lua_tostring(L, 2);
				long langKey6 = LuaRef.lua_toint64(L, 3);
				object param42 = objectTranslator.GetObject(L, 4, typeof(object));
				object param43 = objectTranslator.GetObject(L, 5, typeof(object));
				lText.SetLangString(text6, langKey6, param42, param43);
				return 0;
			}
			if (num == 4 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)) && objectTranslator.Assignable<object>(L, 4))
			{
				string text7 = Lua.lua_tostring(L, 2);
				long langKey7 = LuaRef.lua_toint64(L, 3);
				object param44 = objectTranslator.GetObject(L, 4, typeof(object));
				lText.SetLangString(text7, langKey7, param44);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) || LuaRef.lua_isint64(L, 3)))
			{
				string text8 = Lua.lua_tostring(L, 2);
				long langKey8 = LuaRef.lua_toint64(L, 3);
				lText.SetLangString(text8, langKey8);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LText.SetLangString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FreeFormatLangString(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FreeFormatLangString();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLanguageResource(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			object languageResource = ((LText)objectTranslator.FastGetCSObj(L, 1)).GetLanguageResource();
			objectTranslator.PushAny(L, languageResource);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetResourcePath(IntPtr L)
	{
		try
		{
			string resourcePath = ((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetResourcePath();
			Lua.lua_pushstring(L, resourcePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetResourcePath(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string resourcePath = Lua.lua_tostring(L, 2);
			lText.SetResourcePath(resourcePath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShouldCheckRegion(IntPtr L)
	{
		try
		{
			bool value = ((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldCheckRegion();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnLanguageChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LText lText = (LText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out I18NConst.ELanguage v);
			lText.OnLanguageChange(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_staticTextKey(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lText.staticTextKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoGenerateKey(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lText.autoGenerateKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNoShareTransKey(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lText.isNoShareTransKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_text(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lText.text);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preferredWidth(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lText.preferredWidth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_letterSpacing(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lText.letterSpacing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_numberMode(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lText.numberMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_format(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lText.format);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_duration(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lText.duration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onTweenComplete(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LText lText = (LText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lText.onTweenComplete);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_number(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lText.number);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_style(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LText lText = (LText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lText.style);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fontOutline(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lText.fontOutline);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fontOutlineColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LText lText = (LText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lText.fontOutlineColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fontOutlineWidth(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lText.fontOutlineWidth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enable3DUI(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lText.enable3DUI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_StaticTextKey(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lText.m_StaticTextKey);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_LetterSpacing(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lText.m_LetterSpacing);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_StyleName(IntPtr L)
	{
		try
		{
			LText lText = (LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lText.m_StyleName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_Style(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LText lText = (LText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lText.m_Style);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_staticTextKey(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).staticTextKey = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoGenerateKey(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoGenerateKey = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNoShareTransKey(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNoShareTransKey = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_text(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_staticText(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).staticText = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_letterSpacing(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).letterSpacing = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_numberMode(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).numberMode = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_format(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).format = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_duration(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).duration = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onTweenComplete(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LText)objectTranslator.FastGetCSObj(L, 1)).onTweenComplete = (LText.TweenCompleteEvent)objectTranslator.GetObject(L, 2, typeof(LText.TweenCompleteEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_number(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).number = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_style(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LText)objectTranslator.FastGetCSObj(L, 1)).style = (LTextStyle)objectTranslator.GetObject(L, 2, typeof(LTextStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fontOutline(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontOutline = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fontOutlineColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LText lText = (LText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lText.fontOutlineColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fontOutlineWidth(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontOutlineWidth = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enable3DUI(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enable3DUI = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_StaticTextKey(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_StaticTextKey = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_LetterSpacing(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_LetterSpacing = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_StyleName(IntPtr L)
	{
		try
		{
			((LText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).m_StyleName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_m_Style(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LText)objectTranslator.FastGetCSObj(L, 1)).m_Style = (LTextStyle)objectTranslator.GetObject(L, 2, typeof(LTextStyle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
