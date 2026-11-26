using System;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILRichTextMeshProUGUIWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LRichTextMeshProUGUI);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 3, 3);
		Utils.RegisterFunc(L, -3, "OnPointerClick", _m_OnPointerClick);
		Utils.RegisterFunc(L, -3, "DrawTag", _m_DrawTag);
		Utils.RegisterFunc(L, -3, "SetAlignment", _m_SetAlignment);
		Utils.RegisterFunc(L, -2, "onClick", _g_get_onClick);
		Utils.RegisterFunc(L, -2, "lineAlignment", _g_get_lineAlignment);
		Utils.RegisterFunc(L, -2, "richText", _g_get_richText);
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
				LRichTextMeshProUGUI o = new LRichTextMeshProUGUI();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LRichTextMeshProUGUI constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichTextMeshProUGUI lRichTextMeshProUGUI = (LRichTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lRichTextMeshProUGUI.OnPointerClick(eventData);
			return 0;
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
			((LRichTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DrawTag();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAlignment(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichTextMeshProUGUI lRichTextMeshProUGUI = (LRichTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out TextAnchor v);
			lRichTextMeshProUGUI.SetAlignment(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LRichTextMeshProUGUI lRichTextMeshProUGUI = (LRichTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lRichTextMeshProUGUI.onClick);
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
			LRichTextMeshProUGUI lRichTextMeshProUGUI = (LRichTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lRichTextMeshProUGUI.lineAlignment);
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
			LRichTextMeshProUGUI lRichTextMeshProUGUI = (LRichTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lRichTextMeshProUGUI.richText);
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
			ObjectTranslatorPool.Instance.Find(L).Push(L, LRichTextMeshProUGUI.OnGetPrefab);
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
			ObjectTranslatorPool.Instance.Find(L).Push(L, LRichTextMeshProUGUI.OnReleasePrefab);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LRichTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1)).onClick = (LRichTextMeshProUGUI.RichTextHrefEvent)objectTranslator.GetObject(L, 2, typeof(LRichTextMeshProUGUI.RichTextHrefEvent));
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
			LRichTextMeshProUGUI lRichTextMeshProUGUI = (LRichTextMeshProUGUI)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out LRichTextMeshProUGUI.LineAlignment v);
			lRichTextMeshProUGUI.lineAlignment = v;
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
			((LRichTextMeshProUGUI)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).richText = Lua.lua_tostring(L, 2);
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
			LRichTextMeshProUGUI.OnGetPrefab = ObjectTranslatorPool.Instance.Find(L).GetDelegate<LRichTextMeshProUGUI.GetPrefab>(L, 1);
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
			LRichTextMeshProUGUI.OnReleasePrefab = ObjectTranslatorPool.Instance.Find(L).GetDelegate<LRichTextMeshProUGUI.ReleasePrefab>(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
