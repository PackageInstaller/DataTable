using System;
using System.Collections.Generic;
using Azur.Gameplay.Task;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTaskTraceEffectManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TraceEffectManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 1, 2, 2);
		Utils.RegisterFunc(L, -3, "GenerateStaticTrace", _m_GenerateStaticTrace);
		Utils.RegisterFunc(L, -2, "settings", _g_get_settings);
		Utils.RegisterFunc(L, -2, "ignoreTaskGuideSettings", _g_get_ignoreTaskGuideSettings);
		Utils.RegisterFunc(L, -1, "settings", _s_set_settings);
		Utils.RegisterFunc(L, -1, "ignoreTaskGuideSettings", _s_set_ignoreTaskGuideSettings);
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
				TraceEffectManager o = new TraceEffectManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Task.TraceEffectManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GenerateStaticTrace(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceEffectManager traceEffectManager = (TraceEffectManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			Transform parent = (Transform)objectTranslator.GetObject(L, 4, typeof(Transform));
			Action<List<Transform>> callback = objectTranslator.GetDelegate<Action<List<Transform>>>(L, 5);
			traceEffectManager.GenerateStaticTrace(val, val2, parent, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_settings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceEffectManager traceEffectManager = (TraceEffectManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, traceEffectManager.settings);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreTaskGuideSettings(IntPtr L)
	{
		try
		{
			TraceEffectManager traceEffectManager = (TraceEffectManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, traceEffectManager.ignoreTaskGuideSettings);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_settings(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TraceEffectManager traceEffectManager = (TraceEffectManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ETraceEffectSettings v);
			traceEffectManager.settings = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreTaskGuideSettings(IntPtr L)
	{
		try
		{
			((TraceEffectManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ignoreTaskGuideSettings = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
