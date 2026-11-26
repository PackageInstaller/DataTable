using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine.EventSystems;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILRichTextWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LRichText);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 7, 5, 5);
		Utils.RegisterFunc(L, -3, "OnPointerClick", _m_OnPointerClick);
		Utils.RegisterFunc(L, -3, "DrawSubFont", _m_DrawSubFont);
		Utils.RegisterFunc(L, -3, "DrawRuby", _m_DrawRuby);
		Utils.RegisterFunc(L, -3, "PlayRubyTextByIndex", _m_PlayRubyTextByIndex);
		Utils.RegisterFunc(L, -3, "ClearRubyTextByIndex", _m_ClearRubyTextByIndex);
		Utils.RegisterFunc(L, -3, "GetRubyTagInfos", _m_GetRubyTagInfos);
		Utils.RegisterFunc(L, -3, "DrawTag", _m_DrawTag);
		Utils.RegisterFunc(L, -2, "rubyData", _g_get_rubyData);
		Utils.RegisterFunc(L, -2, "subFontData", _g_get_subFontData);
		Utils.RegisterFunc(L, -2, "onClick", _g_get_onClick);
		Utils.RegisterFunc(L, -2, "lineAlignment", _g_get_lineAlignment);
		Utils.RegisterFunc(L, -2, "richText", _g_get_richText);
		Utils.RegisterFunc(L, -1, "rubyData", _s_set_rubyData);
		Utils.RegisterFunc(L, -1, "subFontData", _s_set_subFontData);
		Utils.RegisterFunc(L, -1, "onClick", _s_set_onClick);
		Utils.RegisterFunc(L, -1, "lineAlignment", _s_set_lineAlignment);
		Utils.RegisterFunc(L, -1, "richText", _s_set_richText);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 2, 2);
		Utils.RegisterFunc(L, -2, "OnGetPrefab", _g_get_OnGetPrefab);
		Utils.RegisterFunc(L, -2, "OnReleasePrefab", _g_get_OnReleasePrefab);
		Utils.RegisterFunc(L, -1, "OnGetPrefab", _s_set_OnGetPrefab);
		Utils.RegisterFunc(L, -1, "OnReleasePrefab", _s_set_OnReleasePrefab);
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
				LRichText o = new LRichText();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LRichText constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichText lRichText = (LRichText)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lRichText.OnPointerClick(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DrawSubFont(IntPtr L)
	{
		try
		{
			((LRichText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DrawSubFont();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DrawRuby(IntPtr L)
	{
		try
		{
			((LRichText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DrawRuby();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayRubyTextByIndex(IntPtr L)
	{
		try
		{
			LRichText lRichText = (LRichText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			bool value = lRichText.PlayRubyTextByIndex(index);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearRubyTextByIndex(IntPtr L)
	{
		try
		{
			LRichText lRichText = (LRichText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			lRichText.ClearRubyTextByIndex(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRubyTagInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<LRichText.RubyTagInfo> rubyTagInfos = ((LRichText)objectTranslator.FastGetCSObj(L, 1)).GetRubyTagInfos();
			objectTranslator.Push(L, rubyTagInfos);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DrawTag(IntPtr L)
	{
		try
		{
			((LRichText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DrawTag();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rubyData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichText lRichText = (LRichText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lRichText.rubyData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_subFontData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichText lRichText = (LRichText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lRichText.subFontData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichText lRichText = (LRichText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lRichText.onClick);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lineAlignment(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichText lRichText = (LRichText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lRichText.lineAlignment);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_richText(IntPtr L)
	{
		try
		{
			LRichText lRichText = (LRichText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lRichText.richText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnGetPrefab(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LRichText.OnGetPrefab);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnReleasePrefab(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, LRichText.OnReleasePrefab);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rubyData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LRichText)objectTranslator.FastGetCSObj(L, 1)).rubyData = (LRichText.RubyData)objectTranslator.GetObject(L, 2, typeof(LRichText.RubyData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_subFontData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LRichText)objectTranslator.FastGetCSObj(L, 1)).subFontData = (LRichText.SubFontData)objectTranslator.GetObject(L, 2, typeof(LRichText.SubFontData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LRichText)objectTranslator.FastGetCSObj(L, 1)).onClick = (LRichText.RichTextHrefEvent)objectTranslator.GetObject(L, 2, typeof(LRichText.RichTextHrefEvent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lineAlignment(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichText lRichText = (LRichText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LRichText.LineAlignment v);
			lRichText.lineAlignment = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_richText(IntPtr L)
	{
		try
		{
			((LRichText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).richText = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OnGetPrefab(IntPtr L)
	{
		try
		{
			LRichText.OnGetPrefab = ObjectTranslatorPool.Instance.Find(L).GetDelegate<LRichText.GetPrefab>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OnReleasePrefab(IntPtr L)
	{
		try
		{
			LRichText.OnReleasePrefab = ObjectTranslatorPool.Instance.Find(L).GetDelegate<LRichText.ReleasePrefab>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
