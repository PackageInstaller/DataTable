using System;
using System.Reflection;
using Lens.Framework.UI.Events;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIEventsUnityEvent2Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UnityEvent2);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 6, 0, 0);
		Utils.RegisterFunc(L, -3, "AddListener", _m_AddListener);
		Utils.RegisterFunc(L, -3, "RemoveListener", _m_RemoveListener);
		Utils.RegisterFunc(L, -3, "GetDelegate", _m_GetDelegate);
		Utils.RegisterFunc(L, -3, "Invoke", _m_Invoke);
		Utils.RegisterFunc(L, -3, "AddPersistentListener", _m_AddPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterPersistentListener", _m_RegisterPersistentListener);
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
				UnityEvent2 o = new UnityEvent2();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.Events.UnityEvent2 constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEvent2 unityEvent = (UnityEvent2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction call = objectTranslator.GetDelegate<UnityAction>(L, 2);
			unityEvent.AddListener(call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEvent2 unityEvent = (UnityEvent2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction call = objectTranslator.GetDelegate<UnityAction>(L, 2);
			unityEvent.RemoveListener(call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEvent2 unityEvent = (UnityEvent2)objectTranslator.FastGetCSObj(L, 1);
			object target = objectTranslator.GetObject(L, 2, typeof(object));
			MethodInfo theFunction = (MethodInfo)objectTranslator.GetObject(L, 3, typeof(MethodInfo));
			BaseInvokableCall2 o = unityEvent.GetDelegate(target, theFunction);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Invoke(IntPtr L)
	{
		try
		{
			((UnityEvent2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Invoke();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEvent2 unityEvent = (UnityEvent2)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<UnityAction>(L, 2))
			{
				UnityAction call = objectTranslator.GetDelegate<UnityAction>(L, 2);
				unityEvent.AddPersistentListener(call);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<UnityAction>(L, 2) && objectTranslator.Assignable<UnityEventCallState>(L, 3))
			{
				UnityAction call2 = objectTranslator.GetDelegate<UnityAction>(L, 2);
				objectTranslator.Get(L, 3, out UnityEventCallState v);
				unityEvent.AddPersistentListener(call2, v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.Events.UnityEvent2.AddPersistentListener!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEvent2 unityEvent = (UnityEvent2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction call = objectTranslator.GetDelegate<UnityAction>(L, 3);
			unityEvent.RegisterPersistentListener(index, call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
