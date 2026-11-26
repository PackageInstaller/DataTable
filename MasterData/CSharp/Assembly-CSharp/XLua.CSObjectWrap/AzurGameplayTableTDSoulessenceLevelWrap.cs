using System;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDSoulessenceLevelWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDSoulessenceLevel);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 0, 6, 1);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "lv", _g_get_lv);
		Utils.RegisterFunc(L, -2, "rarity", _g_get_rarity);
		Utils.RegisterFunc(L, -2, "exp", _g_get_exp);
		Utils.RegisterFunc(L, -2, "exp_all", _g_get_exp_all);
		Utils.RegisterFunc(L, -2, "rowOffset", _g_get_rowOffset);
		Utils.RegisterFunc(L, -1, "rowOffset", _s_set_rowOffset);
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
				objectTranslator.Push(L, default(TDSoulessenceLevel));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSoulessenceLevel constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<TDSoulessenceLevel>(L, 1) && objectTranslator.Assignable<TDSoulessenceLevel>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDSoulessenceLevel v);
				objectTranslator.Get(L, 2, out TDSoulessenceLevel v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
			if (objectTranslator.Assignable<TDSoulessenceLevel?>(L, 1) && objectTranslator.Assignable<TDSoulessenceLevel?>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDSoulessenceLevel? v3);
				objectTranslator.Get(L, 2, out TDSoulessenceLevel? v4);
				LuaRef.lua_pushboolean(L, v3 == v4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need Azur.Gameplay.Table.TDSoulessenceLevel!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			LuaRef.xlua_pushinteger(L, v.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lv(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			LuaRef.xlua_pushinteger(L, v.lv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rarity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			LuaRef.xlua_pushinteger(L, v.rarity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_exp(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			LuaRef.xlua_pushinteger(L, v.exp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_exp_all(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			LuaRef.xlua_pushinteger(L, v.exp_all);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceLevel v);
			LuaRef.xlua_pushinteger(L, v.rowOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rowOffset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessenceLevel v);
			v.rowOffset = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Update(L, 1, v);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
