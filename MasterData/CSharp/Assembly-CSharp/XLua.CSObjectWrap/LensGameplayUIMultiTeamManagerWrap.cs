using System;
using System.Collections.Generic;
using Lens.Gameplay.UI;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIMultiTeamManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(MultiTeamManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 36, 0, 0);
		Utils.RegisterFunc(L, -4, "ReqCreateTeam", _m_ReqCreateTeam_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetShowBossHp", _m_SetShowBossHp_xlua_st_);
		Utils.RegisterFunc(L, -4, "MatchTeam", _m_MatchTeam_xlua_st_);
		Utils.RegisterFunc(L, -4, "InviteMember", _m_InviteMember_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInMultiTeam", _m_IsInMultiTeam_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnterTeam", _m_EnterTeam_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllPlayersData", _m_GetAllPlayersData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDungeonId", _m_GetDungeonId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMatchingId", _m_GetMatchingId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTeamMemberCount", _m_GetTeamMemberCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTeamMemberReadyCount", _m_GetTeamMemberReadyCount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLimiteEntrust", _m_GetLimiteEntrust_xlua_st_);
		Utils.RegisterFunc(L, -4, "PostReadyRequest", _m_PostReadyRequest_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeReady", _m_ChangeReady_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnterDungeon", _m_EnterDungeon_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeUIState", _m_ChangeUIState_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqChangeCurDungeon", _m_ReqChangeCurDungeon_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllTeamMemberPlayerId", _m_GetAllTeamMemberPlayerId_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartTimer", _m_StartTimer_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddSelfRemoveTimer", _m_AddSelfRemoveTimer_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsExitTimer", _m_IsExitTimer_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveTimerCallBack", _m_RemoveTimerCallBack_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartExitTimer", _m_StartExitTimer_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddEventTimer", _m_AddEventTimer_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveEventTimer", _m_RemoveEventTimer_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsTeamMember", _m_IsTeamMember_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsMatching", _m_GetIsMatching_xlua_st_);
		Utils.RegisterFunc(L, -4, "ReqLeaderChange", _m_ReqLeaderChange_xlua_st_);
		Utils.RegisterFunc(L, -4, "KickOutTeam", _m_KickOutTeam_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayTimeLenSec", _m_GetPlayTimeLenSec_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearTimer", _m_ClearTimer_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSelfTeamData", _m_GetSelfTeamData_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckPageMultiTeamFormation", _m_CheckPageMultiTeamFormation_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEntrustData", _m_GetEntrustData_xlua_st_);
		Utils.RegisterFunc(L, -4, "isMultiBattleTeam", _m_isMultiBattleTeam_xlua_st_);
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
				MultiTeamManager o = new MultiTeamManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.MultiTeamManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqCreateTeam_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.ReqCreateTeam(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetShowBossHp_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.SetShowBossHp(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MatchTeam_xlua_st_(IntPtr L)
	{
		try
		{
			bool start = LuaRef.lua_toboolean(L, 1);
			int levelId = LuaRef.xlua_tointeger(L, 2);
			MultiTeamManager.MatchTeam(start, levelId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InviteMember_xlua_st_(IntPtr L)
	{
		try
		{
			int id = LuaRef.xlua_tointeger(L, 1);
			int pos = LuaRef.xlua_tointeger(L, 2);
			MultiTeamManager.InviteMember(id, pos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInMultiTeam_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MultiTeamManager.IsInMultiTeam();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterTeam_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.EnterTeam(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllPlayersData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultTeamNumData allPlayersData = MultiTeamManager.GetAllPlayersData(LuaRef.xlua_touint(L, 1));
			objectTranslator.Push(L, allPlayersData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDungeonId_xlua_st_(IntPtr L)
	{
		try
		{
			int dungeonId = MultiTeamManager.GetDungeonId();
			LuaRef.xlua_pushinteger(L, dungeonId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMatchingId_xlua_st_(IntPtr L)
	{
		try
		{
			int matchingId = MultiTeamManager.GetMatchingId();
			LuaRef.xlua_pushinteger(L, matchingId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTeamMemberCount_xlua_st_(IntPtr L)
	{
		try
		{
			int teamMemberCount = MultiTeamManager.GetTeamMemberCount();
			LuaRef.xlua_pushinteger(L, teamMemberCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTeamMemberReadyCount_xlua_st_(IntPtr L)
	{
		try
		{
			int teamMemberReadyCount = MultiTeamManager.GetTeamMemberReadyCount();
			LuaRef.xlua_pushinteger(L, teamMemberReadyCount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLimiteEntrust_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> limiteEntrust = MultiTeamManager.GetLimiteEntrust();
			objectTranslator.Push(L, limiteEntrust);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PostReadyRequest_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.PostReadyRequest();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeReady_xlua_st_(IntPtr L)
	{
		try
		{
			int playerId = LuaRef.xlua_tointeger(L, 1);
			bool isReady = LuaRef.lua_toboolean(L, 2);
			MultiTeamManager.ChangeReady(playerId, isReady);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterDungeon_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.EnterDungeon(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeUIState_xlua_st_(IntPtr L)
	{
		try
		{
			bool isOpen = LuaRef.lua_toboolean(L, 1);
			int state = LuaRef.xlua_tointeger(L, 2);
			MultiTeamManager.ChangeUIState(isOpen, state);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqChangeCurDungeon_xlua_st_(IntPtr L)
	{
		try
		{
			int dungeonId = LuaRef.xlua_tointeger(L, 1);
			bool isAsk = LuaRef.lua_toboolean(L, 2);
			MultiTeamManager.ReqChangeCurDungeon(dungeonId, isAsk);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllTeamMemberPlayerId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> allTeamMemberPlayerId = MultiTeamManager.GetAllTeamMemberPlayerId();
			objectTranslator.Push(L, allTeamMemberPlayerId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartTimer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string name = Lua.lua_tostring(L, 1);
			int interval = LuaRef.xlua_tointeger(L, 2);
			Action callback = objectTranslator.GetDelegate<Action>(L, 3);
			int repeatCount = LuaRef.xlua_tointeger(L, 4);
			int startCount = LuaRef.xlua_tointeger(L, 5);
			bool isIncrement = LuaRef.lua_toboolean(L, 6);
			bool immediateExecute = LuaRef.lua_toboolean(L, 7);
			MultiTeamManager.StartTimer(name, interval, callback, repeatCount, startCount, isIncrement, immediateExecute);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddSelfRemoveTimer_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.AddSelfRemoveTimer(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsExitTimer_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MultiTeamManager.IsExitTimer(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTimerCallBack_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.RemoveTimerCallBack(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartExitTimer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string name = Lua.lua_tostring(L, 1);
			Action callback = objectTranslator.GetDelegate<Action>(L, 2);
			MultiTeamManager.StartExitTimer(name, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEventTimer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string eventName = Lua.lua_tostring(L, 1);
			Action<float> callback = objectTranslator.GetDelegate<Action<float>>(L, 2);
			MultiTeamManager.AddEventTimer(eventName, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEventTimer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string eventName = Lua.lua_tostring(L, 1);
			Action<float> callback = objectTranslator.GetDelegate<Action<float>>(L, 2);
			MultiTeamManager.RemoveEventTimer(eventName, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsTeamMember_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MultiTeamManager.IsTeamMember(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsMatching_xlua_st_(IntPtr L)
	{
		try
		{
			bool isMatching = MultiTeamManager.GetIsMatching();
			LuaRef.lua_pushboolean(L, isMatching);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqLeaderChange_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.ReqLeaderChange(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_KickOutTeam_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.KickOutTeam(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayTimeLenSec_xlua_st_(IntPtr L)
	{
		try
		{
			int playTimeLenSec = MultiTeamManager.GetPlayTimeLenSec();
			LuaRef.xlua_pushinteger(L, playTimeLenSec);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearTimer_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.ClearTimer(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSelfTeamData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MultTeamNumData selfTeamData = MultiTeamManager.GetSelfTeamData();
			objectTranslator.Push(L, selfTeamData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPageMultiTeamFormation_xlua_st_(IntPtr L)
	{
		try
		{
			MultiTeamManager.CheckPageMultiTeamFormation(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEntrustData_xlua_st_(IntPtr L)
	{
		try
		{
			uint entrustData = MultiTeamManager.GetEntrustData(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushuint(L, entrustData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_isMultiBattleTeam_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = MultiTeamManager.isMultiBattleTeam();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
