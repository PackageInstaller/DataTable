using System;
using System.Reflection;
using Lens.Framework.UI.Events;
using UnityEngine;
using UnityEngine.Events;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkUIEventsUnityEventBase2Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(UnityEventBase2);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 35, 0, 0);
		Utils.RegisterFunc(L, -3, "GetDelegate", _m_GetDelegate);
		Utils.RegisterFunc(L, -3, "FindMethod", _m_FindMethod);
		Utils.RegisterFunc(L, -3, "GetPersistentEventCount", _m_GetPersistentEventCount);
		Utils.RegisterFunc(L, -3, "GetPersistentTarget", _m_GetPersistentTarget);
		Utils.RegisterFunc(L, -3, "GetPersistentMethodName", _m_GetPersistentMethodName);
		Utils.RegisterFunc(L, -3, "SetPersistentListenerState", _m_SetPersistentListenerState);
		Utils.RegisterFunc(L, -3, "AddCall", _m_AddCall);
		Utils.RegisterFunc(L, -3, "GetListenerCount", _m_GetListenerCount);
		Utils.RegisterFunc(L, -3, "RemoveAllListeners", _m_RemoveAllListeners);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "AddPersistentListener", _m_AddPersistentListener);
		Utils.RegisterFunc(L, -3, "RemovePersistentListener", _m_RemovePersistentListener);
		Utils.RegisterFunc(L, -3, "UnregisterPersistentListener", _m_UnregisterPersistentListener);
		Utils.RegisterFunc(L, -3, "AddVoidPersistentListener", _m_AddVoidPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterVoidPersistentListener", _m_RegisterVoidPersistentListener);
		Utils.RegisterFunc(L, -3, "AddIntPersistentListener", _m_AddIntPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterIntPersistentListener", _m_RegisterIntPersistentListener);
		Utils.RegisterFunc(L, -3, "AddFloatPersistentListener", _m_AddFloatPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterFloatPersistentListener", _m_RegisterFloatPersistentListener);
		Utils.RegisterFunc(L, -3, "AddBoolPersistentListener", _m_AddBoolPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterBoolPersistentListener", _m_RegisterBoolPersistentListener);
		Utils.RegisterFunc(L, -3, "AddEnumPersistentListener", _m_AddEnumPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterEnumPersistentListener", _m_RegisterEnumPersistentListener);
		Utils.RegisterFunc(L, -3, "AddStringPersistentListener", _m_AddStringPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterStringPersistentListener", _m_RegisterStringPersistentListener);
		Utils.RegisterFunc(L, -3, "AddVector2PersistentListener", _m_AddVector2PersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterVector2PersistentListener", _m_RegisterVector2PersistentListener);
		Utils.RegisterFunc(L, -3, "AddVector2IntPersistentListener", _m_AddVector2IntPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterVector2IntPersistentListener", _m_RegisterVector2IntPersistentListener);
		Utils.RegisterFunc(L, -3, "AddVector3PersistentListener", _m_AddVector3PersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterVector3PersistentListener", _m_RegisterVector3PersistentListener);
		Utils.RegisterFunc(L, -3, "AddVector3IntPersistentListener", _m_AddVector3IntPersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterVector3IntPersistentListener", _m_RegisterVector3IntPersistentListener);
		Utils.RegisterFunc(L, -3, "AddVector4PersistentListener", _m_AddVector4PersistentListener);
		Utils.RegisterFunc(L, -3, "RegisterVector4PersistentListener", _m_RegisterVector4PersistentListener);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 2, 0, 0);
		Utils.RegisterFunc(L, -4, "GetValidMethodInfo", _m_GetValidMethodInfo_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Framework.UI.Events.UnityEventBase2 does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDelegate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			object target = objectTranslator.GetObject(L, 2, typeof(object));
			MethodInfo theFunction = (MethodInfo)objectTranslator.GetObject(L, 3, typeof(MethodInfo));
			BaseInvokableCall2 o = unityEventBase.GetDelegate(target, theFunction);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindMethod(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<PersistentCall2>(L, 2))
			{
				PersistentCall2 call = (PersistentCall2)objectTranslator.GetObject(L, 2, typeof(PersistentCall2));
				MethodInfo o = unityEventBase.FindMethod(call);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<Type>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<PersistentListenerMode2>(L, 4) && objectTranslator.Assignable<Type>(L, 5))
			{
				Type listenerType = (Type)objectTranslator.GetObject(L, 2, typeof(Type));
				string name = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out PersistentListenerMode2 v);
				Type argumentType = (Type)objectTranslator.GetObject(L, 5, typeof(Type));
				MethodInfo o2 = unityEventBase.FindMethod(listenerType, name, v, argumentType);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<object>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<PersistentListenerMode2>(L, 4) && objectTranslator.Assignable<Type[]>(L, 5))
			{
				object listener = objectTranslator.GetObject(L, 2, typeof(object));
				string name2 = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out PersistentListenerMode2 v2);
				Type[] argumentTypes = (Type[])objectTranslator.GetObject(L, 5, typeof(Type[]));
				MethodInfo o3 = unityEventBase.FindMethod(listener, name2, v2, argumentTypes);
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<object>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<PersistentListenerMode2>(L, 4))
			{
				object listener2 = objectTranslator.GetObject(L, 2, typeof(object));
				string name3 = Lua.lua_tostring(L, 3);
				objectTranslator.Get(L, 4, out PersistentListenerMode2 v3);
				MethodInfo o4 = unityEventBase.FindMethod(listener2, name3, v3);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.Events.UnityEventBase2.FindMethod!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPersistentEventCount(IntPtr L)
	{
		try
		{
			int persistentEventCount = ((UnityEventBase2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPersistentEventCount();
			LuaRef.xlua_pushinteger(L, persistentEventCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPersistentTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityEngine.Object persistentTarget = unityEventBase.GetPersistentTarget(index);
			objectTranslator.Push(L, persistentTarget);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPersistentMethodName(IntPtr L)
	{
		try
		{
			UnityEventBase2 unityEventBase = (UnityEventBase2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			string persistentMethodName = unityEventBase.GetPersistentMethodName(index);
			Lua.lua_pushstring(L, persistentMethodName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPersistentListenerState(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out UnityEventCallState v);
			unityEventBase.SetPersistentListenerState(index, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCall(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			BaseInvokableCall2 call = (BaseInvokableCall2)objectTranslator.GetObject(L, 2, typeof(BaseInvokableCall2));
			unityEventBase.AddCall(call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetListenerCount(IntPtr L)
	{
		try
		{
			int listenerCount = ((UnityEventBase2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetListenerCount();
			LuaRef.xlua_pushinteger(L, listenerCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAllListeners(IntPtr L)
	{
		try
		{
			((UnityEventBase2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveAllListeners();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			string str = ((UnityEventBase2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidMethodInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<object>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type[]>(L, 3))
			{
				object obj = objectTranslator.GetObject(L, 1, typeof(object));
				string functionName = Lua.lua_tostring(L, 2);
				Type[] argumentTypes = (Type[])objectTranslator.GetObject(L, 3, typeof(Type[]));
				MethodInfo validMethodInfo = UnityEventBase2.GetValidMethodInfo(obj, functionName, argumentTypes);
				objectTranslator.Push(L, validMethodInfo);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<Type>(L, 1) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Type[]>(L, 3))
			{
				Type objectType = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
				string functionName2 = Lua.lua_tostring(L, 2);
				Type[] argumentTypes2 = (Type[])objectTranslator.GetObject(L, 3, typeof(Type[]));
				MethodInfo validMethodInfo2 = UnityEventBase2.GetValidMethodInfo(objectType, functionName2, argumentTypes2);
				objectTranslator.Push(L, validMethodInfo2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.Events.UnityEventBase2.GetValidMethodInfo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPersistentListener(IntPtr L)
	{
		try
		{
			((UnityEventBase2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).AddPersistentListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				unityEventBase.RemovePersistentListener(index);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<UnityEngine.Object>(L, 2) && objectTranslator.Assignable<MethodInfo>(L, 3))
			{
				UnityEngine.Object target = (UnityEngine.Object)objectTranslator.GetObject(L, 2, typeof(UnityEngine.Object));
				MethodInfo method = (MethodInfo)objectTranslator.GetObject(L, 3, typeof(MethodInfo));
				unityEventBase.RemovePersistentListener(target, method);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.UI.Events.UnityEventBase2.RemovePersistentListener!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterPersistentListener(IntPtr L)
	{
		try
		{
			UnityEventBase2 unityEventBase = (UnityEventBase2)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			unityEventBase.UnregisterPersistentListener(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVoidPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction call = objectTranslator.GetDelegate<UnityAction>(L, 2);
			unityEventBase.AddVoidPersistentListener(call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterVoidPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction call = objectTranslator.GetDelegate<UnityAction>(L, 3);
			unityEventBase.RegisterVoidPersistentListener(index, call);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddIntPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<int> call = objectTranslator.GetDelegate<UnityAction<int>>(L, 2);
			int argument = LuaRef.xlua_tointeger(L, 3);
			unityEventBase.AddIntPersistentListener(call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterIntPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<int> call = objectTranslator.GetDelegate<UnityAction<int>>(L, 3);
			int argument = LuaRef.xlua_tointeger(L, 4);
			unityEventBase.RegisterIntPersistentListener(index, call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddFloatPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<float> call = objectTranslator.GetDelegate<UnityAction<float>>(L, 2);
			float argument = (float)LuaRef.lua_tonumber(L, 3);
			unityEventBase.AddFloatPersistentListener(call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterFloatPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<float> call = objectTranslator.GetDelegate<UnityAction<float>>(L, 3);
			float argument = (float)LuaRef.lua_tonumber(L, 4);
			unityEventBase.RegisterFloatPersistentListener(index, call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddBoolPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<bool> call = objectTranslator.GetDelegate<UnityAction<bool>>(L, 2);
			bool argument = LuaRef.lua_toboolean(L, 3);
			unityEventBase.AddBoolPersistentListener(call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterBoolPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<bool> call = objectTranslator.GetDelegate<UnityAction<bool>>(L, 3);
			bool argument = LuaRef.lua_toboolean(L, 4);
			unityEventBase.RegisterBoolPersistentListener(index, call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEnumPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<Enum> call = objectTranslator.GetDelegate<UnityAction<Enum>>(L, 2);
			Enum argument = (Enum)objectTranslator.GetObject(L, 3, typeof(Enum));
			unityEventBase.AddEnumPersistentListener(call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterEnumPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Enum> call = objectTranslator.GetDelegate<UnityAction<Enum>>(L, 3);
			Enum argument = (Enum)objectTranslator.GetObject(L, 4, typeof(Enum));
			unityEventBase.RegisterEnumPersistentListener(index, call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddStringPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<string> call = objectTranslator.GetDelegate<UnityAction<string>>(L, 2);
			string argument = Lua.lua_tostring(L, 3);
			unityEventBase.AddStringPersistentListener(call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterStringPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<string> call = objectTranslator.GetDelegate<UnityAction<string>>(L, 3);
			string argument = Lua.lua_tostring(L, 4);
			unityEventBase.RegisterStringPersistentListener(index, call, argument);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVector2PersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<Vector2> call = objectTranslator.GetDelegate<UnityAction<Vector2>>(L, 2);
			objectTranslator.Get(L, 3, out Vector2 val);
			unityEventBase.AddVector2PersistentListener(call, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterVector2PersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Vector2> call = objectTranslator.GetDelegate<UnityAction<Vector2>>(L, 3);
			objectTranslator.Get(L, 4, out Vector2 val);
			unityEventBase.RegisterVector2PersistentListener(index, call, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVector2IntPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<Vector2Int> call = objectTranslator.GetDelegate<UnityAction<Vector2Int>>(L, 2);
			objectTranslator.Get(L, 3, out Vector2Int v);
			unityEventBase.AddVector2IntPersistentListener(call, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterVector2IntPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Vector2Int> call = objectTranslator.GetDelegate<UnityAction<Vector2Int>>(L, 3);
			objectTranslator.Get(L, 4, out Vector2Int v);
			unityEventBase.RegisterVector2IntPersistentListener(index, call, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVector3PersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<Vector3> call = objectTranslator.GetDelegate<UnityAction<Vector3>>(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			unityEventBase.AddVector3PersistentListener(call, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterVector3PersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Vector3> call = objectTranslator.GetDelegate<UnityAction<Vector3>>(L, 3);
			objectTranslator.Get(L, 4, out Vector3 val);
			unityEventBase.RegisterVector3PersistentListener(index, call, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVector3IntPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<Vector3Int> call = objectTranslator.GetDelegate<UnityAction<Vector3Int>>(L, 2);
			objectTranslator.Get(L, 3, out Vector3Int v);
			unityEventBase.AddVector3IntPersistentListener(call, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterVector3IntPersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Vector3Int> call = objectTranslator.GetDelegate<UnityAction<Vector3Int>>(L, 3);
			objectTranslator.Get(L, 4, out Vector3Int v);
			unityEventBase.RegisterVector3IntPersistentListener(index, call, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddVector4PersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			UnityAction<Vector4> call = objectTranslator.GetDelegate<UnityAction<Vector4>>(L, 2);
			objectTranslator.Get(L, 3, out Vector4 val);
			unityEventBase.AddVector4PersistentListener(call, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterVector4PersistentListener(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			UnityEventBase2 unityEventBase = (UnityEventBase2)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			UnityAction<Vector4> call = objectTranslator.GetDelegate<UnityAction<Vector4>>(L, 3);
			objectTranslator.Get(L, 4, out Vector4 val);
			unityEventBase.RegisterVector4PersistentListener(index, call, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
