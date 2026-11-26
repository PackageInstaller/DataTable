using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCorePlayBasePlay_1_AzurGameplayGameEventEChallengeEvent_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BasePlay<EChallengeEvent>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 5, 0, 0);
		Utils.RegisterFunc(L, -3, "Dispatch", _m_Dispatch);
		Utils.RegisterFunc(L, -3, "RegisterEvent", _m_RegisterEvent);
		Utils.RegisterFunc(L, -3, "UnregisterEvent", _m_UnregisterEvent);
		Utils.RegisterFunc(L, -3, "ClearEvents", _m_ClearEvents);
		Utils.RegisterFunc(L, -3, "DispatchEvent", _m_DispatchEvent);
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
				BasePlay<EChallengeEvent> o = new BasePlay<EChallengeEvent>();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Play.BasePlay<Azur.Gameplay.GameEvent.EChallengeEvent> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BasePlay<EChallengeEvent> basePlay = (BasePlay<EChallengeEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EChallengeEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out EChallengeEvent v);
				VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				basePlay.Dispatch(v, args);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EChallengeEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out EChallengeEvent v2);
				basePlay.Dispatch(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Play.BasePlay<Azur.Gameplay.GameEvent.EChallengeEvent>.Dispatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BasePlay<EChallengeEvent> basePlay = (BasePlay<EChallengeEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EChallengeEvent v);
			IEventDispatcher<EChallengeEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EChallengeEvent>.Listener>(L, 3);
			basePlay.RegisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BasePlay<EChallengeEvent> basePlay = (BasePlay<EChallengeEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EChallengeEvent v);
			IEventDispatcher<EChallengeEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EChallengeEvent>.Listener>(L, 3);
			basePlay.UnregisterEvent(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearEvents(IntPtr L)
	{
		try
		{
			((BasePlay<EChallengeEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEvents();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BasePlay<EChallengeEvent> basePlay = (BasePlay<EChallengeEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EChallengeEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out EChallengeEvent v);
				VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				basePlay.DispatchEvent(v, args);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EChallengeEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out EChallengeEvent v2);
				basePlay.DispatchEvent(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Play.BasePlay<Azur.Gameplay.GameEvent.EChallengeEvent>.DispatchEvent!");
	}
}
