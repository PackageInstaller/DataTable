using System;
using Lens.Framework.Animancer;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkAnimancerClipStateWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(ClipState);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 7, 4);
		Utils.RegisterFunc(L, -3, "Destroy", _m_Destroy);
		Utils.RegisterFunc(L, -2, "Clip", _g_get_Clip);
		Utils.RegisterFunc(L, -2, "MainObject", _g_get_MainObject);
		Utils.RegisterFunc(L, -2, "Length", _g_get_Length);
		Utils.RegisterFunc(L, -2, "IsLooping", _g_get_IsLooping);
		Utils.RegisterFunc(L, -2, "AverageVelocity", _g_get_AverageVelocity);
		Utils.RegisterFunc(L, -2, "ApplyAnimatorIK", _g_get_ApplyAnimatorIK);
		Utils.RegisterFunc(L, -2, "ApplyFootIK", _g_get_ApplyFootIK);
		Utils.RegisterFunc(L, -1, "Clip", _s_set_Clip);
		Utils.RegisterFunc(L, -1, "MainObject", _s_set_MainObject);
		Utils.RegisterFunc(L, -1, "ApplyAnimatorIK", _s_set_ApplyAnimatorIK);
		Utils.RegisterFunc(L, -1, "ApplyFootIK", _s_set_ApplyFootIK);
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
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<AnimationClip>(L, 2))
			{
				ClipState o = new ClipState((AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip)));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.ClipState constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Destroy(IntPtr L)
	{
		try
		{
			((ClipState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Destroy();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Clip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ClipState clipState = (ClipState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, clipState.Clip);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MainObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ClipState clipState = (ClipState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, clipState.MainObject);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Length(IntPtr L)
	{
		try
		{
			ClipState clipState = (ClipState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, clipState.Length);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsLooping(IntPtr L)
	{
		try
		{
			ClipState clipState = (ClipState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, clipState.IsLooping);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AverageVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ClipState clipState = (ClipState)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, clipState.AverageVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ApplyAnimatorIK(IntPtr L)
	{
		try
		{
			ClipState clipState = (ClipState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, clipState.ApplyAnimatorIK);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ApplyFootIK(IntPtr L)
	{
		try
		{
			ClipState clipState = (ClipState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, clipState.ApplyFootIK);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Clip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ClipState)objectTranslator.FastGetCSObj(L, 1)).Clip = (AnimationClip)objectTranslator.GetObject(L, 2, typeof(AnimationClip));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MainObject(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((ClipState)objectTranslator.FastGetCSObj(L, 1)).MainObject = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ApplyAnimatorIK(IntPtr L)
	{
		try
		{
			((ClipState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ApplyAnimatorIK = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ApplyFootIK(IntPtr L)
	{
		try
		{
			((ClipState)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ApplyFootIK = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
