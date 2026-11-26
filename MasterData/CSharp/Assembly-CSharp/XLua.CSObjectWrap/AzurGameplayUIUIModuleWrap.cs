using System;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIUIModuleWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIModule);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 15, 8, 3);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "SetOptions", _m_SetOptions);
		Utils.RegisterFunc(L, -3, "BindComponent", _m_BindComponent);
		Utils.RegisterFunc(L, -3, "UnBindComponent", _m_UnBindComponent);
		Utils.RegisterFunc(L, -3, "Created", _m_Created);
		Utils.RegisterFunc(L, -3, "OnPreOpen", _m_OnPreOpen);
		Utils.RegisterFunc(L, -3, "OnOpen", _m_OnOpen);
		Utils.RegisterFunc(L, -3, "OnShow", _m_OnShow);
		Utils.RegisterFunc(L, -3, "OnHide", _m_OnHide);
		Utils.RegisterFunc(L, -3, "OnClose", _m_OnClose);
		Utils.RegisterFunc(L, -3, "OnTopChange", _m_OnTopChange);
		Utils.RegisterFunc(L, -3, "Destroy", _m_Destroy);
		Utils.RegisterFunc(L, -3, "SetActive", _m_SetActive);
		Utils.RegisterFunc(L, -3, "PlayAnimation", _m_PlayAnimation);
		Utils.RegisterFunc(L, -3, "StopAnimation", _m_StopAnimation);
		Utils.RegisterFunc(L, -2, "gameObject", _g_get_gameObject);
		Utils.RegisterFunc(L, -2, "bind", _g_get_bind);
		Utils.RegisterFunc(L, -2, "uiBinding", _g_get_uiBinding);
		Utils.RegisterFunc(L, -2, "transition", _g_get_transition);
		Utils.RegisterFunc(L, -2, "options", _g_get_options);
		Utils.RegisterFunc(L, -2, "status", _g_get_status);
		Utils.RegisterFunc(L, -2, "bOpen", _g_get_bOpen);
		Utils.RegisterFunc(L, -2, "bShow", _g_get_bShow);
		Utils.RegisterFunc(L, -1, "status", _s_set_status);
		Utils.RegisterFunc(L, -1, "bOpen", _s_set_bOpen);
		Utils.RegisterFunc(L, -1, "bShow", _s_set_bShow);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Azur.Gameplay.UI.UIModule does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 2))
			{
				GameObject p = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				uIModule.Initialize(p);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 2) && objectTranslator.Assignable<UIModuleOptions>(L, 3))
			{
				GameObject p2 = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
				UIModuleOptions options = (UIModuleOptions)objectTranslator.GetObject(L, 3, typeof(UIModuleOptions));
				uIModule.Initialize(p2, options);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIModule.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetOptions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			UIModuleOptions options = (UIModuleOptions)objectTranslator.GetObject(L, 2, typeof(UIModuleOptions));
			uIModule.SetOptions(options);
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).BindComponent();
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnBindComponent();
			return 0;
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Created();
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnPreOpen();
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnOpen();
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnShow();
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnHide();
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnClose();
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnTopChange();
			return 0;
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Destroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetActive(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				bool isActive = LuaRef.lua_toboolean(L, 2);
				bool isTransition = LuaRef.lua_toboolean(L, 3);
				UniTask uniTask = uIModule.SetActive(isActive, isTransition);
				objectTranslator.Push(L, uniTask);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool isActive2 = LuaRef.lua_toboolean(L, 2);
				UniTask uniTask2 = uIModule.SetActive(isActive2);
				objectTranslator.Push(L, uniTask2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UIModule.SetActive!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayAnimation(IntPtr L)
	{
		try
		{
			UIModule uIModule = (UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string animationName = Lua.lua_tostring(L, 2);
			uIModule.PlayAnimation(animationName);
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
			UIModule uIModule = (UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string animationName = Lua.lua_tostring(L, 2);
			uIModule.StopAnimation(animationName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gameObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIModule.gameObject);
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
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIModule.bind);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiBinding(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIModule.uiBinding);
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
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIModule.transition);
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
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIModule.options);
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
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIModule.status);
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
			UIModule uIModule = (UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIModule.bOpen);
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
			UIModule uIModule = (UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIModule.bShow);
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
			UIModule uIModule = (UIModule)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EUIStatus v);
			uIModule.status = v;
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bOpen = LuaRef.lua_toboolean(L, 2);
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
			((UIModule)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).bShow = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
