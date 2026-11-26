using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Lens.Gameplay.UI.Home;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class SystemCollectionsGenericList_1_LensGameplayUIHomeHomeHubWorkingBuildingInfo_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(List<HomeHubWorkingBuildingInfo>);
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
				List<HomeHubWorkingBuildingInfo> o = new List<HomeHubWorkingBuildingInfo>();
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				List<HomeHubWorkingBuildingInfo> o2 = new List<HomeHubWorkingBuildingInfo>(LuaRef.xlua_tointeger(L, 2));
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<IEnumerable<HomeHubWorkingBuildingInfo>>(L, 2))
			{
				List<HomeHubWorkingBuildingInfo> o3 = new List<HomeHubWorkingBuildingInfo>((IEnumerable<HomeHubWorkingBuildingInfo>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<HomeHubWorkingBuildingInfo>)));
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	public static int __CSIndexer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<List<HomeHubWorkingBuildingInfo>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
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
			if (objectTranslator.Assignable<List<HomeHubWorkingBuildingInfo>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 3))
			{
				List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
				int index = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out HomeHubWorkingBuildingInfo v);
				list.set_Item(index, v);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v);
			list.Add(v);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			IEnumerable<HomeHubWorkingBuildingInfo> collection = (IEnumerable<HomeHubWorkingBuildingInfo>)objectTranslator.GetObject(L, 2, typeof(IEnumerable<HomeHubWorkingBuildingInfo>));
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
			ReadOnlyCollection<HomeHubWorkingBuildingInfo> o = ((List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1)).AsReadOnly();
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v);
				int value = list.BinarySearch(v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2) && objectTranslator.Assignable<IComparer<HomeHubWorkingBuildingInfo>>(L, 3))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v2);
				IComparer<HomeHubWorkingBuildingInfo> comparer = (IComparer<HomeHubWorkingBuildingInfo>)objectTranslator.GetObject(L, 3, typeof(IComparer<HomeHubWorkingBuildingInfo>));
				int value2 = list.BinarySearch(v2, comparer);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 4) && objectTranslator.Assignable<IComparer<HomeHubWorkingBuildingInfo>>(L, 5))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out HomeHubWorkingBuildingInfo v3);
				IComparer<HomeHubWorkingBuildingInfo> comparer2 = (IComparer<HomeHubWorkingBuildingInfo>)objectTranslator.GetObject(L, 5, typeof(IComparer<HomeHubWorkingBuildingInfo>));
				int value3 = list.BinarySearch(index, count, v3, comparer2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.BinarySearch!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Clear(IntPtr L)
	{
		try
		{
			((List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v);
			bool value = list.Contains(v);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo[]>(L, 2))
			{
				HomeHubWorkingBuildingInfo[] array = (HomeHubWorkingBuildingInfo[])objectTranslator.GetObject(L, 2, typeof(HomeHubWorkingBuildingInfo[]));
				list.CopyTo(array);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo[]>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				HomeHubWorkingBuildingInfo[] array2 = (HomeHubWorkingBuildingInfo[])objectTranslator.GetObject(L, 2, typeof(HomeHubWorkingBuildingInfo[]));
				int arrayIndex = LuaRef.xlua_tointeger(L, 3);
				list.CopyTo(array2, arrayIndex);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<HomeHubWorkingBuildingInfo[]>(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				HomeHubWorkingBuildingInfo[] array3 = (HomeHubWorkingBuildingInfo[])objectTranslator.GetObject(L, 3, typeof(HomeHubWorkingBuildingInfo[]));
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
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.CopyTo!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Exists(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
			HomeHubWorkingBuildingInfo homeHubWorkingBuildingInfo = list.Find(match);
			objectTranslator.Push(L, homeHubWorkingBuildingInfo);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
			List<HomeHubWorkingBuildingInfo> o = list.FindAll(match);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Predicate<HomeHubWorkingBuildingInfo>>(L, 2))
			{
				Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
				int value = list.FindIndex(match);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Predicate<HomeHubWorkingBuildingInfo>>(L, 3))
			{
				int startIndex = LuaRef.xlua_tointeger(L, 2);
				Predicate<HomeHubWorkingBuildingInfo> match2 = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 3);
				int value2 = list.FindIndex(startIndex, match2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Predicate<HomeHubWorkingBuildingInfo>>(L, 4))
			{
				int startIndex2 = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				Predicate<HomeHubWorkingBuildingInfo> match3 = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 4);
				int value3 = list.FindIndex(startIndex2, count, match3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.FindIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindLast(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
			HomeHubWorkingBuildingInfo homeHubWorkingBuildingInfo = list.FindLast(match);
			objectTranslator.Push(L, homeHubWorkingBuildingInfo);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Predicate<HomeHubWorkingBuildingInfo>>(L, 2))
			{
				Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
				int value = list.FindLastIndex(match);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Predicate<HomeHubWorkingBuildingInfo>>(L, 3))
			{
				int startIndex = LuaRef.xlua_tointeger(L, 2);
				Predicate<HomeHubWorkingBuildingInfo> match2 = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 3);
				int value2 = list.FindLastIndex(startIndex, match2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<Predicate<HomeHubWorkingBuildingInfo>>(L, 4))
			{
				int startIndex2 = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				Predicate<HomeHubWorkingBuildingInfo> match3 = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 4);
				int value3 = list.FindLastIndex(startIndex2, count, match3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.FindLastIndex!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForEach(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			Action<HomeHubWorkingBuildingInfo> action = objectTranslator.GetDelegate<Action<HomeHubWorkingBuildingInfo>>(L, 2);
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
			List<HomeHubWorkingBuildingInfo>.Enumerator enumerator = ((List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int count = LuaRef.xlua_tointeger(L, 3);
			List<HomeHubWorkingBuildingInfo> range = list.GetRange(index, count);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v);
				int value = list.IndexOf(v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v2);
				int index = LuaRef.xlua_tointeger(L, 3);
				int value2 = list.IndexOf(v2, index);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v3);
				int index2 = LuaRef.xlua_tointeger(L, 3);
				int count = LuaRef.xlua_tointeger(L, 4);
				int value3 = list.IndexOf(v3, index2, count);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.IndexOf!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Insert(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out HomeHubWorkingBuildingInfo v);
			list.Insert(index, v);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			IEnumerable<HomeHubWorkingBuildingInfo> collection = (IEnumerable<HomeHubWorkingBuildingInfo>)objectTranslator.GetObject(L, 3, typeof(IEnumerable<HomeHubWorkingBuildingInfo>));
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v);
				int value = list.LastIndexOf(v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v2);
				int index = LuaRef.xlua_tointeger(L, 3);
				int value2 = list.LastIndexOf(v2, index);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<HomeHubWorkingBuildingInfo>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v3);
				int index2 = LuaRef.xlua_tointeger(L, 3);
				int count = LuaRef.xlua_tointeger(L, 4);
				int value3 = list.LastIndexOf(v3, index2, count);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.LastIndexOf!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Remove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out HomeHubWorkingBuildingInfo v);
			bool value = list.Remove(v);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.Reverse!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Sort(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 1:
				list.Sort();
				return 0;
			case 2:
				if (objectTranslator.Assignable<IComparer<HomeHubWorkingBuildingInfo>>(L, 2))
				{
					IComparer<HomeHubWorkingBuildingInfo> comparer = (IComparer<HomeHubWorkingBuildingInfo>)objectTranslator.GetObject(L, 2, typeof(IComparer<HomeHubWorkingBuildingInfo>));
					list.Sort(comparer);
					return 0;
				}
				break;
			}
			if (num == 2 && objectTranslator.Assignable<Comparison<HomeHubWorkingBuildingInfo>>(L, 2))
			{
				Comparison<HomeHubWorkingBuildingInfo> comparison = objectTranslator.GetDelegate<Comparison<HomeHubWorkingBuildingInfo>>(L, 2);
				list.Sort(comparison);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<IComparer<HomeHubWorkingBuildingInfo>>(L, 4))
			{
				int index = LuaRef.xlua_tointeger(L, 2);
				int count = LuaRef.xlua_tointeger(L, 3);
				IComparer<HomeHubWorkingBuildingInfo> comparer2 = (IComparer<HomeHubWorkingBuildingInfo>)objectTranslator.GetObject(L, 4, typeof(IComparer<HomeHubWorkingBuildingInfo>));
				list.Sort(index, count, comparer2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<Lens.Gameplay.UI.Home.HomeHubWorkingBuildingInfo>.Sort!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToArray(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeHubWorkingBuildingInfo[] o = ((List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1)).ToArray();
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
			((List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TrimExcess();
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)objectTranslator.FastGetCSObj(L, 1);
			Predicate<HomeHubWorkingBuildingInfo> match = objectTranslator.GetDelegate<Predicate<HomeHubWorkingBuildingInfo>>(L, 2);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
			List<HomeHubWorkingBuildingInfo> list = (List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
			((List<HomeHubWorkingBuildingInfo>)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Capacity = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
