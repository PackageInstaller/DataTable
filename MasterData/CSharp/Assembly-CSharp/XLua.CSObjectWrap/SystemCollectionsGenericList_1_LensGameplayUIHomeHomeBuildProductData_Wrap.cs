using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Lens.Gameplay.UI.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemCollectionsGenericList_1_LensGameplayUIHomeHomeBuildProductData_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(List<HomeBuildProductData>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 29, 2, 1);
		Utils.RegisterFunc(L, -3, "Add", _m_Add);
		Utils.RegisterFunc(L, -3, "AddRange", _m_AddRange);
		Utils.RegisterFunc(L, -3, "AsReadOnly", _m_AsReadOnly);
		Utils.RegisterFunc(L, -3, "BinarySearch", _m_BinarySearch);
		Utils.RegisterFunc(L, -3, "Clear", _m_Clear);
		Utils.RegisterFunc(L, -3, "Contains", _m_Contains);
		Utils.RegisterFunc(L, -3, "CopyTo", _m_CopyTo);
		Utils.RegisterFunc(L, -3, "Exists", _m_Exists);
		Utils.RegisterFunc(L, -3, "Find", _m_Find);
		Utils.RegisterFunc(L, -3, "FindAll", _m_FindAll);
		Utils.RegisterFunc(L, -3, "FindIndex", _m_FindIndex);
		Utils.RegisterFunc(L, -3, "FindLast", _m_FindLast);
		Utils.RegisterFunc(L, -3, "FindLastIndex", _m_FindLastIndex);
		Utils.RegisterFunc(L, -3, "ForEach", _m_ForEach);
		Utils.RegisterFunc(L, -3, "GetEnumerator", _m_GetEnumerator);
		Utils.RegisterFunc(L, -3, "GetRange", _m_GetRange);
		Utils.RegisterFunc(L, -3, "IndexOf", _m_IndexOf);
		Utils.RegisterFunc(L, -3, "Insert", _m_Insert);
		Utils.RegisterFunc(L, -3, "InsertRange", _m_InsertRange);
		Utils.RegisterFunc(L, -3, "LastIndexOf", _m_LastIndexOf);
		Utils.RegisterFunc(L, -3, "Remove", _m_Remove);
		Utils.RegisterFunc(L, -3, "RemoveAll", _m_RemoveAll);
		Utils.RegisterFunc(L, -3, "RemoveAt", _m_RemoveAt);
		Utils.RegisterFunc(L, -3, "RemoveRange", _m_RemoveRange);
		Utils.RegisterFunc(L, -3, "Reverse", _m_Reverse);
		Utils.RegisterFunc(L, -3, "Sort", _m_Sort);
		Utils.RegisterFunc(L, -3, "ToArray", _m_ToArray);
		Utils.RegisterFunc(L, -3, "TrimExcess", _m_TrimExcess);
		Utils.RegisterFunc(L, -3, "TrueForAll", _m_TrueForAll);
		Utils.RegisterFunc(L, -2, "Capacity", _g_get_Capacity);
		Utils.RegisterFunc(L, -2, "Count", _g_get_Count);
		Utils.RegisterFunc(L, -1, "Capacity", _s_set_Capacity);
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
				List<HomeBuildProductData> o = new List<HomeBuildProductData>();
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				List<HomeBuildProductData> o2 = new List<HomeBuildProductData>(LuaRef.xlua_tointeger(L, 2));
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<IEnumerable<HomeBuildProductData>>(L, 2))
			{
				List<HomeBuildProductData> o3 = new List<HomeBuildProductData>((IEnumerable<HomeBuildProductData>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<HomeBuildProductData>)));
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int __CSIndexer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<List<HomeBuildProductData>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
				int index = LuaRef.xlua_tointeger(L, 2);
				LuaRef.lua_pushboolean(L, value: true);
				objectTranslator.Push(L, list.get_Item(index));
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
			if (objectTranslator.Assignable<List<HomeBuildProductData>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<HomeBuildProductData>(L, 3))
			{
				List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
				int index = LuaRef.xlua_tointeger(L, 2);
				list.set_Item(index, (HomeBuildProductData)objectTranslator.GetObject(L, 3, typeof(HomeBuildProductData)));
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
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			HomeBuildProductData item = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
			list.Add(item);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddRange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			IEnumerable<HomeBuildProductData> collection = (IEnumerable<HomeBuildProductData>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<HomeBuildProductData>));
			list.AddRange(collection);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AsReadOnly(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ReadOnlyCollection<HomeBuildProductData> o = ((List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1)).AsReadOnly();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BinarySearch(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeBuildProductData>(L, 2))
			{
				HomeBuildProductData item = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				int value = list.BinarySearch(item);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HomeBuildProductData>(L, 2) && objectTranslator.Assignable<IComparer<HomeBuildProductData>>(L, 3))
			{
				HomeBuildProductData item2 = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				IComparer<HomeBuildProductData> comparer = (IComparer<HomeBuildProductData>)objectTranslator.GetObject(L, 3, typeof(IComparer<HomeBuildProductData>));
				int value2 = list.BinarySearch(item2, comparer);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<HomeBuildProductData>(L, 4) && objectTranslator.Assignable<IComparer<HomeBuildProductData>>(L, 5))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				HomeBuildProductData item3 = (HomeBuildProductData)objectTranslator.GetObject(L, 4, typeof(HomeBuildProductData));
				IComparer<HomeBuildProductData> comparer2 = (IComparer<HomeBuildProductData>)objectTranslator.GetObject(L, 5, typeof(IComparer<HomeBuildProductData>));
				int value3 = list.BinarySearch(index, count, item3, comparer2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.BinarySearch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Contains(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			HomeBuildProductData item = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
			bool value = list.Contains(item);
			LuaRef.lua_pushboolean(L, value);
			return 1;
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
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeBuildProductData[]>(L, 2))
			{
				HomeBuildProductData[] array = (HomeBuildProductData[])objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData[]));
				list.CopyTo(array);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<HomeBuildProductData[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				HomeBuildProductData[] array2 = (HomeBuildProductData[])objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData[]));
				int arrayIndex = LuaRef.xlua_tointeger(L, 3);
				list.CopyTo(array2, arrayIndex);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<HomeBuildProductData[]>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				HomeBuildProductData[] array3 = (HomeBuildProductData[])objectTranslator.GetObject(L, 3, typeof(HomeBuildProductData[]));
				int arrayIndex2 = LuaRef.xlua_tointeger(L, 4);
				int count = LuaRef.xlua_tointeger(L, 5);
				list.CopyTo(index, array3, arrayIndex2, count);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.CopyTo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Exists(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
			bool value = list.Exists(match);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Find(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
			HomeBuildProductData o = list.Find(match);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindAll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
			List<HomeBuildProductData> o = list.FindAll(match);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Predicate<HomeBuildProductData>>(L, 2))
			{
				Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
				int value = list.FindIndex(match);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Predicate<HomeBuildProductData>>(L, 3))
			{
				int startIndex = LuaRef.xlua_tointeger(L, 2);
				Predicate<HomeBuildProductData> match2 = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 3);
				int value2 = list.FindIndex(startIndex, match2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Predicate<HomeBuildProductData>>(L, 4))
			{
				int startIndex2 = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				Predicate<HomeBuildProductData> match3 = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 4);
				int value3 = list.FindIndex(startIndex2, count, match3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.FindIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindLast(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
			HomeBuildProductData o = list.FindLast(match);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindLastIndex(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Predicate<HomeBuildProductData>>(L, 2))
			{
				Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
				int value = list.FindLastIndex(match);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Predicate<HomeBuildProductData>>(L, 3))
			{
				int startIndex = LuaRef.xlua_tointeger(L, 2);
				Predicate<HomeBuildProductData> match2 = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 3);
				int value2 = list.FindLastIndex(startIndex, match2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Predicate<HomeBuildProductData>>(L, 4))
			{
				int startIndex2 = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				Predicate<HomeBuildProductData> match3 = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 4);
				int value3 = list.FindLastIndex(startIndex2, count, match3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.FindLastIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForEach(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			Action<HomeBuildProductData> action = objectTranslator.GetDelegate<Action<HomeBuildProductData>>(L, 2);
			list.ForEach(action);
			return 0;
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
			List<HomeBuildProductData>.Enumerator enumerator = ((List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
			objectTranslator.Push(L, enumerator);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int count = LuaRef.xlua_tointeger(L, 3);
			List<HomeBuildProductData> range = list.GetRange(index, count);
			objectTranslator.Push(L, range);
			return 1;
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
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeBuildProductData>(L, 2))
			{
				HomeBuildProductData item = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				int value = list.IndexOf(item);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HomeBuildProductData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				HomeBuildProductData item2 = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				int index = LuaRef.xlua_tointeger(L, 3);
				int value2 = list.IndexOf(item2, index);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<HomeBuildProductData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				HomeBuildProductData item3 = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				int index2 = LuaRef.xlua_tointeger(L, 3);
				int count = LuaRef.xlua_tointeger(L, 4);
				int value3 = list.IndexOf(item3, index2, count);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.IndexOf!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Insert(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			HomeBuildProductData item = (HomeBuildProductData)objectTranslator.GetObject(L, 3, typeof(HomeBuildProductData));
			list.Insert(index, item);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InsertRange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			IEnumerable<HomeBuildProductData> collection = (IEnumerable<HomeBuildProductData>)objectTranslator.GetObject(L, 3, typeof(IEnumerable<HomeBuildProductData>));
			list.InsertRange(index, collection);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LastIndexOf(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeBuildProductData>(L, 2))
			{
				HomeBuildProductData item = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				int value = list.LastIndexOf(item);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HomeBuildProductData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				HomeBuildProductData item2 = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				int index = LuaRef.xlua_tointeger(L, 3);
				int value2 = list.LastIndexOf(item2, index);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<HomeBuildProductData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				HomeBuildProductData item3 = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
				int index2 = LuaRef.xlua_tointeger(L, 3);
				int count = LuaRef.xlua_tointeger(L, 4);
				int value3 = list.LastIndexOf(item3, index2, count);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.LastIndexOf!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			HomeBuildProductData item = (HomeBuildProductData)objectTranslator.GetObject(L, 2, typeof(HomeBuildProductData));
			bool value = list.Remove(item);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
			int value = list.RemoveAll(match);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveAt(IntPtr L)
	{
		try
		{
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			list.RemoveAt(index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveRange(IntPtr L)
	{
		try
		{
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int count = LuaRef.xlua_tointeger(L, 3);
			list.RemoveRange(index, count);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reverse(IntPtr L)
	{
		try
		{
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
				list.Reverse();
				return 0;
			case 3:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
				{
					int index = LuaRef.xlua_tointeger(L, 2);
					int count = LuaRef.xlua_tointeger(L, 3);
					list.Reverse(index, count);
					return 0;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.Reverse!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Sort(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
				list.Sort();
				return 0;
			case 2:
				if (objectTranslator.Assignable<IComparer<HomeBuildProductData>>(L, 2))
				{
					IComparer<HomeBuildProductData> comparer = (IComparer<HomeBuildProductData>)objectTranslator.GetObject(L, 2, typeof(IComparer<HomeBuildProductData>));
					list.Sort(comparer);
					return 0;
				}
				break;
			}
			if (num == 2 && objectTranslator.Assignable<Comparison<HomeBuildProductData>>(L, 2))
			{
				Comparison<HomeBuildProductData> comparison = objectTranslator.GetDelegate<Comparison<HomeBuildProductData>>(L, 2);
				list.Sort(comparison);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<IComparer<HomeBuildProductData>>(L, 4))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				IComparer<HomeBuildProductData> comparer2 = (IComparer<HomeBuildProductData>)objectTranslator.GetObject(L, 4, typeof(IComparer<HomeBuildProductData>));
				list.Sort(index, count, comparer2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeBuildProductData>.Sort!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToArray(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildProductData[] o = ((List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1)).ToArray();
			objectTranslator.Push(L, o);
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
			((List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TrimExcess();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrueForAll(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeBuildProductData> match = objectTranslator.GetDelegate<Predicate<HomeBuildProductData>>(L, 2);
			bool value = list.TrueForAll(match);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_Capacity(IntPtr L)
	{
		try
		{
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, list.Capacity);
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
			List<HomeBuildProductData> list = (List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, list.Count);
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
			((List<HomeBuildProductData>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Capacity = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
