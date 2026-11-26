using System;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LAnimationWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(LAnimation);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 8, 8, 10);
		Utils.RegisterFunc(L, -3, "SampleAnimation", _m_SampleAnimation);
		Utils.RegisterFunc(L, -3, "AddPlayTask", _m_AddPlayTask);
		Utils.RegisterFunc(L, -3, "StopCurrent", _m_StopCurrent);
		Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
		Utils.RegisterFunc(L, -3, "TickTaskQueue", _m_TickTaskQueue);
		Utils.RegisterFunc(L, -3, "OnAnimationEvent", _m_OnAnimationEvent);
		Utils.RegisterFunc(L, -3, "TickCustomAnimation", _m_TickCustomAnimation);
		Utils.RegisterFunc(L, -3, "CustomPlay", _m_CustomPlay);
		Utils.RegisterFunc(L, -2, "onAnimEvent", _g_get_onAnimEvent);
		Utils.RegisterFunc(L, -2, "onEnd", _g_get_onEnd);
		Utils.RegisterFunc(L, -2, "onEndTaskId", _g_get_onEndTaskId);
		Utils.RegisterFunc(L, -2, "Animation", _g_get_Animation);
		Utils.RegisterFunc(L, -2, "setToAnimationBeginningWhenStart", _g_get_setToAnimationBeginningWhenStart);
		Utils.RegisterFunc(L, -2, "setToAnimationEndingWhenDisabled", _g_get_setToAnimationEndingWhenDisabled);
		Utils.RegisterFunc(L, -2, "enablePhaseAlignment", _g_get_enablePhaseAlignment);
		Utils.RegisterFunc(L, -2, "ignoreTimeScale", _g_get_ignoreTimeScale);
		Utils.RegisterFunc(L, -1, "playAnimation", _s_set_playAnimation);
		Utils.RegisterFunc(L, -1, "playQueueAnimation", _s_set_playQueueAnimation);
		Utils.RegisterFunc(L, -1, "stop", _s_set_stop);
		Utils.RegisterFunc(L, -1, "onAnimEvent", _s_set_onAnimEvent);
		Utils.RegisterFunc(L, -1, "onEnd", _s_set_onEnd);
		Utils.RegisterFunc(L, -1, "onEndTaskId", _s_set_onEndTaskId);
		Utils.RegisterFunc(L, -1, "setToAnimationBeginningWhenStart", _s_set_setToAnimationBeginningWhenStart);
		Utils.RegisterFunc(L, -1, "setToAnimationEndingWhenDisabled", _s_set_setToAnimationEndingWhenDisabled);
		Utils.RegisterFunc(L, -1, "enablePhaseAlignment", _s_set_enablePhaseAlignment);
		Utils.RegisterFunc(L, -1, "ignoreTimeScale", _s_set_ignoreTimeScale);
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
				LAnimation o = new LAnimation();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to LAnimation constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SampleAnimation(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			lAnimation.SampleAnimation(name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPlayTask(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string stateName = Lua.lua_tostring(L, 2);
				float speed = (float)LuaRef.lua_tonumber(L, 3);
				int value = lAnimation.AddPlayTask(stateName, speed);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string stateName2 = Lua.lua_tostring(L, 2);
				int value2 = lAnimation.AddPlayTask(stateName2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to LAnimation.AddPlayTask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopCurrent(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).StopCurrent();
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
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Stop();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TickTaskQueue(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TickTaskQueue();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnAnimationEvent(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string eventName = Lua.lua_tostring(L, 2);
			lAnimation.OnAnimationEvent(eventName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TickCustomAnimation(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TickCustomAnimation();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CustomPlay(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string clipName = Lua.lua_tostring(L, 2);
				float speed = (float)LuaRef.lua_tonumber(L, 3);
				lAnimation.CustomPlay(clipName, speed);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string clipName2 = Lua.lua_tostring(L, 2);
				lAnimation.CustomPlay(clipName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to LAnimation.CustomPlay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onAnimEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LAnimation lAnimation = (LAnimation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lAnimation.onAnimEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LAnimation lAnimation = (LAnimation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lAnimation.onEnd);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onEndTaskId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LAnimation lAnimation = (LAnimation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lAnimation.onEndTaskId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Animation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LAnimation lAnimation = (LAnimation)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, lAnimation.Animation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setToAnimationBeginningWhenStart(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lAnimation.setToAnimationBeginningWhenStart);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setToAnimationEndingWhenDisabled(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lAnimation.setToAnimationEndingWhenDisabled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enablePhaseAlignment(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lAnimation.enablePhaseAlignment);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreTimeScale(IntPtr L)
	{
		try
		{
			LAnimation lAnimation = (LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, lAnimation.ignoreTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playAnimation(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).playAnimation = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playQueueAnimation(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).playQueueAnimation = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stop(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stop = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onAnimEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LAnimation)objectTranslator.FastGetCSObj(L, 1)).onAnimEvent = (LAnimation.AnimationEventString)objectTranslator.GetObject(L, 2, typeof(LAnimation.AnimationEventString));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LAnimation)objectTranslator.FastGetCSObj(L, 1)).onEnd = (LAnimation.AnimationEventString)objectTranslator.GetObject(L, 2, typeof(LAnimation.AnimationEventString));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onEndTaskId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((LAnimation)objectTranslator.FastGetCSObj(L, 1)).onEndTaskId = (LAnimation.AnimationEventInt)objectTranslator.GetObject(L, 2, typeof(LAnimation.AnimationEventInt));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setToAnimationBeginningWhenStart(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).setToAnimationBeginningWhenStart = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setToAnimationEndingWhenDisabled(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).setToAnimationEndingWhenDisabled = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enablePhaseAlignment(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enablePhaseAlignment = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreTimeScale(IntPtr L)
	{
		try
		{
			((LAnimation)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreTimeScale = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
