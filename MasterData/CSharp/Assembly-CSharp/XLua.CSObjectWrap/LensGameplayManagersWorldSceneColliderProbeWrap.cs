using System;
using Lens.Gameplay.Managers.WorldScene;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayManagersWorldSceneColliderProbeWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ColliderProbe);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 2, 2);
		Utils.RegisterFunc(L, -3, "OnEnable", _m_OnEnable);
		Utils.RegisterFunc(L, -3, "SetColliderProbe", _m_SetColliderProbe);
		Utils.RegisterFunc(L, -2, "isRay", _g_get_isRay);
		Utils.RegisterFunc(L, -2, "length", _g_get_length);
		Utils.RegisterFunc(L, -1, "isRay", _s_set_isRay);
		Utils.RegisterFunc(L, -1, "length", _s_set_length);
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
				ColliderProbe o = new ColliderProbe();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Managers.WorldScene.ColliderProbe constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnable(IntPtr L)
	{
		try
		{
			((ColliderProbe)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnable();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetColliderProbe(IntPtr L)
	{
		try
		{
			ColliderProbe colliderProbe = (ColliderProbe)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool colliderProbe2 = LuaRef.lua_toboolean(L, 2);
			colliderProbe.SetColliderProbe(colliderProbe2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isRay(IntPtr L)
	{
		try
		{
			ColliderProbe colliderProbe = (ColliderProbe)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, colliderProbe.isRay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_length(IntPtr L)
	{
		try
		{
			ColliderProbe colliderProbe = (ColliderProbe)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, colliderProbe.length);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isRay(IntPtr L)
	{
		try
		{
			((ColliderProbe)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isRay = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_length(IntPtr L)
	{
		try
		{
			((ColliderProbe)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).length = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
