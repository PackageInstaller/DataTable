using System;
using Lens.Gameplay.Tools;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayToolsFingerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Finger);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 3, 2);
		Utils.RegisterFunc(L, -3, "UpdatePosition", _m_UpdatePosition);
		Utils.RegisterFunc(L, -3, "UpdataActionTime", _m_UpdataActionTime);
		Utils.RegisterFunc(L, -2, "phase", _g_get_phase);
		Utils.RegisterFunc(L, -2, "gesture", _g_get_gesture);
		Utils.RegisterFunc(L, -2, "safeLongTapExceeded", _g_get_safeLongTapExceeded);
		Utils.RegisterFunc(L, -1, "phase", _s_set_phase);
		Utils.RegisterFunc(L, -1, "gesture", _s_set_gesture);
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
				Finger o = new Finger();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Tools.Finger constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdatePosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Finger finger = (Finger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			finger.UpdatePosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdataActionTime(IntPtr L)
	{
		try
		{
			Finger finger = (Finger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float curTime = (float)LuaRef.lua_tonumber(L, 2);
			finger.UpdataActionTime(curTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_safeLongTapExceeded(IntPtr L)
	{
		try
		{
			Finger finger = (Finger)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, finger.safeLongTapExceeded);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, ex.ToString());
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_phase(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Finger finger = (Finger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, finger.phase);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gesture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Finger finger = (Finger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, finger.gesture);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_phase(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Finger finger = (Finger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EPhaseType v);
			finger.phase = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_gesture(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Finger finger = (Finger)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EGestureType v);
			finger.gesture = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
