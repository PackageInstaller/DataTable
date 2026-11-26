using System;
using Azur.Gameplay;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Framework.Managers;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIPageWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Page);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 23, 27, 8);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "SetOptions", _m_SetOptions);
		Utils.RegisterFunc(L, -3, "SetCloseOptions", _m_SetCloseOptions);
		Utils.RegisterFunc(L, -3, "RefreshPagePanel", _m_RefreshPagePanel);
		Utils.RegisterFunc(L, -3, "Generate", _m_Generate);
		Utils.RegisterFunc(L, -3, "Created", _m_Created);
		Utils.RegisterFunc(L, -3, "ReCreated", _m_ReCreated);
		Utils.RegisterFunc(L, -3, "BindComponent", _m_BindComponent);
		Utils.RegisterFunc(L, -3, "UnBindComponent", _m_UnBindComponent);
		Utils.RegisterFunc(L, -3, "PlayTransition", _m_PlayTransition);
		Utils.RegisterFunc(L, -3, "PlayAnimation", _m_PlayAnimation);
		Utils.RegisterFunc(L, -3, "StopAnimation", _m_StopAnimation);
		Utils.RegisterFunc(L, -3, "OnPreOpen", _m_OnPreOpen);
		Utils.RegisterFunc(L, -3, "OnOpen", _m_OnOpen);
		Utils.RegisterFunc(L, -3, "OnShow", _m_OnShow);
		Utils.RegisterFunc(L, -3, "OnHide", _m_OnHide);
		Utils.RegisterFunc(L, -3, "OnClose", _m_OnClose);
		Utils.RegisterFunc(L, -3, "OnTopChange", _m_OnTopChange);
		Utils.RegisterFunc(L, -3, "OnCloseCallback", _m_OnCloseCallback);
		Utils.RegisterFunc(L, -3, "SetCSharpCloseCallback", _m_SetCSharpCloseCallback);
		Utils.RegisterFunc(L, -3, "CheckCanFindTargetCellItem", _m_CheckCanFindTargetCellItem);
		Utils.RegisterFunc(L, -3, "FindTargetCellItem", _m_FindTargetCellItem);
		Utils.RegisterFunc(L, -3, "Destroy", _m_Destroy);
		Utils.RegisterFunc(L, -2, "name", _g_get_name);
		Utils.RegisterFunc(L, -2, "status", _g_get_status);
		Utils.RegisterFunc(L, -2, "bOpen", _g_get_bOpen);
		Utils.RegisterFunc(L, -2, "bShow", _g_get_bShow);
		Utils.RegisterFunc(L, -2, "config", _g_get_config);
		Utils.RegisterFunc(L, -2, "needCutback", _g_get_needCutback);
		Utils.RegisterFunc(L, -2, "options", _g_get_options);
		Utils.RegisterFunc(L, -2, "closeOptions", _g_get_closeOptions);
		Utils.RegisterFunc(L, -2, "csCloseCallback", _g_get_csCloseCallback);
		Utils.RegisterFunc(L, -2, "gameObject", _g_get_gameObject);
		Utils.RegisterFunc(L, -2, "canvas", _g_get_canvas);
		Utils.RegisterFunc(L, -2, "raycaster", _g_get_raycaster);
		Utils.RegisterFunc(L, -2, "bind", _g_get_bind);
		Utils.RegisterFunc(L, -2, "transition", _g_get_transition);
		Utils.RegisterFunc(L, -2, "loader", _g_get_loader);
		Utils.RegisterFunc(L, -2, "aspect", _g_get_aspect);
		Utils.RegisterFunc(L, -2, "blurBackground", _g_get_blurBackground);
		Utils.RegisterFunc(L, -2, "isBlurBackgroundEnabled", _g_get_isBlurBackgroundEnabled);
		Utils.RegisterFunc(L, -2, "rectTransform", _g_get_rectTransform);
		Utils.RegisterFunc(L, -2, "isShowed", _g_get_isShowed);
		Utils.RegisterFunc(L, -2, "isHidden", _g_get_isHidden);
		Utils.RegisterFunc(L, -2, "isOnTop", _g_get_isOnTop);
		Utils.RegisterFunc(L, -2, "lastIsOnTop", _g_get_lastIsOnTop);
		Utils.RegisterFunc(L, -2, "topLv", _g_get_topLv);
		Utils.RegisterFunc(L, -2, "lastTopLv", _g_get_lastTopLv);
		Utils.RegisterFunc(L, -2, "IsImmediatelyDestroyUIOptions", _g_get_IsImmediatelyDestroyUIOptions);
		Utils.RegisterFunc(L, -2, "overrideInputMap", _g_get_overrideInputMap);
		Utils.RegisterFunc(L, -1, "status", _s_set_status);
		Utils.RegisterFunc(L, -1, "bOpen", _s_set_bOpen);
		Utils.RegisterFunc(L, -1, "bShow", _s_set_bShow);
		Utils.RegisterFunc(L, -1, "config", _s_set_config);
		Utils.RegisterFunc(L, -1, "needCutback", _s_set_needCutback);
		Utils.RegisterFunc(L, -1, "csCloseCallback", _s_set_csCloseCallback);
		Utils.RegisterFunc(L, -1, "IsImmediatelyDestroyUIOptions", _s_set_IsImmediatelyDestroyUIOptions);
		Utils.RegisterFunc(L, -1, "overrideInputMap", _s_set_overrideInputMap);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.UI.Page does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PageConfig v);
			page.Initialize(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOptions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			UIOptions options = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
			page.SetOptions(options);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCloseOptions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			UIOptions closeOptions = (UIOptions)objectTranslator.GetObject(L, 2, typeof(UIOptions));
			page.SetCloseOptions(closeOptions);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPagePanel(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RefreshPagePanel();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Generate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			string path = Lua.lua_tostring(L, 2);
			Transform root = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
			bool isSync = LuaRef.lua_toboolean(L, 4);
			bool defaultActive = LuaRef.lua_toboolean(L, 5);
			UniTask<bool> uniTask = page.Generate(path, root, isSync, defaultActive);
			objectTranslator.Push(L, uniTask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Created(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Created();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReCreated(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ReCreated();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BindComponent(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BindComponent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnBindComponent(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnBindComponent();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayTransition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUITransitionType v);
			page.PlayTransition(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAnimation(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string animationName = Lua.lua_tostring(L, 2);
			page.PlayAnimation(animationName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopAnimation(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string animationName = Lua.lua_tostring(L, 2);
			page.StopAnimation(animationName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnPreOpen(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnPreOpen();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnOpen(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnOpen();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnShow(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnShow();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnHide(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnHide();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnClose(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnClose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnTopChange(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnTopChange();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCloseCallback(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnCloseCallback();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCSharpCloseCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			Action cSharpCloseCallback = objectTranslator.GetDelegate<Action>(L, 2);
			page.SetCSharpCloseCallback(cSharpCloseCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanFindTargetCellItem(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int guideSerializeId = LuaRef.xlua_tointeger(L, 2);
			int guideParam = LuaRef.xlua_tointeger(L, 3);
			bool value = page.CheckCanFindTargetCellItem(guideSerializeId, guideParam);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindTargetCellItem(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			int guideSerializeId = LuaRef.xlua_tointeger(L, 2);
			int guideParam = LuaRef.xlua_tointeger(L, 3);
			GameObject o = page.FindTargetCellItem(guideSerializeId, guideParam);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Destroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_name(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, page.name);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_status(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.status);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bOpen(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.bOpen);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bShow(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.bShow);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.config);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_needCutback(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.needCutback);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_options(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.options);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_closeOptions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.closeOptions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_csCloseCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.csCloseCallback);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gameObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.gameObject);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canvas(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.canvas);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_raycaster(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.raycaster);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bind(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.bind);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_transition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.transition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_loader(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.loader);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aspect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.aspect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_blurBackground(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.blurBackground);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isBlurBackgroundEnabled(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.isBlurBackgroundEnabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rectTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.rectTransform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isShowed(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.isShowed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isHidden(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.isHidden);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isOnTop(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.isOnTop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastIsOnTop(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.lastIsOnTop);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_topLv(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, page.topLv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastTopLv(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, page.lastTopLv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsImmediatelyDestroyUIOptions(IntPtr L)
	{
		try
		{
			Page page = (Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, page.IsImmediatelyDestroyUIOptions);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_overrideInputMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, page.overrideInputMap);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_status(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			page.status = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bOpen(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bOpen = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bShow(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bShow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_config(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PageConfig v);
			page.config = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_needCutback(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).needCutback = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_csCloseCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Page)objectTranslator.FastGetCSObj(L, 1)).csCloseCallback = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsImmediatelyDestroyUIOptions(IntPtr L)
	{
		try
		{
			((Page)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsImmediatelyDestroyUIOptions = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_overrideInputMap(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Page page = (Page)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EInputMapType v);
			page.overrideInputMap = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
