using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCorePlayBasePlay_1_AzurGameplayGameEventEMainCityLeftHudFocusEvent_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BasePlay<EMainCityLeftHudFocusEvent>);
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
				BasePlay<EMainCityLeftHudFocusEvent> o = new BasePlay<EMainCityLeftHudFocusEvent>();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Play.BasePlay<Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BasePlay<EMainCityLeftHudFocusEvent> basePlay = (BasePlay<EMainCityLeftHudFocusEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EMainCityLeftHudFocusEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out EMainCityLeftHudFocusEvent val);
				VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				basePlay.Dispatch(val, args);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EMainCityLeftHudFocusEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out EMainCityLeftHudFocusEvent val2);
				basePlay.Dispatch(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Play.BasePlay<Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent>.Dispatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BasePlay<EMainCityLeftHudFocusEvent> basePlay = (BasePlay<EMainCityLeftHudFocusEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMainCityLeftHudFocusEvent val);
			IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener>(L, 3);
			basePlay.RegisterEvent(val, listener);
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
			BasePlay<EMainCityLeftHudFocusEvent> basePlay = (BasePlay<EMainCityLeftHudFocusEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EMainCityLeftHudFocusEvent val);
			IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EMainCityLeftHudFocusEvent>.Listener>(L, 3);
			basePlay.UnregisterEvent(val, listener);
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
			((BasePlay<EMainCityLeftHudFocusEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEvents();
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
			BasePlay<EMainCityLeftHudFocusEvent> basePlay = (BasePlay<EMainCityLeftHudFocusEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EMainCityLeftHudFocusEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out EMainCityLeftHudFocusEvent val);
				VarList args = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				basePlay.DispatchEvent(val, args);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EMainCityLeftHudFocusEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out EMainCityLeftHudFocusEvent val2);
				basePlay.DispatchEvent(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Play.BasePlay<Azur.Gameplay.GameEvent.EMainCityLeftHudFocusEvent>.DispatchEvent!");
	}
}
