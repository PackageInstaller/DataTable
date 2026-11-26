using System;
using XLua;

namespace Lens.Gameplay.Managers;

public static class LuaTableExtension
{
	public static T DoFunc<T>(this LuaTable tab, string key, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode != LuaCallMode.Self)
		{
			return luaFunction.Func<T>();
		}
		return luaFunction.Func<LuaTable, T>(tab);
	}

	public static T DoFunc<T1, T>(this LuaTable tab, string key, T1 t1, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode != LuaCallMode.Self)
		{
			return luaFunction.Func<T1, T>(t1);
		}
		return luaFunction.Func<LuaTable, T1, T>(tab, t1);
	}

	public static T DoFunc<T1, T2, T>(this LuaTable tab, string key, T1 t1, T2 t2, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode != LuaCallMode.Self)
		{
			return luaFunction.Func<T1, T2, T>(t1, t2);
		}
		return luaFunction.Func<LuaTable, T1, T2, T>(tab, t1, t2);
	}

	public static T DoFunc<T1, T2, T3, T>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode != LuaCallMode.Self)
		{
			return luaFunction.Func<T1, T2, T3, T>(t1, t2, t3);
		}
		return luaFunction.Func<LuaTable, T1, T2, T3, T>(tab, t1, t2, t3);
	}

	public static T DoFunc<T1, T2, T3, T4, T>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode != LuaCallMode.Self)
		{
			return luaFunction.Func<T1, T2, T3, T4, T>(t1, t2, t3, t4);
		}
		return luaFunction.Func<LuaTable, T1, T2, T3, T4, T>(tab, t1, t2, t3, t4);
	}

	public static T DoFunc<T1, T2, T3, T4, T5, T6, T>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode != LuaCallMode.Self)
		{
			return luaFunction.Func<T1, T2, T3, T4, T5, T6, T>(t1, t2, t3, t4, t5, t6);
		}
		return luaFunction.Func<LuaTable, T1, T2, T3, T4, T5, T6, T>(tab, t1, t2, t3, t4, t5, t6);
	}

	public static void DoAction(this LuaTable tab, string key, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab);
		}
		else
		{
			luaFunction.Action();
		}
	}

	public static void DoAction<T1>(this LuaTable tab, string key, T1 t1, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab, t1);
		}
		else
		{
			luaFunction.Action(t1);
		}
	}

	public static void DoAction<T1, T2>(this LuaTable tab, string key, T1 t1, T2 t2, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab, t1, t2);
		}
		else
		{
			luaFunction.Action(t1, t2);
		}
	}

	public static void DoAction<T1, T2, T3>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab, t1, t2, t3);
		}
		else
		{
			luaFunction.Action(t1, t2, t3);
		}
	}

	public static void DoAction<T1, T2, T3, T4>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab, t1, t2, t3, t4);
		}
		else
		{
			luaFunction.Action(t1, t2, t3, t4);
		}
	}

	public static void DoAction<T1, T2, T3, T4, T5>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab, t1, t2, t3, t4, t5);
		}
		else
		{
			luaFunction.Action(t1, t2, t3, t4, t5);
		}
	}

	public static void DoAction<T1, T2, T3, T4, T5, T6>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab, t1, t2, t3, t4, t5, t6);
		}
		else
		{
			luaFunction.Action(t1, t2, t3, t4, t5, t6);
		}
	}

	public static void DoAction<T1, T2, T3, T4, T5, T6, T7>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, T7 t7, LuaCallMode callMode = LuaCallMode.Self)
	{
		LuaFunction luaFunction = tab.Get<LuaFunction>(key);
		if (callMode == LuaCallMode.Self)
		{
			luaFunction.Action(tab, t1, t2, t3, t4, t5, t6, t7);
		}
		else
		{
			luaFunction.Action(t1, t2, t3, t4, t5, t6, t7);
		}
	}

	[Obsolete("isSelf 参数已不再使用", true)]
	public static void DoAction(this LuaTable tab, string key, bool isSelf)
	{
	}

	[Obsolete("isSelf 参数已不再使用", true)]
	public static void DoAction<T1>(this LuaTable tab, string key, T1 t1, bool isSelf)
	{
	}

	[Obsolete("isSelf 参数已不再使用", true)]
	public static void DoAction<T1, T2>(this LuaTable tab, string key, T1 t1, T2 t2, bool isSelf)
	{
	}

	[Obsolete("isSelf 参数已不再使用", true)]
	public static void DoAction<T1, T2, T3>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, bool isSelf)
	{
	}

	[Obsolete("isSelf 参数已不再使用", true)]
	public static void DoAction<T1, T2, T3, T4>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, bool isSelf)
	{
	}

	[Obsolete("isSelf 参数已不再使用", true)]
	public static void DoAction<T1, T2, T3, T4, T5>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, bool isSelf)
	{
	}

	[Obsolete("isSelf 参数已不再使用", true)]
	public static void DoAction<T1, T2, T3, T4, T5, T6>(this LuaTable tab, string key, T1 t1, T2 t2, T3 t3, T4 t4, T5 t5, T6 t6, bool isSelf)
	{
	}

	public static void DoStoreListenCallFunc(this LuaTable tab, string eveName, Action action)
	{
		tab.DoAction("listenCallFunc", eveName, action);
	}

	public static void DoStoreUnListenCallFunc(this LuaTable tab, string eveName, Action action)
	{
		tab.DoAction("unListenCallFunc", eveName, action);
	}

	public static void DoStoreListenCallFunc<T>(this LuaTable tab, string eveName, Action<T> action)
	{
		tab.DoAction("listenCallFunc", eveName, action);
	}

	public static void DoStoreUnListenCallFunc<T>(this LuaTable tab, string eveName, Action<T> action)
	{
		tab.DoAction("unListenCallFunc", eveName, action);
	}

	public static void DoMgrAddListenerFunc(this LuaTable tab, string eveName, Action action)
	{
		tab.DoAction("addListener", eveName, action);
	}

	public static void DoMgrRemoveListenerFunc(this LuaTable tab, string eveName, Action action)
	{
		tab.DoAction("removeListener", eveName, action);
	}

	public static void DoMgrAddListenerFunc<T>(this LuaTable tab, string eveName, Action<T> action)
	{
		tab.DoAction("addListener", eveName, action);
	}

	public static void DoMgrRemoveListenerFunc<T>(this LuaTable tab, string eveName, Action<T> action)
	{
		tab.DoAction("removeListener", eveName, action);
	}

	public static void DoMgrAddListenerFunc<T1, T2>(this LuaTable tab, string eveName, Action<T1, T2> action)
	{
		tab.DoAction("addListener", eveName, action);
	}

	public static void DoMgrRemoveListenerFunc<T1, T2>(this LuaTable tab, string eveName, Action<T1, T2> action)
	{
		tab.DoAction("removeListener", eveName, action);
	}
}
