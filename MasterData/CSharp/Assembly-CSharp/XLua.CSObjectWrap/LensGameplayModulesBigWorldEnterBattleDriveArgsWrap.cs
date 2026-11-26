using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEnterBattleDriveArgsWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EnterBattleDriveArgs);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 3, 3);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -2, "isDefaultTimeline", _g_get_isDefaultTimeline);
		Utils.RegisterFunc(L, -2, "timelinePos", _g_get_timelinePos);
		Utils.RegisterFunc(L, -2, "timelineRot", _g_get_timelineRot);
		Utils.RegisterFunc(L, -1, "isDefaultTimeline", _s_set_isDefaultTimeline);
		Utils.RegisterFunc(L, -1, "timelinePos", _s_set_timelinePos);
		Utils.RegisterFunc(L, -1, "timelineRot", _s_set_timelineRot);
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
				EnterBattleDriveArgs o = new EnterBattleDriveArgs();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EnterBattleDriveArgs constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((EnterBattleDriveArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isDefaultTimeline(IntPtr L)
	{
		try
		{
			EnterBattleDriveArgs enterBattleDriveArgs = (EnterBattleDriveArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, enterBattleDriveArgs.isDefaultTimeline);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelinePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EnterBattleDriveArgs enterBattleDriveArgs = (EnterBattleDriveArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, enterBattleDriveArgs.timelinePos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineRot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EnterBattleDriveArgs enterBattleDriveArgs = (EnterBattleDriveArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, enterBattleDriveArgs.timelineRot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isDefaultTimeline(IntPtr L)
	{
		try
		{
			((EnterBattleDriveArgs)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isDefaultTimeline = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelinePos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EnterBattleDriveArgs enterBattleDriveArgs = (EnterBattleDriveArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			enterBattleDriveArgs.timelinePos = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineRot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EnterBattleDriveArgs enterBattleDriveArgs = (EnterBattleDriveArgs)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			enterBattleDriveArgs.timelineRot = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
