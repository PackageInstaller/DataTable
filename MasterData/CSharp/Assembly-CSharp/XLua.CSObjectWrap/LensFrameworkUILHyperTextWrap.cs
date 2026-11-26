using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUILHyperTextWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LHyperText);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 9, 9);
		Utils.RegisterFunc(L, -3, "SetImageClickCallback", _m_SetImageClickCallback);
		Utils.RegisterFunc(L, -3, "SetLinkClickCallback", _m_SetLinkClickCallback);
		Utils.RegisterFunc(L, -3, "GetLinkLineBounds", _m_GetLinkLineBounds);
		Utils.RegisterFunc(L, -3, "OnPointerDown", _m_OnPointerDown);
		Utils.RegisterFunc(L, -3, "OnPointerClick", _m_OnPointerClick);
		Utils.RegisterFunc(L, -3, "OnPointerEnter", _m_OnPointerEnter);
		Utils.RegisterFunc(L, -3, "OnPointerExit", _m_OnPointerExit);
		Utils.RegisterFunc(L, -3, "IsMouseInAnyLinkRegion", _m_IsMouseInAnyLinkRegion);
		Utils.RegisterFunc(L, -3, "BanHoverCheckForFrames", _m_BanHoverCheckForFrames);
		Utils.RegisterFunc(L, -3, "SetNavTargetsEnabled", _m_SetNavTargetsEnabled);
		Utils.RegisterFunc(L, -3, "HasHyperLinkButtons", _m_HasHyperLinkButtons);
		Utils.RegisterFunc(L, -3, "OnStartPlay", _m_OnStartPlay);
		Utils.RegisterFunc(L, -3, "OnPlay", _m_OnPlay);
		Utils.RegisterFunc(L, -3, "OnStopPlay", _m_OnStopPlay);
		Utils.RegisterFunc(L, -3, "OnNavTargetsInitedDelegate", _e_OnNavTargetsInitedDelegate);
		Utils.RegisterFunc(L, -2, "hyperLinkColor", _g_get_hyperLinkColor);
		Utils.RegisterFunc(L, -2, "hyperLinkUnderline", _g_get_hyperLinkUnderline);
		Utils.RegisterFunc(L, -2, "hyperLinkDashedUnderline", _g_get_hyperLinkDashedUnderline);
		Utils.RegisterFunc(L, -2, "dashUnderlineSprite", _g_get_dashUnderlineSprite);
		Utils.RegisterFunc(L, -2, "dashUnderlineHeight", _g_get_dashUnderlineHeight);
		Utils.RegisterFunc(L, -2, "dashUnderlineOffsetY", _g_get_dashUnderlineOffsetY);
		Utils.RegisterFunc(L, -2, "enableImageMix", _g_get_enableImageMix);
		Utils.RegisterFunc(L, -2, "enableHyperLink", _g_get_enableHyperLink);
		Utils.RegisterFunc(L, -2, "text", _g_get_text);
		Utils.RegisterFunc(L, -1, "hyperLinkColor", _s_set_hyperLinkColor);
		Utils.RegisterFunc(L, -1, "hyperLinkUnderline", _s_set_hyperLinkUnderline);
		Utils.RegisterFunc(L, -1, "hyperLinkDashedUnderline", _s_set_hyperLinkDashedUnderline);
		Utils.RegisterFunc(L, -1, "dashUnderlineSprite", _s_set_dashUnderlineSprite);
		Utils.RegisterFunc(L, -1, "dashUnderlineHeight", _s_set_dashUnderlineHeight);
		Utils.RegisterFunc(L, -1, "dashUnderlineOffsetY", _s_set_dashUnderlineOffsetY);
		Utils.RegisterFunc(L, -1, "enableImageMix", _s_set_enableImageMix);
		Utils.RegisterFunc(L, -1, "enableHyperLink", _s_set_enableHyperLink);
		Utils.RegisterFunc(L, -1, "text", _s_set_text);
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
				LHyperText o = new LHyperText();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LHyperText constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetImageClickCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<string> imageClickCallback = objectTranslator.GetDelegate<UnityAction<string>>(L, 2);
			lHyperText.SetImageClickCallback(imageClickCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLinkClickCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<string> linkClickCallback = objectTranslator.GetDelegate<UnityAction<string>>(L, 2);
			lHyperText.SetLinkClickCallback(linkClickCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLinkLineBounds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			int linkIdx = LuaRef.xlua_tointeger(L, 2);
			List<Rect> linkLineBounds = lHyperText.GetLinkLineBounds(linkIdx);
			objectTranslator.Push(L, linkLineBounds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerDown(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lHyperText.OnPointerDown(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerClick(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lHyperText.OnPointerClick(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerEnter(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lHyperText.OnPointerEnter(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPointerExit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			PointerEventData eventData = (PointerEventData)objectTranslator.GetObject(L, 2, typeof(PointerEventData));
			lHyperText.OnPointerExit(eventData);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMouseInAnyLinkRegion(IntPtr L)
	{
		try
		{
			bool value = ((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsMouseInAnyLinkRegion();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BanHoverCheckForFrames(IntPtr L)
	{
		try
		{
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BanHoverCheckForFrames();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNavTargetsEnabled(IntPtr L)
	{
		try
		{
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool navTargetsEnabled = LuaRef.lua_toboolean(L, 2);
			lHyperText.SetNavTargetsEnabled(navTargetsEnabled);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasHyperLinkButtons(IntPtr L)
	{
		try
		{
			bool value = ((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasHyperLinkButtons();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnStartPlay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			LTextMeshProWriter writer = (LTextMeshProWriter)objectTranslator.GetObject(L, 2, typeof(LTextMeshProWriter));
			lHyperText.OnStartPlay(writer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPlay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			LTextMeshProWriter writer = (LTextMeshProWriter)objectTranslator.GetObject(L, 2, typeof(LTextMeshProWriter));
			lHyperText.OnPlay(writer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnStopPlay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			LTextMeshProWriter writer = (LTextMeshProWriter)objectTranslator.GetObject(L, 2, typeof(LTextMeshProWriter));
			lHyperText.OnStopPlay(writer);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hyperLinkColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineColor(L, lHyperText.hyperLinkColor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hyperLinkUnderline(IntPtr L)
	{
		try
		{
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lHyperText.hyperLinkUnderline);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hyperLinkDashedUnderline(IntPtr L)
	{
		try
		{
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lHyperText.hyperLinkDashedUnderline);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dashUnderlineSprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lHyperText.dashUnderlineSprite);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dashUnderlineHeight(IntPtr L)
	{
		try
		{
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lHyperText.dashUnderlineHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dashUnderlineOffsetY(IntPtr L)
	{
		try
		{
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, lHyperText.dashUnderlineOffsetY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableImageMix(IntPtr L)
	{
		try
		{
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lHyperText.enableImageMix);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableHyperLink(IntPtr L)
	{
		try
		{
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lHyperText.enableHyperLink);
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
			LHyperText lHyperText = (LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, lHyperText.text);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hyperLinkColor(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Color val);
			lHyperText.hyperLinkColor = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hyperLinkUnderline(IntPtr L)
	{
		try
		{
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hyperLinkUnderline = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hyperLinkDashedUnderline(IntPtr L)
	{
		try
		{
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hyperLinkDashedUnderline = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dashUnderlineSprite(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LHyperText)objectTranslator.FastGetCSObj(L, 1)).dashUnderlineSprite = (Sprite)objectTranslator.GetObject(L, 2, typeof(Sprite));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dashUnderlineHeight(IntPtr L)
	{
		try
		{
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dashUnderlineHeight = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dashUnderlineOffsetY(IntPtr L)
	{
		try
		{
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dashUnderlineOffsetY = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableImageMix(IntPtr L)
	{
		try
		{
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableImageMix = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enableHyperLink(IntPtr L)
	{
		try
		{
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enableHyperLink = LuaRef.lua_toboolean(L, 2);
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
			((LHyperText)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).text = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_OnNavTargetsInitedDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			LHyperText lHyperText = (LHyperText)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 3);
			if (action == null)
			{
				return Lua.luaL_error(L, "#3 need System.Action!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					lHyperText.OnNavTargetsInitedDelegate += action;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					lHyperText.OnNavTargetsInitedDelegate -= action;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.LHyperText.OnNavTargetsInitedDelegate!");
		return 0;
	}
}
