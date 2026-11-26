using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDSoulessenceValueWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDSoulessenceValue);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 1, 2, 4, 1);
		Utils.RegisterFunc(L, -4, "__eq", __EqMeta);
		Utils.RegisterFunc(L, -3, "GetBaseAttribute", _m_GetBaseAttribute);
		Utils.RegisterFunc(L, -3, "Reset", _m_Reset);
		Utils.RegisterFunc(L, -2, "id", _g_get_id);
		Utils.RegisterFunc(L, -2, "baseAttribute", _g_get_baseAttribute);
		Utils.RegisterFunc(L, -2, "baseAttributeVStr", _g_get_baseAttributeVStr);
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
				objectTranslator.Push(L, default(TDSoulessenceValue));
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSoulessenceValue constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __EqMeta(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			if (objectTranslator.Assignable<TDSoulessenceValue>(L, 1) && objectTranslator.Assignable<TDSoulessenceValue>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDSoulessenceValue v);
				objectTranslator.Get(L, 2, out TDSoulessenceValue v2);
				LuaRef.lua_pushboolean(L, v == v2);
				return 1;
			}
			if (objectTranslator.Assignable<TDSoulessenceValue?>(L, 1) && objectTranslator.Assignable<TDSoulessenceValue?>(L, 2))
			{
				objectTranslator.Get(L, 1, out TDSoulessenceValue? v3);
				objectTranslator.Get(L, 2, out TDSoulessenceValue? v4);
				LuaRef.lua_pushboolean(L, v3 == v4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to right hand of == operator, need Azur.Gameplay.Table.TDSoulessenceValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBaseAttribute(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessenceValue v);
			Dictionary<int, float> baseAttribute = v.GetBaseAttribute();
			objectTranslator.Push(L, baseAttribute);
			objectTranslator.Update(L, 1, v);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Reset(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessenceValue v);
			v.Reset();
			objectTranslator.Update(L, 1, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_id(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceValue v);
			LuaRef.xlua_pushinteger(L, v.id);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseAttribute(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceValue v);
			Lua.lua_pushstring(L, v.baseAttribute);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseAttributeVStr(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out TDSoulessenceValue v);
			objectTranslator.Push(L, v.baseAttributeVStr);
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
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out TDSoulessenceValue v);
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
			objectTranslator.Get(L, 1, out TDSoulessenceValue v);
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
