using System;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILTextMeshProUGUIWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LTextMeshProUGUI);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 16, 11, 9);
		Utils.RegisterFunc(L, -3, "RefreshStyle", _m_RefreshStyle);
		Utils.RegisterFunc(L, -3, "StyleCopyFrom", _m_StyleCopyFrom);
		Utils.RegisterFunc(L, -3, "SetLangString", _m_SetLangString);
		Utils.RegisterFunc(L, -3, "FreeFormatLangString", _m_FreeFormatLangString);
		Utils.RegisterFunc(L, -3, "LoadColorStyle", _m_LoadColorStyle);
		Utils.RegisterFunc(L, -3, "SetColorGradient", _m_SetColorGradient);
		Utils.RegisterFunc(L, -3, "SetFontAsset", _m_SetFontAsset);
		Utils.RegisterFunc(L, -3, "SetFontMaterial", _m_SetFontMaterial);
		Utils.RegisterFunc(L, -3, "SetDecorateTxt", _m_SetDecorateTxt);
		Utils.RegisterFunc(L, -3, "ClearBindings", _m_ClearBindings);
		Utils.RegisterFunc(L, -3, "GetLanguageResource", _m_GetLanguageResource);
		Utils.RegisterFunc(L, -3, "GetResourcePath", _m_GetResourcePath);
		Utils.RegisterFunc(L, -3, "SetResourcePath", _m_SetResourcePath);
		Utils.RegisterFunc(L, -3, "ShouldCheckRegion", _m_ShouldCheckRegion);
		Utils.RegisterFunc(L, -3, "OnLanguageChange", _m_OnLanguageChange);
		Utils.RegisterFunc(L, -3, "SetVerticesDirty", _m_SetVerticesDirty);
		Utils.RegisterFunc(L, -2, "fontAssetPath", _g_get_fontAssetPath);
		Utils.RegisterFunc(L, -2, "style", _g_get_style);
		Utils.RegisterFunc(L, -2, "fontMaterialName", _g_get_fontMaterialName);
		Utils.RegisterFunc(L, -2, "staticTextKey", _g_get_staticTextKey);
		Utils.RegisterFunc(L, -2, "autoGenerateKey", _g_get_autoGenerateKey);
		Utils.RegisterFunc(L, -2, "isNoShareTransKey", _g_get_isNoShareTransKey);
		Utils.RegisterFunc(L, -2, "text", _g_get_text);
		Utils.RegisterFunc(L, -2, "preferredHeight", _g_get_preferredHeight);
		Utils.RegisterFunc(L, -2, "isAwake", _g_get_isAwake);
		Utils.RegisterFunc(L, -2, "colorStyleName", _g_get_colorStyleName);
		Utils.RegisterFunc(L, -2, "fontStyleName", _g_get_fontStyleName);
		Utils.RegisterFunc(L, -1, "fontAssetPath", _s_set_fontAssetPath);
		Utils.RegisterFunc(L, -1, "fontMaterialName", _s_set_fontMaterialName);
		Utils.RegisterFunc(L, -1, "staticTextKey", _s_set_staticTextKey);
		Utils.RegisterFunc(L, -1, "autoGenerateKey", _s_set_autoGenerateKey);
		Utils.RegisterFunc(L, -1, "isNoShareTransKey", _s_set_isNoShareTransKey);
		Utils.RegisterFunc(L, -1, "staticText", _s_set_staticText);
		Utils.RegisterFunc(L, -1, "text", _s_set_text);
		Utils.RegisterFunc(L, -1, "colorStyleName", _s_set_colorStyleName);
		Utils.RegisterFunc(L, -1, "fontStyleName", _s_set_fontStyleName);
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
				LTextMeshProUGUI o = new LTextMeshProUGUI();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LTextMeshProUGUI constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshStyle(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshStyle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StyleCopyFrom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			LTMPStyle style = (LTMPStyle)objectTranslator.GetObject(L, 2, typeof(LTMPStyle));
			lTextMeshProUGUI.StyleCopyFrom(style);
			return 0;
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<FormatLangString>(L, 2))
			{
				FormatLangString langString = (FormatLangString)objectTranslator.GetObject(L, 2, typeof(FormatLangString));
				lTextMeshProUGUI.SetLangString(langString);
				return 0;
			}
			if (num >= 2 && objectTranslator.Assignable<LangString>(L, 2) && (LuaTypes.LUA_TNONE == LuaRef.lua_type(L, 3) || objectTranslator.Assignable<object>(L, 3)))
			{
				LangString ls = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object[] param = objectTranslator.GetParams<object>(L, 3);
				lTextMeshProUGUI.SetLangString(ls, param);
				return 0;
			}
			if (num == 8 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7) && objectTranslator.Assignable<object>(L, 8))
			{
				LangString ls2 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param2 = objectTranslator.GetObject(L, 3, typeof(object));
				object param3 = objectTranslator.GetObject(L, 4, typeof(object));
				object param4 = objectTranslator.GetObject(L, 5, typeof(object));
				object param5 = objectTranslator.GetObject(L, 6, typeof(object));
				object param6 = objectTranslator.GetObject(L, 7, typeof(object));
				object param7 = objectTranslator.GetObject(L, 8, typeof(object));
				lTextMeshProUGUI.SetLangString(ls2, param2, param3, param4, param5, param6, param7);
				return 0;
			}
			if (num == 7 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6) && objectTranslator.Assignable<object>(L, 7))
			{
				LangString ls3 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param8 = objectTranslator.GetObject(L, 3, typeof(object));
				object param9 = objectTranslator.GetObject(L, 4, typeof(object));
				object param10 = objectTranslator.GetObject(L, 5, typeof(object));
				object param11 = objectTranslator.GetObject(L, 6, typeof(object));
				object param12 = objectTranslator.GetObject(L, 7, typeof(object));
				lTextMeshProUGUI.SetLangString(ls3, param8, param9, param10, param11, param12);
				return 0;
			}
			if (num == 6 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5) && objectTranslator.Assignable<object>(L, 6))
			{
				LangString ls4 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param13 = objectTranslator.GetObject(L, 3, typeof(object));
				object param14 = objectTranslator.GetObject(L, 4, typeof(object));
				object param15 = objectTranslator.GetObject(L, 5, typeof(object));
				object param16 = objectTranslator.GetObject(L, 6, typeof(object));
				lTextMeshProUGUI.SetLangString(ls4, param13, param14, param15, param16);
				return 0;
			}
			if (num == 5 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4) && objectTranslator.Assignable<object>(L, 5))
			{
				LangString ls5 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param17 = objectTranslator.GetObject(L, 3, typeof(object));
				object param18 = objectTranslator.GetObject(L, 4, typeof(object));
				object param19 = objectTranslator.GetObject(L, 5, typeof(object));
				lTextMeshProUGUI.SetLangString(ls5, param17, param18, param19);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3) && objectTranslator.Assignable<object>(L, 4))
			{
				LangString ls6 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param20 = objectTranslator.GetObject(L, 3, typeof(object));
				object param21 = objectTranslator.GetObject(L, 4, typeof(object));
				lTextMeshProUGUI.SetLangString(ls6, param20, param21);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<LangString>(L, 2) && objectTranslator.Assignable<object>(L, 3))
			{
				LangString ls7 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				object param22 = objectTranslator.GetObject(L, 3, typeof(object));
				lTextMeshProUGUI.SetLangString(ls7, param22);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LangString>(L, 2))
			{
				LangString ls8 = (LangString)objectTranslator.GetObject(L, 2, typeof(LangString));
				lTextMeshProUGUI.SetLangString(ls8);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LTextMeshProUGUI.SetLangString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FreeFormatLangString(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FreeFormatLangString();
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			lTextMeshProUGUI.LoadColorStyle(name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColorGradient(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			objectTranslator.Get(L, 3, out Color val2);
			objectTranslator.Get(L, 4, out Color val3);
			objectTranslator.Get(L, 5, out Color val4);
			lTextMeshProUGUI.SetColorGradient(val, val2, val3, val4);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFontAsset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string fontAsset = Lua.lua_tostring(L, 2);
				lTextMeshProUGUI.SetFontAsset(fontAsset);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ETMPFontType>(L, 2))
			{
				objectTranslator.Get(L, 2, out ETMPFontType v);
				lTextMeshProUGUI.SetFontAsset(v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LTextMeshProUGUI.SetFontAsset!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFontMaterial(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string matName = Lua.lua_tostring(L, 2);
				string language = Lua.lua_tostring(L, 3);
				lTextMeshProUGUI.SetFontMaterial(matName, language);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string matName2 = Lua.lua_tostring(L, 2);
				lTextMeshProUGUI.SetFontMaterial(matName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LTextMeshProUGUI.SetFontMaterial!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDecorateTxt(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string decorateTxt = Lua.lua_tostring(L, 2);
			lTextMeshProUGUI.SetDecorateTxt(decorateTxt);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBindings(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearBindings();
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
			object languageResource = ((LTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1)).GetLanguageResource();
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
			string resourcePath = ((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetResourcePath();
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string resourcePath = Lua.lua_tostring(L, 2);
			lTextMeshProUGUI.SetResourcePath(resourcePath);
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
			bool value = ((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ShouldCheckRegion();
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out I18NConst.ELanguage v);
			lTextMeshProUGUI.OnLanguageChange(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVerticesDirty(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SetVerticesDirty();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fontAssetPath(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lTextMeshProUGUI.fontAssetPath);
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lTextMeshProUGUI.style);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fontMaterialName(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lTextMeshProUGUI.fontMaterialName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_staticTextKey(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lTextMeshProUGUI.staticTextKey);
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lTextMeshProUGUI.autoGenerateKey);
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lTextMeshProUGUI.isNoShareTransKey);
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
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lTextMeshProUGUI.text);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preferredHeight(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lTextMeshProUGUI.preferredHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAwake(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lTextMeshProUGUI.isAwake);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colorStyleName(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lTextMeshProUGUI.colorStyleName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fontStyleName(IntPtr L)
	{
		try
		{
			LTextMeshProUGUI lTextMeshProUGUI = (LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lTextMeshProUGUI.fontStyleName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fontAssetPath(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontAssetPath = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fontMaterialName(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontMaterialName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_staticTextKey(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).staticTextKey = Lua.lua_tostring(L, 2);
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
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoGenerateKey = LuaRef.lua_toboolean(L, 2);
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
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isNoShareTransKey = LuaRef.lua_toboolean(L, 2);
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
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).staticText = Lua.lua_tostring(L, 2);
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
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_colorStyleName(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).colorStyleName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fontStyleName(IntPtr L)
	{
		try
		{
			((LTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).fontStyleName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
