using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.UI.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreEventEventAdapter_1_LensGameplayUIHomeEHomeStoreEvent_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EventAdapter<EHomeStoreEvent>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 0, 0);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Listen", _m_Listen);
		Utils.RegisterFunc(L, -3, "Cancel", _m_Cancel);
		Utils.RegisterFunc(L, -3, "Dispatch", _m_Dispatch);
		Utils.RegisterFunc(L, -3, "RegisterEvent", _m_RegisterEvent);
		Utils.RegisterFunc(L, -3, "UnregisterEvent", _m_UnregisterEvent);
		Utils.RegisterFunc(L, -3, "ClearEvents", _m_ClearEvents);
		Utils.RegisterFunc(L, -3, "DispatchEvent", _m_DispatchEvent);
		Utils.RegisterFunc(L, -3, "DispatchEventAsync", _m_DispatchEventAsync);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 1, 0);
		Utils.RegisterFunc(L, -4, "GetInstance", _m_GetInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateInstance", _m_CreateInstance_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateNew", _m_CreateNew_xlua_st_);
		Utils.RegisterFunc(L, -4, "DispatchStatic", _m_DispatchStatic_xlua_st_);
		Utils.RegisterFunc(L, -2, "instance", _g_get_instance);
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
				EventAdapter<EHomeStoreEvent> o = new EventAdapter<EHomeStoreEvent>();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.Home.EHomeStoreEvent> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> instance = EventAdapter<EHomeStoreEvent>.GetInstance();
			objectTranslator.Push(L, instance);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> o = EventAdapter<EHomeStoreEvent>.CreateInstance();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateNew_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> o = EventAdapter<EHomeStoreEvent>.CreateNew();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((EventAdapter<EHomeStoreEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((EventAdapter<EHomeStoreEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Listen(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> eventAdapter = (EventAdapter<EHomeStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EHomeStoreEvent>(L, 2) && objectTranslator.Assignable<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out EHomeStoreEvent v);
				IEventDispatcher<EHomeStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3);
				int pri = LuaRef.xlua_tointeger(L, 4);
				eventAdapter.Listen(v, listener, pri);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EHomeStoreEvent>(L, 2) && objectTranslator.Assignable<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3))
			{
				objectTranslator.Get(L, 2, out EHomeStoreEvent v2);
				IEventDispatcher<EHomeStoreEvent>.Listener listener2 = objectTranslator.GetDelegate<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3);
				eventAdapter.Listen(v2, listener2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.Home.EHomeStoreEvent>.Listen!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Cancel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> eventAdapter = (EventAdapter<EHomeStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeStoreEvent v);
			IEventDispatcher<EHomeStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3);
			eventAdapter.Cancel(v, listener);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispatch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> eventAdapter = (EventAdapter<EHomeStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EHomeStoreEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out EHomeStoreEvent v);
				VarList varList = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				eventAdapter.Dispatch(v, varList);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EHomeStoreEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out EHomeStoreEvent v2);
				eventAdapter.Dispatch(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.Home.EHomeStoreEvent>.Dispatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> eventAdapter = (EventAdapter<EHomeStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeStoreEvent v);
			IEventDispatcher<EHomeStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3);
			eventAdapter.RegisterEvent(v, listener);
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
			EventAdapter<EHomeStoreEvent> eventAdapter = (EventAdapter<EHomeStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeStoreEvent v);
			IEventDispatcher<EHomeStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<EHomeStoreEvent>.Listener>(L, 3);
			eventAdapter.UnregisterEvent(v, listener);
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
			((EventAdapter<EHomeStoreEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEvents();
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
			EventAdapter<EHomeStoreEvent> eventAdapter = (EventAdapter<EHomeStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EHomeStoreEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out EHomeStoreEvent v);
				VarList varList = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				eventAdapter.DispatchEvent(v, varList);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<EHomeStoreEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out EHomeStoreEvent v2);
				eventAdapter.DispatchEvent(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.Home.EHomeStoreEvent>.DispatchEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchStatic_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EHomeStoreEvent>(L, 1) && objectTranslator.Assignable<VarList>(L, 2))
			{
				objectTranslator.Get(L, 1, out EHomeStoreEvent v);
				VarList varList = (VarList)objectTranslator.GetObject(L, 2, typeof(VarList));
				EventAdapter<EHomeStoreEvent>.DispatchStatic(v, varList);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EHomeStoreEvent>(L, 1))
			{
				objectTranslator.Get(L, 1, out EHomeStoreEvent v2);
				EventAdapter<EHomeStoreEvent>.DispatchStatic(v2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.Home.EHomeStoreEvent>.DispatchStatic!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEventAsync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<EHomeStoreEvent> eventAdapter = (EventAdapter<EHomeStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EHomeStoreEvent v);
			UniTaskVoid uniTaskVoid = eventAdapter.DispatchEventAsync(v);
			objectTranslator.Push(L, uniTaskVoid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_instance(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EventAdapter<EHomeStoreEvent>.instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
