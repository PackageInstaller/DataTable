using System;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayUIUISceneManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UISceneManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 7, 0, 0);
		Utils.RegisterFunc(L, -4, "SetSceneVisible", _m_SetSceneVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSceneVisibleTag", _m_SetSceneVisibleTag_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSceneActive", _m_GetSceneActive_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSceneActive", _m_SetSceneActive_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSceneActiveForTimeline", _m_SetSceneActiveForTimeline_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUISceneEntryType", _m_SetUISceneEntryType_xlua_st_);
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
				UISceneManager o = new UISceneManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UISceneManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UISceneManager uISceneManager = (UISceneManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<UISceneManager>.Options>(L, 2))
			{
				Singleton<UISceneManager>.Options options = (Singleton<UISceneManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<UISceneManager>.Options));
				uISceneManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				uISceneManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.UI.UISceneManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSceneVisible_xlua_st_(IntPtr L)
	{
		try
		{
			UISceneManager.SetSceneVisible();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSceneVisibleTag_xlua_st_(IntPtr L)
	{
		try
		{
			bool isActive = LuaRef.lua_toboolean(L, 1);
			string pageName = Lua.lua_tostring(L, 2);
			UISceneManager.SetSceneVisibleTag(isActive, pageName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSceneActive_xlua_st_(IntPtr L)
	{
		try
		{
			bool sceneActive = UISceneManager.GetSceneActive();
			LuaRef.lua_pushboolean(L, sceneActive);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSceneActive_xlua_st_(IntPtr L)
	{
		try
		{
			UISceneManager.SetSceneActive(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSceneActiveForTimeline_xlua_st_(IntPtr L)
	{
		try
		{
			UISceneManager.SetSceneActiveForTimeline(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((UISceneManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUISceneEntryType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EUISceneType v);
			UISceneManager.SetUISceneEntryType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
