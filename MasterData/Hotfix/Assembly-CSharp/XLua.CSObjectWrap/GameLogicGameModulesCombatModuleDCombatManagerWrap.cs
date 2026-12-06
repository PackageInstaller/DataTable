using System;
using System.Collections.Generic;
using GameLogic;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.PlayerModule;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class GameLogicGameModulesCombatModuleDCombatManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(DCombatManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 60, 3, 2);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "GetTimeScale", _m_GetTimeScale);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "Play", _m_Play);
		Utils.RegisterFunc(L, -3, "Stop", _m_Stop);
		Utils.RegisterFunc(L, -3, "SetRandomSeed", _m_SetRandomSeed);
		Utils.RegisterFunc(L, -3, "Random", _m_Random);
		Utils.RegisterFunc(L, -3, "FindRandomMoveDestination", _m_FindRandomMoveDestination);
		Utils.RegisterFunc(L, -3, "SetSerialBase", _m_SetSerialBase);
		Utils.RegisterFunc(L, -3, "GetManualCombatTeam", _m_GetManualCombatTeam);
		Utils.RegisterFunc(L, -3, "GetCombatTeam", _m_GetCombatTeam);
		Utils.RegisterFunc(L, -3, "GetCombatTeamByID", _m_GetCombatTeamByID);
		Utils.RegisterFunc(L, -3, "CreateCombatTeam", _m_CreateCombatTeam);
		Utils.RegisterFunc(L, -3, "GetCharacterCountByID", _m_GetCharacterCountByID);
		Utils.RegisterFunc(L, -3, "GetCharacterCountByAlias", _m_GetCharacterCountByAlias);
		Utils.RegisterFunc(L, -3, "GetCharacterCountByGroupCode", _m_GetCharacterCountByGroupCode);
		Utils.RegisterFunc(L, -3, "GetCharacterAliveCountByGroupCode", _m_GetCharacterAliveCountByGroupCode);
		Utils.RegisterFunc(L, -3, "ClearAllCharacterBuff", _m_ClearAllCharacterBuff);
		Utils.RegisterFunc(L, -3, "GetManualCombater", _m_GetManualCombater);
		Utils.RegisterFunc(L, -3, "GetAllCombaters", _m_GetAllCombaters);
		Utils.RegisterFunc(L, -3, "GetCombatersInConditions", _m_GetCombatersInConditions);
		Utils.RegisterFunc(L, -3, "GetCampTeams", _m_GetCampTeams);
		Utils.RegisterFunc(L, -3, "GetCampCombaters", _m_GetCampCombaters);
		Utils.RegisterFunc(L, -3, "GetCombater", _m_GetCombater);
		Utils.RegisterFunc(L, -3, "GetValidCombater", _m_GetValidCombater);
		Utils.RegisterFunc(L, -3, "GetAliveCombater", _m_GetAliveCombater);
		Utils.RegisterFunc(L, -3, "GetCombaterPool", _m_GetCombaterPool);
		Utils.RegisterFunc(L, -3, "GetValidCombatersByCamp", _m_GetValidCombatersByCamp);
		Utils.RegisterFunc(L, -3, "GetValidCombatersByCharacterID", _m_GetValidCombatersByCharacterID);
		Utils.RegisterFunc(L, -3, "GetValidCombatersByCharacterAlias", _m_GetValidCombatersByCharacterAlias);
		Utils.RegisterFunc(L, -3, "GetValidCombatersByOwner", _m_GetValidCombatersByOwner);
		Utils.RegisterFunc(L, -3, "GetValidAlliedCombaters", _m_GetValidAlliedCombaters);
		Utils.RegisterFunc(L, -3, "GetValidHostileCombaters", _m_GetValidHostileCombaters);
		Utils.RegisterFunc(L, -3, "ScaleTime", _m_ScaleTime);
		Utils.RegisterFunc(L, -3, "CombaterStart", _m_CombaterStart);
		Utils.RegisterFunc(L, -3, "CombaterShutdown", _m_CombaterShutdown);
		Utils.RegisterFunc(L, -3, "CreateCombater", _m_CreateCombater);
		Utils.RegisterFunc(L, -3, "RemoveCombater", _m_RemoveCombater);
		Utils.RegisterFunc(L, -3, "SetCombaterCamp", _m_SetCombaterCamp);
		Utils.RegisterFunc(L, -3, "SetAllyCamp", _m_SetAllyCamp);
		Utils.RegisterFunc(L, -3, "CreateRemoteCmd", _m_CreateRemoteCmd);
		Utils.RegisterFunc(L, -3, "CreateMoveCmd", _m_CreateMoveCmd);
		Utils.RegisterFunc(L, -3, "CreateShiftCmd", _m_CreateShiftCmd);
		Utils.RegisterFunc(L, -3, "CreateTurnCmd", _m_CreateTurnCmd);
		Utils.RegisterFunc(L, -3, "CreateStopCmd", _m_CreateStopCmd);
		Utils.RegisterFunc(L, -3, "CreateAttackCmd", _m_CreateAttackCmd);
		Utils.RegisterFunc(L, -3, "ClearAttackCmd", _m_ClearAttackCmd);
		Utils.RegisterFunc(L, -3, "CreateFailCmd", _m_CreateFailCmd);
		Utils.RegisterFunc(L, -3, "CreateSwitchCmd", _m_CreateSwitchCmd);
		Utils.RegisterFunc(L, -3, "CreateRespawnCmd", _m_CreateRespawnCmd);
		Utils.RegisterFunc(L, -3, "ManualSwitchNext", _m_ManualSwitchNext);
		Utils.RegisterFunc(L, -3, "ManualSwitch", _m_ManualSwitch);
		Utils.RegisterFunc(L, -3, "ManualAttack", _m_ManualAttack);
		Utils.RegisterFunc(L, -3, "ManualMove", _m_ManualMove);
		Utils.RegisterFunc(L, -3, "ManualTurn", _m_ManualTurn);
		Utils.RegisterFunc(L, -3, "ManualStop", _m_ManualStop);
		Utils.RegisterFunc(L, -3, "GetTargetOfMyHit", _m_GetTargetOfMyHit);
		Utils.RegisterFunc(L, -3, "GetWoodAnalysis", _m_GetWoodAnalysis);
		Utils.RegisterFunc(L, -3, "UpdateAnimBlend", _m_UpdateAnimBlend);
		Utils.RegisterFunc(L, -3, "PreloadTeamEffectCache", _m_PreloadTeamEffectCache);
		Utils.RegisterFunc(L, -2, "LevelID", _g_get_LevelID);
		Utils.RegisterFunc(L, -2, "InFight", _g_get_InFight);
		Utils.RegisterFunc(L, -2, "RandomNpcSpawnCounter", _g_get_RandomNpcSpawnCounter);
		Utils.RegisterFunc(L, -1, "LevelID", _s_set_LevelID);
		Utils.RegisterFunc(L, -1, "RandomNpcSpawnCounter", _s_set_RandomNpcSpawnCounter);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 1, 0, 0);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "GameLogic.GameModules.CombatModule.DCombatManager does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTimeScale(IntPtr L)
	{
		try
		{
			int timeScale = ((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetTimeScale();
			Lua.xlua_pushinteger(L, timeScale);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Update(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombatDefine.FrameWatch time = (DCombatDefine.FrameWatch)objectTranslator.GetObject(L, 2, typeof(DCombatDefine.FrameWatch));
			dCombatManager.Update(time);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Play(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Play();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Stop(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Stop();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRandomSeed(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int randomSeed = Lua.xlua_tointeger(L, 2);
			dCombatManager.SetRandomSeed(randomSeed);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Random(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				int maxNotInclude = Lua.xlua_tointeger(L, 2);
				int value = dCombatManager.Random(maxNotInclude);
				Lua.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				int min = Lua.xlua_tointeger(L, 2);
				int maxNotInclude2 = Lua.xlua_tointeger(L, 3);
				int value2 = dCombatManager.Random(min, maxNotInclude2);
				Lua.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombatManager.Random!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FindRandomMoveDestination(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			Vector3 val2 = dCombatManager.FindRandomMoveDestination(in_radius: Lua.xlua_tointeger(L, 3), in_center: val);
			objectTranslator.PushUnityEngineVector3(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSerialBase(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint serialBase = Lua.xlua_touint(L, 2);
			dCombatManager.SetSerialBase(serialBase);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetManualCombatTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatTeam manualCombatTeam = ((DCombatManager)objectTranslator.FastGetCSObj(L, 1)).GetManualCombatTeam();
			objectTranslator.Push(L, manualCombatTeam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCombatTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			Team team = (Team)objectTranslator.GetObject(L, 2, typeof(Team));
			DCombatTeam combatTeam = dCombatManager.GetCombatTeam(team);
			objectTranslator.Push(L, combatTeam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCombatTeamByID(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int teamID = Lua.xlua_tointeger(L, 2);
			DCombatTeam combatTeamByID = dCombatManager.GetCombatTeamByID(teamID);
			objectTranslator.Push(L, combatTeamByID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateCombatTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int teamID = Lua.xlua_tointeger(L, 2);
			Team team = (Team)objectTranslator.GetObject(L, 3, typeof(Team));
			objectTranslator.Get(L, 4, out Camp v);
			bool manual = Lua.lua_toboolean(L, 5);
			objectTranslator.Get(L, 6, out Vector3 val);
			objectTranslator.Get(L, 7, out Quaternion val2);
			DCombatTeam o = dCombatManager.CreateCombatTeam(teamID, team, v, manual, val, val2);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterCountByID(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int in_roleId = Lua.xlua_tointeger(L, 2);
			int characterCountByID = dCombatManager.GetCharacterCountByID(in_roleId);
			Lua.xlua_pushinteger(L, characterCountByID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterCountByAlias(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_alias = Lua.lua_tostring(L, 2);
			int characterCountByAlias = dCombatManager.GetCharacterCountByAlias(in_alias);
			Lua.xlua_pushinteger(L, characterCountByAlias);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterCountByGroupCode(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_group = Lua.lua_tostring(L, 2);
			int characterCountByGroupCode = dCombatManager.GetCharacterCountByGroupCode(in_group);
			Lua.xlua_pushinteger(L, characterCountByGroupCode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharacterAliveCountByGroupCode(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string in_group = Lua.lua_tostring(L, 2);
			int characterAliveCountByGroupCode = dCombatManager.GetCharacterAliveCountByGroupCode(in_group);
			Lua.xlua_pushinteger(L, characterAliveCountByGroupCode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAllCharacterBuff(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearAllCharacterBuff();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetManualCombater(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombater manualCombater = ((DCombatManager)objectTranslator.FastGetCSObj(L, 1)).GetManualCombater();
			objectTranslator.Push(L, manualCombater);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllCombaters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			List<DCombater> combaters = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
			dCombatManager.GetAllCombaters(ref combaters);
			objectTranslator.Push(L, combaters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCombatersInConditions(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 10 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3) && objectTranslator.Assignable<Camp?>(L, 4) && objectTranslator.Assignable<bool?>(L, 5) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombater>(L, 7) && (Lua.lua_isnil(L, 8) || Lua.lua_type(L, 8) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<DCombater>>(L, 9) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 10))
			{
				List<DCombater> combaters = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				objectTranslator.Get(L, 4, out Camp? v);
				objectTranslator.Get(L, 5, out bool? v2);
				int buffId = Lua.xlua_tointeger(L, 6);
				DCombater pushOut = (DCombater)objectTranslator.GetObject(L, 7, typeof(DCombater));
				string buffAlias = Lua.lua_tostring(L, 8);
				List<DCombater> container = (List<DCombater>)objectTranslator.GetObject(L, 9, typeof(List<DCombater>));
				bool isContain = Lua.lua_toboolean(L, 10);
				dCombatManager.GetCombatersInConditions(ref combaters, sources, v, v2, buffId, pushOut, buffAlias, container, isContain);
				objectTranslator.Push(L, combaters);
				return 1;
			}
			if (num == 9 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3) && objectTranslator.Assignable<Camp?>(L, 4) && objectTranslator.Assignable<bool?>(L, 5) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombater>(L, 7) && (Lua.lua_isnil(L, 8) || Lua.lua_type(L, 8) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<List<DCombater>>(L, 9))
			{
				List<DCombater> combaters2 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources2 = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				objectTranslator.Get(L, 4, out Camp? v3);
				objectTranslator.Get(L, 5, out bool? v4);
				int buffId2 = Lua.xlua_tointeger(L, 6);
				DCombater pushOut2 = (DCombater)objectTranslator.GetObject(L, 7, typeof(DCombater));
				string buffAlias2 = Lua.lua_tostring(L, 8);
				List<DCombater> container2 = (List<DCombater>)objectTranslator.GetObject(L, 9, typeof(List<DCombater>));
				dCombatManager.GetCombatersInConditions(ref combaters2, sources2, v3, v4, buffId2, pushOut2, buffAlias2, container2);
				objectTranslator.Push(L, combaters2);
				return 1;
			}
			if (num == 8 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3) && objectTranslator.Assignable<Camp?>(L, 4) && objectTranslator.Assignable<bool?>(L, 5) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombater>(L, 7) && (Lua.lua_isnil(L, 8) || Lua.lua_type(L, 8) == LuaTypes.LUA_TSTRING))
			{
				List<DCombater> combaters3 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources3 = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				objectTranslator.Get(L, 4, out Camp? v5);
				objectTranslator.Get(L, 5, out bool? v6);
				int buffId3 = Lua.xlua_tointeger(L, 6);
				DCombater pushOut3 = (DCombater)objectTranslator.GetObject(L, 7, typeof(DCombater));
				string buffAlias3 = Lua.lua_tostring(L, 8);
				dCombatManager.GetCombatersInConditions(ref combaters3, sources3, v5, v6, buffId3, pushOut3, buffAlias3);
				objectTranslator.Push(L, combaters3);
				return 1;
			}
			if (num == 7 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3) && objectTranslator.Assignable<Camp?>(L, 4) && objectTranslator.Assignable<bool?>(L, 5) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 6) && objectTranslator.Assignable<DCombater>(L, 7))
			{
				List<DCombater> combaters4 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources4 = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				objectTranslator.Get(L, 4, out Camp? v7);
				objectTranslator.Get(L, 5, out bool? v8);
				int buffId4 = Lua.xlua_tointeger(L, 6);
				DCombater pushOut4 = (DCombater)objectTranslator.GetObject(L, 7, typeof(DCombater));
				dCombatManager.GetCombatersInConditions(ref combaters4, sources4, v7, v8, buffId4, pushOut4);
				objectTranslator.Push(L, combaters4);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3) && objectTranslator.Assignable<Camp?>(L, 4) && objectTranslator.Assignable<bool?>(L, 5) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 6))
			{
				List<DCombater> combaters5 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources5 = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				objectTranslator.Get(L, 4, out Camp? v9);
				objectTranslator.Get(L, 5, out bool? v10);
				int buffId5 = Lua.xlua_tointeger(L, 6);
				dCombatManager.GetCombatersInConditions(ref combaters5, sources5, v9, v10, buffId5);
				objectTranslator.Push(L, combaters5);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3) && objectTranslator.Assignable<Camp?>(L, 4) && objectTranslator.Assignable<bool?>(L, 5))
			{
				List<DCombater> combaters6 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources6 = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				objectTranslator.Get(L, 4, out Camp? v11);
				objectTranslator.Get(L, 5, out bool? v12);
				dCombatManager.GetCombatersInConditions(ref combaters6, sources6, v11, v12);
				objectTranslator.Push(L, combaters6);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3) && objectTranslator.Assignable<Camp?>(L, 4))
			{
				List<DCombater> combaters7 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources7 = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				objectTranslator.Get(L, 4, out Camp? v13);
				dCombatManager.GetCombatersInConditions(ref combaters7, sources7, v13);
				objectTranslator.Push(L, combaters7);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<List<DCombater>>(L, 2) && objectTranslator.Assignable<List<DCombater>>(L, 3))
			{
				List<DCombater> combaters8 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				List<DCombater> sources8 = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
				dCombatManager.GetCombatersInConditions(ref combaters8, sources8);
				objectTranslator.Push(L, combaters8);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<List<DCombater>>(L, 2))
			{
				List<DCombater> combaters9 = (List<DCombater>)objectTranslator.GetObject(L, 2, typeof(List<DCombater>));
				dCombatManager.GetCombatersInConditions(ref combaters9);
				objectTranslator.Push(L, combaters9);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombatManager.GetCombatersInConditions!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCampTeams(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			List<DCombatTeam> teams = (List<DCombatTeam>)objectTranslator.GetObject(L, 2, typeof(List<DCombatTeam>));
			objectTranslator.Get(L, 3, out Camp v);
			dCombatManager.GetCampTeams(ref teams, v);
			objectTranslator.Push(L, teams);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCampCombaters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Camp>(L, 2))
			{
				objectTranslator.Get(L, 2, out Camp v);
				List<DCombater> campCombaters = dCombatManager.GetCampCombaters(v);
				objectTranslator.Push(L, campCombaters);
				return 1;
			}
			if (num == 1)
			{
				List<DCombater> campCombaters2 = dCombatManager.GetCampCombaters();
				objectTranslator.Push(L, campCombaters2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombatManager.GetCampCombaters!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCombater(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				uint rs = Lua.xlua_touint(L, 2);
				DCombater combater = dCombatManager.GetCombater(rs);
				objectTranslator.Push(L, combater);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<CommonModel>(L, 2))
			{
				CommonModel commonModel = (CommonModel)objectTranslator.GetObject(L, 2, typeof(CommonModel));
				DCombater combater2 = dCombatManager.GetCombater(commonModel);
				objectTranslator.Push(L, combater2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Character>(L, 2))
			{
				Character character = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
				DCombater combater3 = dCombatManager.GetCombater(character);
				objectTranslator.Push(L, combater3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombatManager.GetCombater!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidCombater(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				uint rs = Lua.xlua_touint(L, 2);
				DCombater validCombater = dCombatManager.GetValidCombater(rs);
				objectTranslator.Push(L, validCombater);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<Character>(L, 2))
			{
				Character character = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
				DCombater validCombater2 = dCombatManager.GetValidCombater(character);
				objectTranslator.Push(L, validCombater2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<CommonModel>(L, 2))
			{
				CommonModel commonModel = (CommonModel)objectTranslator.GetObject(L, 2, typeof(CommonModel));
				DCombater validCombater3 = dCombatManager.GetValidCombater(commonModel);
				objectTranslator.Push(L, validCombater3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombatManager.GetValidCombater!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveCombater(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			uint rs = Lua.xlua_touint(L, 2);
			DCombater aliveCombater = dCombatManager.GetAliveCombater(rs);
			objectTranslator.Push(L, aliveCombater);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCombaterPool(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<DCombater> combaterPool = ((DCombatManager)objectTranslator.FastGetCSObj(L, 1)).GetCombaterPool();
			objectTranslator.Push(L, combaterPool);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidCombatersByCamp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Camp v);
			List<DCombater> combaters = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
			dCombatManager.GetValidCombatersByCamp(v, ref combaters);
			objectTranslator.Push(L, combaters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidCombatersByCharacterID(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int charID = Lua.xlua_tointeger(L, 2);
			List<DCombater> combaters = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
			dCombatManager.GetValidCombatersByCharacterID(charID, ref combaters);
			objectTranslator.Push(L, combaters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidCombatersByCharacterAlias(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			string alias = Lua.lua_tostring(L, 2);
			List<DCombater> combaters = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
			dCombatManager.GetValidCombatersByCharacterAlias(alias, ref combaters);
			objectTranslator.Push(L, combaters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidCombatersByOwner(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater owner = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			List<DCombater> combaters = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
			dCombatManager.GetValidCombatersByOwner(owner, ref combaters);
			objectTranslator.Push(L, combaters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidAlliedCombaters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			Character character = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
			List<DCombater> allies = (List<DCombater>)objectTranslator.GetObject(L, 3, typeof(List<DCombater>));
			dCombatManager.GetValidAlliedCombaters(character, ref allies);
			objectTranslator.Push(L, allies);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetValidHostileCombaters(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			Character character = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
			bool withNeutral = Lua.lua_toboolean(L, 3);
			List<DCombater> hostile = (List<DCombater>)objectTranslator.GetObject(L, 4, typeof(List<DCombater>));
			dCombatManager.GetValidHostileCombaters(character, withNeutral, ref hostile);
			objectTranslator.Push(L, hostile);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScaleTime(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				float scale = (float)Lua.lua_tonumber(L, 2);
				dCombatManager.ScaleTime(scale);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 3))
			{
				float scale2 = (float)Lua.lua_tonumber(L, 2);
				float time = (float)Lua.lua_tonumber(L, 3);
				dCombatManager.ScaleTime(scale2, time);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombatManager.ScaleTime!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CombaterStart(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CombaterStart();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CombaterShutdown(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CombaterShutdown();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateCombater(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			Character bindChar = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
			objectTranslator.Get(L, 3, out Camp v);
			DCombater o = dCombatManager.CreateCombater(rs: Lua.xlua_touint(L, 4), bindChar: bindChar, camp: v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveCombater(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			Character character = (Character)objectTranslator.GetObject(L, 2, typeof(Character));
			dCombatManager.RemoveCombater(character);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCombaterCamp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			objectTranslator.Get(L, 3, out Camp v);
			dCombatManager.SetCombaterCamp(combater, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllyCamp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Camp v);
			dCombatManager.SetAllyCamp(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateRemoteCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			uint rs = Lua.xlua_touint(L, 2);
			objectTranslator.Get(L, 3, out DCombatDefine.Cmd v);
			DCombatCmd o = dCombatManager.CreateRemoteCmd(rs, v);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMoveCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			Vector3[] dest = (Vector3[])objectTranslator.GetObject(L, 3, typeof(Vector3[]));
			float speed = (float)Lua.lua_tonumber(L, 4);
			bool withRunAciton = Lua.lua_toboolean(L, 5);
			int smooth = Lua.xlua_tointeger(L, 6);
			bool manual = Lua.lua_toboolean(L, 7);
			dCombatManager.CreateMoveCmd(combater, dest, speed, withRunAciton, smooth, manual);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateShiftCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			Vector3[] dest = (Vector3[])objectTranslator.GetObject(L, 3, typeof(Vector3[]));
			float speed = (float)Lua.lua_tonumber(L, 4);
			objectTranslator.Get(L, 5, out SmoothType v);
			int bindStateNum = Lua.xlua_tointeger(L, 6);
			dCombatManager.CreateShiftCmd(combater, dest, speed, v, bindStateNum);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateTurnCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			objectTranslator.Get(L, 3, out Vector3 val);
			int smooth = Lua.xlua_tointeger(L, 4);
			int bindStateNum = Lua.xlua_tointeger(L, 5);
			dCombatManager.CreateTurnCmd(combater, val, smooth, bindStateNum);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateStopCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			dCombatManager.CreateStopCmd(combater);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateAttackCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			SkillAction skillAction = (SkillAction)objectTranslator.GetObject(L, 3, typeof(SkillAction));
			DCombater target = (DCombater)objectTranslator.GetObject(L, 4, typeof(DCombater));
			Collider targetHitBody = (Collider)objectTranslator.GetObject(L, 5, typeof(Collider));
			objectTranslator.Get(L, 6, out Vector3 val);
			bool syncDenied = Lua.lua_toboolean(L, 7);
			dCombatManager.CreateAttackCmd(combater, skillAction, target, targetHitBody, val, syncDenied);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearAttackCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			dCombatManager.ClearAttackCmd(combater);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateFailCmd(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater combater = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			dCombatManager.CreateFailCmd(combater);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSwitchCmd(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int teamID = Lua.xlua_tointeger(L, 2);
			int teamIndex = Lua.xlua_tointeger(L, 3);
			bool canSync = Lua.lua_toboolean(L, 4);
			dCombatManager.CreateSwitchCmd(teamID, teamIndex, canSync);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateRespawnCmd(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int teamID = Lua.xlua_tointeger(L, 2);
			dCombatManager.CreateRespawnCmd(teamID);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualSwitchNext(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = Lua.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == Lua.lua_type(L, 3))
			{
				int teamID = Lua.xlua_tointeger(L, 2);
				bool canSync = Lua.lua_toboolean(L, 3);
				dCombatManager.ManualSwitchNext(teamID, canSync);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == Lua.lua_type(L, 2))
			{
				int teamID2 = Lua.xlua_tointeger(L, 2);
				dCombatManager.ManualSwitchNext(teamID2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to GameLogic.GameModules.CombatModule.DCombatManager.ManualSwitchNext!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualSwitch(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int teamID = Lua.xlua_tointeger(L, 2);
			int index = Lua.xlua_tointeger(L, 3);
			dCombatManager.ManualSwitch(teamID, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualAttack(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater player = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			objectTranslator.Get(L, 3, out ControlButton v);
			bool pressButton = Lua.lua_toboolean(L, 4);
			bool value = dCombatManager.ManualAttack(player, v, pressButton);
			Lua.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualMove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater player = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			objectTranslator.Get(L, 3, out Vector3 val);
			bool runSpeed = Lua.lua_toboolean(L, 4);
			dCombatManager.ManualMove(player, val, runSpeed);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualTurn(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater player = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			objectTranslator.Get(L, 3, out Vector3 val);
			dCombatManager.ManualTurn(player, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ManualStop(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombater player = (DCombater)objectTranslator.GetObject(L, 2, typeof(DCombater));
			dCombatManager.ManualStop(player);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetOfMyHit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			int in_skillAction = Lua.xlua_tointeger(L, 2);
			List<uint> targetOfMyHit = dCombatManager.GetTargetOfMyHit(in_skillAction);
			objectTranslator.Push(L, targetOfMyHit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWoodAnalysis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombaterAnalysis woodAnalysis = ((DCombatManager)objectTranslator.FastGetCSObj(L, 1)).GetWoodAnalysis();
			objectTranslator.Push(L, woodAnalysis);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateAnimBlend(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			uint in_remoteSerial = Lua.xlua_touint(L, 2);
			float in_deltaTime = (float)Lua.lua_tonumber(L, 3);
			dCombatManager.UpdateAnimBlend(in_remoteSerial, in_deltaTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreloadTeamEffectCache(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DCombatManager dCombatManager = (DCombatManager)objectTranslator.FastGetCSObj(L, 1);
			DCombatTeam in_ct = (DCombatTeam)objectTranslator.GetObject(L, 2, typeof(DCombatTeam));
			dCombatManager.PreloadTeamEffectCache(in_ct);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LevelID(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombatManager.LevelID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InFight(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushboolean(L, dCombatManager.InFight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_RandomNpcSpawnCounter(IntPtr L)
	{
		try
		{
			DCombatManager dCombatManager = (DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.xlua_pushinteger(L, dCombatManager.RandomNpcSpawnCounter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LevelID(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LevelID = Lua.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_RandomNpcSpawnCounter(IntPtr L)
	{
		try
		{
			((DCombatManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RandomNpcSpawnCounter = Lua.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
