using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUILoadingSceneEffectWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LoadingSceneEffect);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 3, 3);
		Utils.RegisterFunc(L, -3, "Awake", _m_Awake);
		Utils.RegisterFunc(L, -3, "SetMaterial", _m_SetMaterial);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -2, "materials", _g_get_materials);
		Utils.RegisterFunc(L, -2, "waitStart", _g_get_waitStart);
		Utils.RegisterFunc(L, -2, "slider", _g_get_slider);
		Utils.RegisterFunc(L, -1, "materials", _s_set_materials);
		Utils.RegisterFunc(L, -1, "waitStart", _s_set_waitStart);
		Utils.RegisterFunc(L, -1, "slider", _s_set_slider);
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
				LoadingSceneEffect o = new LoadingSceneEffect();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.LoadingSceneEffect constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Awake(IntPtr L)
	{
		try
		{
			((LoadingSceneEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Awake();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMaterial(IntPtr L)
	{
		try
		{
			LoadingSceneEffect loadingSceneEffect = (LoadingSceneEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string material = Lua.lua_tostring(L, 2);
			loadingSceneEffect.SetMaterial(material);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((LoadingSceneEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_materials(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LoadingSceneEffect loadingSceneEffect = (LoadingSceneEffect)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, loadingSceneEffect.materials);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waitStart(IntPtr L)
	{
		try
		{
			LoadingSceneEffect loadingSceneEffect = (LoadingSceneEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, loadingSceneEffect.waitStart);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slider(IntPtr L)
	{
		try
		{
			LoadingSceneEffect loadingSceneEffect = (LoadingSceneEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, loadingSceneEffect.slider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_materials(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LoadingSceneEffect)objectTranslator.FastGetCSObj(L, 1)).materials = (List<Material>)objectTranslator.GetObject(L, 2, typeof(List<Material>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waitStart(IntPtr L)
	{
		try
		{
			((LoadingSceneEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waitStart = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_slider(IntPtr L)
	{
		try
		{
			((LoadingSceneEffect)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).slider = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
