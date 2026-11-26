using System;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDWordsTableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDWordsTable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 4, 0, 0);
		Utils.RegisterFunc(L, -4, "GetValue", _m_GetValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "Get", _m_Get_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetData", _m_GetData_xlua_st_);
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
				TDWordsTable o = new TDWordsTable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDWordsTable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValue_xlua_st_(IntPtr L)
	{
		try
		{
			string value = TDWordsTable.GetValue(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Get_xlua_st_(IntPtr L)
	{
		try
		{
			string str = TDWordsTable.Get(Lua.lua_tostring(L, 1));
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TDWords data = TDWordsTable.GetData(Lua.lua_tostring(L, 1));
			objectTranslator.Push(L, data);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
