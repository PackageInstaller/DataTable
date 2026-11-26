using System;
using System.Collections.Generic;
using Azur.Gameplay.Task;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemCollectionsGenericKeyValuePair_2_SystemInt32SystemCollectionsGenericList_1_AzurGameplayTaskTraceInfoBase__Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(KeyValuePair<int, List<TraceInfoBase>>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 2, 0);
		Utils.RegisterFunc(L, -3, "ToString", _m_ToString);
		Utils.RegisterFunc(L, -3, "Deconstruct", _m_Deconstruct);
		Utils.RegisterFunc(L, -2, "Key", _g_get_Key);
		Utils.RegisterFunc(L, -2, "Value", _g_get_Value);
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
			if (LuaRef.lua_gettop(L) == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<List<TraceInfoBase>>(L, 3))
			{
				int key = LuaRef.xlua_tointeger(L, 2);
				List<TraceInfoBase> value = (List<TraceInfoBase>)objectTranslator.GetObject(L, 3, typeof(List<TraceInfoBase>));
				KeyValuePair<int, List<TraceInfoBase>> keyValuePair = new KeyValuePair<int, List<TraceInfoBase>>(key, value);
				objectTranslator.Push(L, keyValuePair);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 1)
			{
				objectTranslator.Push(L, default(KeyValuePair<int, List<TraceInfoBase>>));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.KeyValuePair<int, System.Collections.Generic.List<Azur.Gameplay.Task.TraceInfoBase>> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToString(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out KeyValuePair<int, List<TraceInfoBase>> v);
			string str = v.ToString();
			Lua.lua_pushstring(L, str);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Deconstruct(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out KeyValuePair<int, List<TraceInfoBase>> v);
			v.Deconstruct(out var key, out var value);
			LuaRef.xlua_pushinteger(L, key);
			objectTranslator.Push(L, value);
			objectTranslator.Update(L, 1, v);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Key(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out KeyValuePair<int, List<TraceInfoBase>> v);
			LuaRef.xlua_pushinteger(L, v.Key);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Value(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out KeyValuePair<int, List<TraceInfoBase>> v);
			objectTranslator.Push(L, v.Value);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}
}
