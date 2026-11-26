using System;
using Azur.Gameplay;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTagStateExecutor_1_XLuaLuaTable_Wrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TagStateExecutor<LuaTable>);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 2, 3, 2);
		Utils.RegisterFunc(L, -3, "TryExecute", _m_TryExecute);
		Utils.RegisterFunc(L, -3, "Execute", _m_Execute);
		Utils.RegisterFunc(L, -2, "state", _g_get_state);
		Utils.RegisterFunc(L, -2, "onExecute", _g_get_onExecute);
		Utils.RegisterFunc(L, -2, "endExecute", _g_get_endExecute);
		Utils.RegisterFunc(L, -1, "onExecute", _s_set_onExecute);
		Utils.RegisterFunc(L, -1, "endExecute", _s_set_endExecute);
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
			if (LuaRef.lua_gettop(L) == 4 && objectTranslator.Assignable<TagState>(L, 2) && objectTranslator.Assignable<Action<LuaTable>>(L, 3) && objectTranslator.Assignable<Action<EStateEndType>>(L, 4))
			{
				TagState state = (TagState)objectTranslator.GetObject(L, 2, typeof(TagState));
				Action<LuaTable> onExecute = objectTranslator.GetDelegate<Action<LuaTable>>(L, 3);
				Action<EStateEndType> endExecute = objectTranslator.GetDelegate<Action<EStateEndType>>(L, 4);
				TagStateExecutor<LuaTable> o = new TagStateExecutor<LuaTable>(state, onExecute, endExecute);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 3 && objectTranslator.Assignable<TagState>(L, 2) && objectTranslator.Assignable<Action<LuaTable>>(L, 3))
			{
				TagState state2 = (TagState)objectTranslator.GetObject(L, 2, typeof(TagState));
				Action<LuaTable> onExecute2 = objectTranslator.GetDelegate<Action<LuaTable>>(L, 3);
				TagStateExecutor<LuaTable> o2 = new TagStateExecutor<LuaTable>(state2, onExecute2);
				objectTranslator.Push(L, o2);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<TagState>(L, 2))
			{
				TagStateExecutor<LuaTable> o3 = new TagStateExecutor<LuaTable>((TagState)objectTranslator.GetObject(L, 2, typeof(TagState)));
				objectTranslator.Push(L, o3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.TagStateExecutor<XLua.LuaTable> constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryExecute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagStateExecutor<LuaTable> tagStateExecutor = (TagStateExecutor<LuaTable>)objectTranslator.FastGetCSObj(L, 1);
			LuaTable param = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			tagStateExecutor.TryExecute(param);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Execute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagStateExecutor<LuaTable> tagStateExecutor = (TagStateExecutor<LuaTable>)objectTranslator.FastGetCSObj(L, 1);
			LuaTable param = (LuaTable)objectTranslator.GetObject(L, 2, typeof(LuaTable));
			tagStateExecutor.Execute(param);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_state(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagStateExecutor<LuaTable> tagStateExecutor = (TagStateExecutor<LuaTable>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tagStateExecutor.state);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onExecute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagStateExecutor<LuaTable> tagStateExecutor = (TagStateExecutor<LuaTable>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tagStateExecutor.onExecute);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_endExecute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TagStateExecutor<LuaTable> tagStateExecutor = (TagStateExecutor<LuaTable>)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, tagStateExecutor.endExecute);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onExecute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TagStateExecutor<LuaTable>)objectTranslator.FastGetCSObj(L, 1)).onExecute = objectTranslator.GetDelegate<Action<LuaTable>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_endExecute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((TagStateExecutor<LuaTable>)objectTranslator.FastGetCSObj(L, 1)).endExecute = objectTranslator.GetDelegate<Action<EStateEndType>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
