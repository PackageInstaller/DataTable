using System;
using System.Collections.Generic;
using Lens.Framework.Animancer;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkAnimancerAnimancerEventSequenceWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(AnimancerEvent.Sequence);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 19, 8, 2);
		Utils.RegisterFunc(L, -3, "GetName", _m_GetName);
		Utils.RegisterFunc(L, -3, "SetName", _m_SetName);
		Utils.RegisterFunc(L, -3, "IndexOf", _m_IndexOf);
		Utils.RegisterFunc(L, -3, "IndexOfRequired", _m_IndexOfRequired);
		Utils.RegisterFunc(L, -3, "get_Item", _m_get_Item);
		Utils.RegisterFunc(L, -3, "AssertNormalizedTimes", _m_AssertNormalizedTimes);
		Utils.RegisterFunc(L, -3, "DeepToString", _m_DeepToString);
		Utils.RegisterFunc(L, -3, "GetEnumerator", _m_GetEnumerator);
		Utils.RegisterFunc(L, -3, "Add", _m_Add);
		Utils.RegisterFunc(L, -3, "AddRange", _m_AddRange);
		Utils.RegisterFunc(L, -3, "AppendCallback", _m_AppendCallback);
		Utils.RegisterFunc(L, -3, "AddCallback", _m_AddCallback);
		Utils.RegisterFunc(L, -3, "RemoveCallback", _m_RemoveCallback);
		Utils.RegisterFunc(L, -3, "SetCallback", _m_SetCallback);
		Utils.RegisterFunc(L, -3, "SetNormalizedTime", _m_SetNormalizedTime);
		Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "CopyFrom", _m_CopyFrom);
		Utils.RegisterFunc(L, -3, "CopyTo", _m_CopyTo);
		Utils.RegisterFunc(L, -2, "Count", _g_get_Count);
		Utils.RegisterFunc(L, -2, "IsEmpty", _g_get_IsEmpty);
		Utils.RegisterFunc(L, -2, "Capacity", _g_get_Capacity);
		Utils.RegisterFunc(L, -2, "Version", _g_get_Version);
		Utils.RegisterFunc(L, -2, "OnEnd", _g_get_OnEnd);
		Utils.RegisterFunc(L, -2, "NormalizedEndTime", _g_get_NormalizedEndTime);
		Utils.RegisterFunc(L, -2, "Names", _g_get_Names);
		Utils.RegisterFunc(L, -2, "endEvent", _g_get_endEvent);
		Utils.RegisterFunc(L, -1, "Capacity", _s_set_Capacity);
		Utils.RegisterFunc(L, -1, "endEvent", _s_set_endEvent);
		Utils.EndObjectRegister(typeFromHandle, L, translator, __CSIndexer, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "GetDefaultNormalizedStartTime", _m_GetDefaultNormalizedStartTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDefaultNormalizedEndTime", _m_GetDefaultNormalizedEndTime_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "DefaultCapacity", 8);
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
				AnimancerEvent.Sequence o = new AnimancerEvent.Sequence();
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				AnimancerEvent.Sequence o2 = new AnimancerEvent.Sequence(LuaRef.xlua_tointeger(L, 2));
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<AnimancerEvent.Sequence>(L, 2))
			{
				AnimancerEvent.Sequence o3 = new AnimancerEvent.Sequence((AnimancerEvent.Sequence)objectTranslator.GetObject(L, 2, typeof(AnimancerEvent.Sequence)));
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int __CSIndexer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<AnimancerEvent.Sequence>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
				int index = LuaRef.xlua_tointeger(L, 2);
				LuaRef.lua_pushboolean(L, value: true);
				objectTranslator.Push(L, sequence.get_Item(index));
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
	private static int _m_GetDefaultNormalizedStartTime_xlua_st_(IntPtr L)
	{
		try
		{
			float defaultNormalizedStartTime = AnimancerEvent.Sequence.GetDefaultNormalizedStartTime((float)LuaRef.lua_tonumber(L, 1));
			LuaRef.lua_pushnumber(L, defaultNormalizedStartTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultNormalizedEndTime_xlua_st_(IntPtr L)
	{
		try
		{
			float defaultNormalizedEndTime = AnimancerEvent.Sequence.GetDefaultNormalizedEndTime((float)LuaRef.lua_tonumber(L, 1));
			LuaRef.lua_pushnumber(L, defaultNormalizedEndTime);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetName(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			string name = sequence.GetName(index);
			Lua.lua_pushstring(L, name);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetName(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			string name = Lua.lua_tostring(L, 3);
			sequence.SetName(index, name);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IndexOf(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<AnimancerEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out AnimancerEvent v);
				int value = sequence.IndexOf(v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				int startIndex = LuaRef.xlua_tointeger(L, 3);
				int value2 = sequence.IndexOf(name, startIndex);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 2);
				int value3 = sequence.IndexOf(name2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<AnimancerEvent>(L, 3))
			{
				int indexHint = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out AnimancerEvent v2);
				int value4 = sequence.IndexOf(indexHint, v2);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.IndexOf!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IndexOfRequired(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<AnimancerEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out AnimancerEvent v);
				int value = sequence.IndexOfRequired(v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				int startIndex = LuaRef.xlua_tointeger(L, 3);
				int value2 = sequence.IndexOfRequired(name, startIndex);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name2 = Lua.lua_tostring(L, 2);
				int value3 = sequence.IndexOfRequired(name2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<AnimancerEvent>(L, 3))
			{
				int indexHint = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out AnimancerEvent v2);
				int value4 = sequence.IndexOfRequired(indexHint, v2);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.IndexOfRequired!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_get_Item(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			string name = Lua.lua_tostring(L, 2);
			objectTranslator.Push(L, sequence.get_Item(name));
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AssertNormalizedTimes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			_ = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<AnimancerState>(L, 2))
			{
				_ = (AnimancerState)objectTranslator.GetObject(L, 2, typeof(AnimancerState));
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<AnimancerState>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				_ = (AnimancerState)objectTranslator.GetObject(L, 2, typeof(AnimancerState));
				LuaRef.lua_toboolean(L, 3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.AssertNormalizedTimes!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeepToString(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool multiLine = LuaRef.lua_toboolean(L, 2);
				string str = sequence.DeepToString(multiLine);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 1)
			{
				string str2 = sequence.DeepToString();
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.DeepToString!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEnumerator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FastEnumerator<AnimancerEvent> enumerator = ((AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
			objectTranslator.Push(L, enumerator);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Add(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<AnimancerEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out AnimancerEvent v);
				int value = sequence.Add(v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				float normalizedTime = (float)LuaRef.lua_tonumber(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				int value2 = sequence.Add(normalizedTime, callback);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<AnimancerEvent>(L, 3))
			{
				int indexHint = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out AnimancerEvent v2);
				int value3 = sequence.Add(indexHint, v2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Action>(L, 4))
			{
				int indexHint2 = LuaRef.xlua_tointeger(L, 2);
				float normalizedTime2 = (float)LuaRef.lua_tonumber(L, 3);
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 4);
				int value4 = sequence.Add(indexHint2, normalizedTime2, callback2);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.Add!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddRange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			IEnumerable<AnimancerEvent> enumerable = (IEnumerable<AnimancerEvent>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<AnimancerEvent>));
			sequence.AddRange(enumerable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AppendCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			Action action = objectTranslator.GetDelegate<Action>(L, 2);
			sequence.AppendCallback(action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				sequence.AddCallback(index, callback);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 3);
				sequence.AddCallback(name, callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.AddCallback!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				sequence.RemoveCallback(index, callback);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 3);
				sequence.RemoveCallback(name, callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.RemoveCallback!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCallback(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action>(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				Action callback = objectTranslator.GetDelegate<Action>(L, 3);
				sequence.SetCallback(index, callback);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action>(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				Action callback2 = objectTranslator.GetDelegate<Action>(L, 3);
				sequence.SetCallback(name, callback2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.SetCallback!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetNormalizedTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				float normalizedTime = (float)LuaRef.lua_tonumber(L, 3);
				int value = sequence.SetNormalizedTime(index, normalizedTime);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string name = Lua.lua_tostring(L, 2);
				float normalizedTime2 = (float)LuaRef.lua_tonumber(L, 3);
				int value2 = sequence.SetNormalizedTime(name, normalizedTime2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<AnimancerEvent>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out AnimancerEvent v);
				float normalizedTime3 = (float)LuaRef.lua_tonumber(L, 3);
				int value3 = sequence.SetNormalizedTime(v, normalizedTime3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.SetNormalizedTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				sequence.Remove(index);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string name = Lua.lua_tostring(L, 2);
				bool value = sequence.Remove(name);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<AnimancerEvent>(L, 2))
			{
				objectTranslator.Get(L, 2, out AnimancerEvent v);
				bool value2 = sequence.Remove(v);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Animancer.AnimancerEvent.Sequence.Remove!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyFrom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			AnimancerEvent.Sequence source = (AnimancerEvent.Sequence)objectTranslator.GetObject(L, 2, typeof(AnimancerEvent.Sequence));
			sequence.CopyFrom(source);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyTo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			AnimancerEvent[] array = (AnimancerEvent[])objectTranslator.GetObject(L, 2, typeof(AnimancerEvent[]));
			int index = LuaRef.xlua_tointeger(L, 3);
			sequence.CopyTo(array, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Count(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, sequence.Count);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsEmpty(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, sequence.IsEmpty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Capacity(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, sequence.Capacity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Version(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, sequence.Version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnEnd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sequence.OnEnd);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_NormalizedEndTime(IntPtr L)
	{
		try
		{
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, sequence.NormalizedEndTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Names(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sequence.Names);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_endEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, sequence.endEvent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_Capacity(IntPtr L)
	{
		try
		{
			((AnimancerEvent.Sequence)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Capacity = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_endEvent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AnimancerEvent.Sequence sequence = (AnimancerEvent.Sequence)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out AnimancerEvent v);
			sequence.endEvent = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
