using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Azur.Gameplay.Task;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemCollectionsGenericDictionary_2_SystemInt32SystemCollectionsGenericList_1_AzurGameplayTaskTraceInfoBase__Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Dictionary<int, List<TraceInfoBase>>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 11, 4, 0);
		Utils.RegisterFunc(L, -3, "Add", _m_Add);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "ContainsKey", _m_ContainsKey);
		Utils.RegisterFunc(L, -3, "ContainsValue", _m_ContainsValue);
		Utils.RegisterFunc(L, -3, "GetEnumerator", _m_GetEnumerator);
		Utils.RegisterFunc(L, -3, "GetObjectData", _m_GetObjectData);
		Utils.RegisterFunc(L, -3, "OnDeserialization", _m_OnDeserialization);
		Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
		Utils.RegisterFunc(L, -3, "TryGetValue", _m_TryGetValue);
		Utils.RegisterFunc(L, -3, "EnsureCapacity", _m_EnsureCapacity);
		Utils.RegisterFunc(L, -3, "TrimExcess", _m_TrimExcess);
		Utils.RegisterFunc(L, -2, "Comparer", _g_get_Comparer);
		Utils.RegisterFunc(L, -2, "Count", _g_get_Count);
		Utils.RegisterFunc(L, -2, "Keys", _g_get_Keys);
		Utils.RegisterFunc(L, -2, "Values", _g_get_Values);
		Utils.EndObjectRegister(typeFromHandle, L, translator, __CSIndexer, __NewIndexer, null, null, null);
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
				Dictionary<int, List<TraceInfoBase>> o = new Dictionary<int, List<TraceInfoBase>>();
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				Dictionary<int, List<TraceInfoBase>> o2 = new Dictionary<int, List<TraceInfoBase>>(LuaRef.xlua_tointeger(L, 2));
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<IEqualityComparer<int>>(L, 2))
			{
				Dictionary<int, List<TraceInfoBase>> o3 = new Dictionary<int, List<TraceInfoBase>>((IEqualityComparer<int>)objectTranslator.GetObject(L, 2, typeof(IEqualityComparer<int>)));
				objectTranslator.Push(L, o3);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<IEqualityComparer<int>>(L, 3))
			{
				int capacity = LuaRef.xlua_tointeger(L, 2);
				IEqualityComparer<int> comparer = (IEqualityComparer<int>)objectTranslator.GetObject(L, 3, typeof(IEqualityComparer<int>));
				Dictionary<int, List<TraceInfoBase>> o4 = new Dictionary<int, List<TraceInfoBase>>(capacity, comparer);
				objectTranslator.Push(L, o4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<Azur.Gameplay.Task.TraceInfoBase>> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int __CSIndexer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<Dictionary<int, List<TraceInfoBase>>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
				int key = LuaRef.xlua_tointeger(L, 2);
				LuaRef.lua_pushboolean(L, value: true);
				objectTranslator.Push(L, dictionary.get_Item(key));
				return 2;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		LuaRef.lua_pushboolean(L, value: false);
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int __NewIndexer(IntPtr L)
	{
		ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
		try
		{
			if (objectTranslator.Assignable<Dictionary<int, List<TraceInfoBase>>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<TraceInfoBase>>(L, 3))
			{
				Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
				int key = LuaRef.xlua_tointeger(L, 2);
				dictionary.set_Item(key, (List<TraceInfoBase>)objectTranslator.GetObject(L, 3, typeof(List<TraceInfoBase>)));
				LuaRef.lua_pushboolean(L, value: true);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		LuaRef.lua_pushboolean(L, value: false);
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Add(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			List<TraceInfoBase> value = (List<TraceInfoBase>)objectTranslator.GetObject(L, 3, typeof(List<TraceInfoBase>));
			dictionary.Add(key, value);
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
			((Dictionary<int, List<TraceInfoBase>>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsKey(IntPtr L)
	{
		try
		{
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			bool value = dictionary.ContainsKey(key);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ContainsValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			List<TraceInfoBase> value = (List<TraceInfoBase>)objectTranslator.GetObject(L, 2, typeof(List<TraceInfoBase>));
			bool value2 = dictionary.ContainsValue(value);
			LuaRef.lua_pushboolean(L, value2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnumerator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>>.Enumerator enumerator = ((Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
			objectTranslator.Push(L, enumerator);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetObjectData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			SerializationInfo info = (SerializationInfo)objectTranslator.GetObject(L, 2, typeof(SerializationInfo));
			objectTranslator.Get(L, 3, out StreamingContext v);
			dictionary.GetObjectData(info, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDeserialization(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			object sender = objectTranslator.GetObject(L, 2, typeof(object));
			dictionary.OnDeserialization(sender);
			return 0;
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
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			bool value = dictionary.Remove(key);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetValue(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			int key = LuaRef.xlua_tointeger(L, 2);
			bool value = dictionary.TryGetValue(key, out var value2);
			LuaRef.lua_pushboolean(L, value);
			objectTranslator.Push(L, value2);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnsureCapacity(IntPtr L)
	{
		try
		{
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int capacity = LuaRef.xlua_tointeger(L, 2);
			int value = dictionary.EnsureCapacity(capacity);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrimExcess(IntPtr L)
	{
		try
		{
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
				dictionary.TrimExcess();
				return 0;
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
				{
					int capacity = LuaRef.xlua_tointeger(L, 2);
					dictionary.TrimExcess(capacity);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.Dictionary<int, System.Collections.Generic.List<Azur.Gameplay.Task.TraceInfoBase>>.TrimExcess!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Comparer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, dictionary.Comparer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Count(IntPtr L)
	{
		try
		{
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, dictionary.Count);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Keys(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dictionary.Keys);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Values(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, List<TraceInfoBase>> dictionary = (Dictionary<int, List<TraceInfoBase>>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, dictionary.Values);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
