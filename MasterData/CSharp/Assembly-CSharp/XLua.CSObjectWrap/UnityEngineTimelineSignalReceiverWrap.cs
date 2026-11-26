using System;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class UnityEngineTimelineSignalReceiverWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(SignalReceiver);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 0, 0);
		Utils.RegisterFunc(L, -3, "OnNotify", _m_OnNotify);
		Utils.RegisterFunc(L, -3, "AddReaction", _m_AddReaction);
		Utils.RegisterFunc(L, -3, "AddEmptyReaction", _m_AddEmptyReaction);
		Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
		Utils.RegisterFunc(L, -3, "GetRegisteredSignals", _m_GetRegisteredSignals);
		Utils.RegisterFunc(L, -3, "GetReaction", _m_GetReaction);
		Utils.RegisterFunc(L, -3, "Count", _m_Count);
		Utils.RegisterFunc(L, -3, "ChangeSignalAtIndex", _m_ChangeSignalAtIndex);
		Utils.RegisterFunc(L, -3, "RemoveAtIndex", _m_RemoveAtIndex);
		Utils.RegisterFunc(L, -3, "ChangeReactionAtIndex", _m_ChangeReactionAtIndex);
		Utils.RegisterFunc(L, -3, "GetReactionAtIndex", _m_GetReactionAtIndex);
		Utils.RegisterFunc(L, -3, "GetSignalAssetAtIndex", _m_GetSignalAssetAtIndex);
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
				SignalReceiver o = new SignalReceiver();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to UnityEngine.Timeline.SignalReceiver constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnNotify(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Playable v);
			INotification notification = (INotification)objectTranslator.GetObject(L, 3, typeof(INotification));
			object context = objectTranslator.GetObject(L, 4, typeof(object));
			signalReceiver.OnNotify(v, notification, context);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddReaction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			SignalAsset asset = (SignalAsset)objectTranslator.GetObject(L, 2, typeof(SignalAsset));
			UnityEvent reaction = (UnityEvent)objectTranslator.GetObject(L, 3, typeof(UnityEvent));
			signalReceiver.AddReaction(asset, reaction);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEmptyReaction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			UnityEvent reaction = (UnityEvent)objectTranslator.GetObject(L, 2, typeof(UnityEvent));
			int value = signalReceiver.AddEmptyReaction(reaction);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			SignalAsset asset = (SignalAsset)objectTranslator.GetObject(L, 2, typeof(SignalAsset));
			signalReceiver.Remove(asset);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRegisteredSignals(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			IEnumerable<SignalAsset> registeredSignals = ((SignalReceiver)objectTranslator.FastGetCSObj(L, 1)).GetRegisteredSignals();
			objectTranslator.PushAny(L, registeredSignals);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReaction(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			SignalAsset key = (SignalAsset)objectTranslator.GetObject(L, 2, typeof(SignalAsset));
			UnityEvent reaction = signalReceiver.GetReaction(key);
			objectTranslator.Push(L, reaction);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Count(IntPtr L)
	{
		try
		{
			int value = ((SignalReceiver)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Count();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeSignalAtIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			SignalAsset newKey = (SignalAsset)objectTranslator.GetObject(L, 3, typeof(SignalAsset));
			signalReceiver.ChangeSignalAtIndex(idx, newKey);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAtIndex(IntPtr L)
	{
		try
		{
			SignalReceiver signalReceiver = (SignalReceiver)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			signalReceiver.RemoveAtIndex(idx);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeReactionAtIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			UnityEvent reaction = (UnityEvent)objectTranslator.GetObject(L, 3, typeof(UnityEvent));
			signalReceiver.ChangeReactionAtIndex(idx, reaction);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReactionAtIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			UnityEvent reactionAtIndex = signalReceiver.GetReactionAtIndex(idx);
			objectTranslator.Push(L, reactionAtIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSignalAssetAtIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			SignalReceiver signalReceiver = (SignalReceiver)objectTranslator.FastGetCSObj(L, 1);
			int idx = LuaRef.xlua_tointeger(L, 2);
			SignalAsset signalAssetAtIndex = signalReceiver.GetSignalAssetAtIndex(idx);
			objectTranslator.Push(L, signalAssetAtIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
