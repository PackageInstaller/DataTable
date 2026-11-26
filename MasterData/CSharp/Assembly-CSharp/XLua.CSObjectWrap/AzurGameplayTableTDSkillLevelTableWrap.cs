using System;
using Azur.Gameplay.Table;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayTableTDSkillLevelTableWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(TDSkillLevelTable);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "GetSkillLevel", _m_GetSkillLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIDBySkillAndLevel", _m_GetIDBySkillAndLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMaxLevel", _m_GetMaxLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSkillDescribe", _m_GetSkillDescribe_xlua_st_);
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
				TDSkillLevelTable o = new TDSkillLevelTable();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSkillLevelTable constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillLevel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int skillId = LuaRef.xlua_tointeger(L, 1);
			int level = LuaRef.xlua_tointeger(L, 2);
			TDSkillLevel skillLevel = TDSkillLevelTable.GetSkillLevel(skillId, level);
			objectTranslator.Push(L, skillLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIDBySkillAndLevel_xlua_st_(IntPtr L)
	{
		try
		{
			int skillId = LuaRef.xlua_tointeger(L, 1);
			int level = LuaRef.xlua_tointeger(L, 2);
			string iDBySkillAndLevel = TDSkillLevelTable.GetIDBySkillAndLevel(skillId, level);
			Lua.lua_pushstring(L, iDBySkillAndLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxLevel_xlua_st_(IntPtr L)
	{
		try
		{
			int maxLevel = TDSkillLevelTable.GetMaxLevel(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, maxLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillDescribe_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TSTRING == LuaRef.lua_type(L, 1))
			{
				string skillDescribe = TDSkillLevelTable.GetSkillDescribe(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, skillDescribe);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<TDSkillLevel>(L, 1))
			{
				objectTranslator.Get(L, 1, out TDSkillLevel v);
				string skillDescribe2 = TDSkillLevelTable.GetSkillDescribe(v);
				Lua.lua_pushstring(L, skillDescribe2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.Table.TDSkillLevelTable.GetSkillDescribe!");
	}
}
