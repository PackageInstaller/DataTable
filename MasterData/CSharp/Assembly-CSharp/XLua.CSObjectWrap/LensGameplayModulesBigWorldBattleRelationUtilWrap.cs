using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBattleRelationUtilWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BattleRelationUtil);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 5, 0, 0);
		Utils.RegisterFunc(L, -4, "GetFightSetInfoByEntity", _m_GetFightSetInfoByEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "FindAroundOpposite", _m_FindAroundOpposite_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInBattle", _m_IsInBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInMyBusinessBattle", _m_IsInMyBusinessBattle_xlua_st_);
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
				BattleRelationUtil o = new BattleRelationUtil();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleRelationUtil constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFightSetInfoByEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FightSetInfo fightSetInfoByEntity = BattleRelationUtil.GetFightSetInfoByEntity((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
			objectTranslator.Push(L, fightSetInfoByEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindAroundOpposite_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector3 val);
			float radius = (float)LuaRef.lua_tonumber(L, 2);
			float height = (float)LuaRef.lua_tonumber(L, 3);
			objectTranslator.Get(L, 4, out ECampType v);
			HashSet<FightSetInfo> res = (HashSet<FightSetInfo>)objectTranslator.GetObject(L, 5, typeof(HashSet<FightSetInfo>));
			BattleRelationUtil.FindAroundOpposite(val, radius, height, v, ref res);
			objectTranslator.Push(L, res);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInBattle_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = BattleRelationUtil.IsInBattle((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInMyBusinessBattle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			switch (LuaRef.lua_gettop(L))
			{
			case 0:
			{
				bool value2 = BattleRelationUtil.IsInMyBusinessBattle();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<FightSetInfo>(L, 1))
				{
					objectTranslator.Get(L, 1, out FightSetInfo v);
					bool value = BattleRelationUtil.IsInMyBusinessBattle(v);
					LuaRef.lua_pushboolean(L, value);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleRelationUtil.IsInMyBusinessBattle!");
	}
}
