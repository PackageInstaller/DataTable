using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayCoreEventEventAdapter_1_LensGameplayUIECollectionToolStoreEvent_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EventAdapter<ECollectionToolStoreEvent>);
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
				EventAdapter<ECollectionToolStoreEvent> o = new EventAdapter<ECollectionToolStoreEvent>();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.ECollectionToolStoreEvent> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetInstance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<ECollectionToolStoreEvent> instance = EventAdapter<ECollectionToolStoreEvent>.GetInstance();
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
			EventAdapter<ECollectionToolStoreEvent> o = EventAdapter<ECollectionToolStoreEvent>.CreateInstance();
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
			EventAdapter<ECollectionToolStoreEvent> o = EventAdapter<ECollectionToolStoreEvent>.CreateNew();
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
			((EventAdapter<ECollectionToolStoreEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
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
			((EventAdapter<ECollectionToolStoreEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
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
			EventAdapter<ECollectionToolStoreEvent> eventAdapter = (EventAdapter<ECollectionToolStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 2) && objectTranslator.Assignable<IEventDispatcher<ECollectionToolStoreEvent>.Listener>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val);
				IEventDispatcher<ECollectionToolStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<ECollectionToolStoreEvent>.Listener>(L, 3);
				int pri = LuaRef.xlua_tointeger(L, 4);
				eventAdapter.Listen(val, listener, pri);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 2) && objectTranslator.Assignable<IEventDispatcher<ECollectionToolStoreEvent>.Listener>(L, 3))
			{
				objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val2);
				IEventDispatcher<ECollectionToolStoreEvent>.Listener listener2 = objectTranslator.GetDelegate<IEventDispatcher<ECollectionToolStoreEvent>.Listener>(L, 3);
				eventAdapter.Listen(val2, listener2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.ECollectionToolStoreEvent>.Listen!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Cancel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<ECollectionToolStoreEvent> eventAdapter = (EventAdapter<ECollectionToolStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val);
			IEventDispatcher<ECollectionToolStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<ECollectionToolStoreEvent>.Listener>(L, 3);
			eventAdapter.Cancel(val, listener);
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
			EventAdapter<ECollectionToolStoreEvent> eventAdapter = (EventAdapter<ECollectionToolStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val);
				VarList varList = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				eventAdapter.Dispatch(val, varList);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val2);
				eventAdapter.Dispatch(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.ECollectionToolStoreEvent>.Dispatch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<ECollectionToolStoreEvent> eventAdapter = (EventAdapter<ECollectionToolStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val);
			IEventDispatcher<ECollectionToolStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<ECollectionToolStoreEvent>.Listener>(L, 3);
			eventAdapter.RegisterEvent(val, listener);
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
			EventAdapter<ECollectionToolStoreEvent> eventAdapter = (EventAdapter<ECollectionToolStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val);
			IEventDispatcher<ECollectionToolStoreEvent>.Listener listener = objectTranslator.GetDelegate<IEventDispatcher<ECollectionToolStoreEvent>.Listener>(L, 3);
			eventAdapter.UnregisterEvent(val, listener);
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
			((EventAdapter<ECollectionToolStoreEvent>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearEvents();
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
			EventAdapter<ECollectionToolStoreEvent> eventAdapter = (EventAdapter<ECollectionToolStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 2) && objectTranslator.Assignable<VarList>(L, 3))
			{
				objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val);
				VarList varList = (VarList)objectTranslator.GetObject(L, 3, typeof(VarList));
				eventAdapter.DispatchEvent(val, varList);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val2);
				eventAdapter.DispatchEvent(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.ECollectionToolStoreEvent>.DispatchEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchStatic_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 1) && objectTranslator.Assignable<VarList>(L, 2))
			{
				objectTranslator.Get(L, 1, out ECollectionToolStoreEvent val);
				VarList varList = (VarList)objectTranslator.GetObject(L, 2, typeof(VarList));
				EventAdapter<ECollectionToolStoreEvent>.DispatchStatic(val, varList);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<ECollectionToolStoreEvent>(L, 1))
			{
				objectTranslator.Get(L, 1, out ECollectionToolStoreEvent val2);
				EventAdapter<ECollectionToolStoreEvent>.DispatchStatic(val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Core.Event.EventAdapter<Lens.Gameplay.UI.ECollectionToolStoreEvent>.DispatchStatic!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchEventAsync(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EventAdapter<ECollectionToolStoreEvent> eventAdapter = (EventAdapter<ECollectionToolStoreEvent>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECollectionToolStoreEvent val);
			UniTaskVoid uniTaskVoid = eventAdapter.DispatchEventAsync(val);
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
			ObjectTranslatorPool.Instance.Find(L).Push(L, EventAdapter<ECollectionToolStoreEvent>.instance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
