using System;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldGlobalEffectManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GlobalEffectManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 0, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 6, 2, 2);
		Utils.RegisterFunc(L, -4, "FadeInSceneDarken", _m_FadeInSceneDarken_xlua_st_);
		Utils.RegisterFunc(L, -4, "FadeOutSceneDarken", _m_FadeOutSceneDarken_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBSCBright", _m_SetBSCBright_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBSCSaturation", _m_SetBSCSaturation_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBSCContrast", _m_SetBSCContrast_xlua_st_);
		Utils.RegisterFunc(L, -2, "globalEffectNode", _g_get_globalEffectNode);
		Utils.RegisterFunc(L, -2, "controlEntityNode", _g_get_controlEntityNode);
		Utils.RegisterFunc(L, -1, "globalEffectNode", _s_set_globalEffectNode);
		Utils.RegisterFunc(L, -1, "controlEntityNode", _s_set_controlEntityNode);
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
				GlobalEffectManager o = new GlobalEffectManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.GlobalEffectManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GlobalEffectManager globalEffectManager = (GlobalEffectManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<GlobalEffectManager>.Options>(L, 2))
			{
				Singleton<GlobalEffectManager>.Options options = (Singleton<GlobalEffectManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<GlobalEffectManager>.Options));
				globalEffectManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				globalEffectManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.GlobalEffectManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			((GlobalEffectManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdate(IntPtr L)
	{
		try
		{
			((GlobalEffectManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FadeInSceneDarken_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int priority = LuaRef.xlua_tointeger(L, 1);
			MyCurve curve = (MyCurve)objectTranslator.GetObject(L, 2, typeof(MyCurve));
			int time = LuaRef.xlua_tointeger(L, 3);
			objectTranslator.Get(L, 4, out Color val);
			float target = (float)LuaRef.lua_tonumber(L, 5);
			int value = GlobalEffectManager.FadeInSceneDarken(priority, curve, time, val, target);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FadeOutSceneDarken_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int index = LuaRef.xlua_tointeger(L, 1);
			MyCurve curve = (MyCurve)objectTranslator.GetObject(L, 2, typeof(MyCurve));
			int time = LuaRef.xlua_tointeger(L, 3);
			GlobalEffectManager.FadeOutSceneDarken(index, curve, time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBSCBright_xlua_st_(IntPtr L)
	{
		try
		{
			GlobalEffectManager.SetBSCBright((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBSCSaturation_xlua_st_(IntPtr L)
	{
		try
		{
			GlobalEffectManager.SetBSCSaturation((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBSCContrast_xlua_st_(IntPtr L)
	{
		try
		{
			GlobalEffectManager.SetBSCContrast((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalEffectNode(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, GlobalEffectManager.globalEffectNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controlEntityNode(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, GlobalEffectManager.controlEntityNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_globalEffectNode(IntPtr L)
	{
		try
		{
			GlobalEffectManager.globalEffectNode = (GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_controlEntityNode(IntPtr L)
	{
		try
		{
			GlobalEffectManager.controlEntityNode = (GameObject)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
