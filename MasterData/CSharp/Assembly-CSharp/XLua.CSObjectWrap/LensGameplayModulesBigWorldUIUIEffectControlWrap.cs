using System;
using Lens.Gameplay.Modules.BigWorld.UI;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldUIUIEffectControlWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UIEffectControl);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 3, 5, 4);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
		Utils.RegisterFunc(L, -3, "IsParticleSystemsPlaying", _m_IsParticleSystemsPlaying);
		Utils.RegisterFunc(L, -2, "IsPlaying", _g_get_IsPlaying);
		Utils.RegisterFunc(L, -2, "particleSystems", _g_get_particleSystems);
		Utils.RegisterFunc(L, -2, "animatr", _g_get_animatr);
		Utils.RegisterFunc(L, -2, "effect", _g_get_effect);
		Utils.RegisterFunc(L, -2, "StopEmitting", _g_get_StopEmitting);
		Utils.RegisterFunc(L, -1, "particleSystems", _s_set_particleSystems);
		Utils.RegisterFunc(L, -1, "animatr", _s_set_animatr);
		Utils.RegisterFunc(L, -1, "effect", _s_set_effect);
		Utils.RegisterFunc(L, -1, "StopEmitting", _s_set_StopEmitting);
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
				UIEffectControl o = new UIEffectControl();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.UI.UIEffectControl constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			((UIEffectControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Play();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Stop(IntPtr L)
	{
		try
		{
			((UIEffectControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Stop();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsParticleSystemsPlaying(IntPtr L)
	{
		try
		{
			bool value = ((UIEffectControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsParticleSystemsPlaying();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsPlaying(IntPtr L)
	{
		try
		{
			UIEffectControl uIEffectControl = (UIEffectControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIEffectControl.IsPlaying);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_particleSystems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIEffectControl uIEffectControl = (UIEffectControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIEffectControl.particleSystems);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animatr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIEffectControl uIEffectControl = (UIEffectControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIEffectControl.animatr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UIEffectControl uIEffectControl = (UIEffectControl)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, uIEffectControl.effect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_StopEmitting(IntPtr L)
	{
		try
		{
			UIEffectControl uIEffectControl = (UIEffectControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, uIEffectControl.StopEmitting);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_particleSystems(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIEffectControl)objectTranslator.FastGetCSObj(L, 1)).particleSystems = (ParticleSystem[])objectTranslator.GetObject(L, 2, typeof(ParticleSystem[]));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_animatr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIEffectControl)objectTranslator.FastGetCSObj(L, 1)).animatr = (Animator)objectTranslator.GetObject(L, 2, typeof(Animator));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effect(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((UIEffectControl)objectTranslator.FastGetCSObj(L, 1)).effect = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_StopEmitting(IntPtr L)
	{
		try
		{
			((UIEffectControl)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopEmitting = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
