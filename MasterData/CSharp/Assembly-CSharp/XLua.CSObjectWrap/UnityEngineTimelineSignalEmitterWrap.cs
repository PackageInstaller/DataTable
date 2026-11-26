using System;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTimelineSignalEmitterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SignalEmitter);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 3, 3);
		Utils.RegisterFunc(L, -2, "retroactive", _g_get_retroactive);
		Utils.RegisterFunc(L, -2, "emitOnce", _g_get_emitOnce);
		Utils.RegisterFunc(L, -2, "asset", _g_get_asset);
		Utils.RegisterFunc(L, -1, "retroactive", _s_set_retroactive);
		Utils.RegisterFunc(L, -1, "emitOnce", _s_set_emitOnce);
		Utils.RegisterFunc(L, -1, "asset", _s_set_asset);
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
				SignalEmitter o = new SignalEmitter();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Timeline.SignalEmitter constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_retroactive(IntPtr L)
	{
		try
		{
			SignalEmitter signalEmitter = (SignalEmitter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, signalEmitter.retroactive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_emitOnce(IntPtr L)
	{
		try
		{
			SignalEmitter signalEmitter = (SignalEmitter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, signalEmitter.emitOnce);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_asset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalEmitter signalEmitter = (SignalEmitter)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, signalEmitter.asset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_retroactive(IntPtr L)
	{
		try
		{
			((SignalEmitter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).retroactive = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_emitOnce(IntPtr L)
	{
		try
		{
			((SignalEmitter)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).emitOnce = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_asset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((SignalEmitter)objectTranslator.FastGetCSObj(L, 1)).asset = (SignalAsset)objectTranslator.GetObject(L, 2, typeof(SignalAsset));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
