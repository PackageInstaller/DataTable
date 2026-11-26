using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.BattleSimulator;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBattleSimulatorBattleTeamWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BattleTeam);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 30, 5, 4);
		Utils.RegisterFunc(L, -3, "SaveData", _m_SaveData);
		Utils.RegisterFunc(L, -3, "GetCSPetData", _m_GetCSPetData);
		Utils.RegisterFunc(L, -3, "GetSelectHeroList", _m_GetSelectHeroList);
		Utils.RegisterFunc(L, -3, "SetTeamInfo", _m_SetTeamInfo);
		Utils.RegisterFunc(L, -3, "SetHeroTemplateLevelId", _m_SetHeroTemplateLevelId);
		Utils.RegisterFunc(L, -3, "SetHeroGrade", _m_SetHeroGrade);
		Utils.RegisterFunc(L, -3, "SetPetTemplateLevelId", _m_SetPetTemplateLevelId);
		Utils.RegisterFunc(L, -3, "GetHeroSimulateDataByConfigId", _m_GetHeroSimulateDataByConfigId);
		Utils.RegisterFunc(L, -3, "GetPetIdByTeamIndex", _m_GetPetIdByTeamIndex);
		Utils.RegisterFunc(L, -3, "GetHeroIdByTeamIndex", _m_GetHeroIdByTeamIndex);
		Utils.RegisterFunc(L, -3, "GetHeroIndexByHeroId", _m_GetHeroIndexByHeroId);
		Utils.RegisterFunc(L, -3, "GetPetSkillList", _m_GetPetSkillList);
		Utils.RegisterFunc(L, -3, "GetPetSmallSkillList", _m_GetPetSmallSkillList);
		Utils.RegisterFunc(L, -3, "SetPetSmallSkill", _m_SetPetSmallSkill);
		Utils.RegisterFunc(L, -3, "SetPetSkill", _m_SetPetSkill);
		Utils.RegisterFunc(L, -3, "GetSignSkillList", _m_GetSignSkillList);
		Utils.RegisterFunc(L, -3, "RemoveSkill", _m_RemoveSkill);
		Utils.RegisterFunc(L, -3, "RemoveSmallSkill", _m_RemoveSmallSkill);
		Utils.RegisterFunc(L, -3, "SetFPropertySkill", _m_SetFPropertySkill);
		Utils.RegisterFunc(L, -3, "GetFPropertySkill", _m_GetFPropertySkill);
		Utils.RegisterFunc(L, -3, "GetFPropertySkillByPetId", _m_GetFPropertySkillByPetId);
		Utils.RegisterFunc(L, -3, "RemoveFPropertySkill", _m_RemoveFPropertySkill);
		Utils.RegisterFunc(L, -3, "SetRPropertySkill", _m_SetRPropertySkill);
		Utils.RegisterFunc(L, -3, "GetRPropertySkill", _m_GetRPropertySkill);
		Utils.RegisterFunc(L, -3, "GetRPropertySkillByPetId", _m_GetRPropertySkillByPetId);
		Utils.RegisterFunc(L, -3, "RemoveRPropertySkill", _m_RemoveRPropertySkill);
		Utils.RegisterFunc(L, -3, "SetMountPropertySkill", _m_SetMountPropertySkill);
		Utils.RegisterFunc(L, -3, "GetMountPropertySkill", _m_GetMountPropertySkill);
		Utils.RegisterFunc(L, -3, "GetMountPropertySkillByPetId", _m_GetMountPropertySkillByPetId);
		Utils.RegisterFunc(L, -3, "RemoveMountPropertySkill", _m_RemoveMountPropertySkill);
		Utils.RegisterFunc(L, -2, "currentTeam", _g_get_currentTeam);
		Utils.RegisterFunc(L, -2, "controlId", _g_get_controlId);
		Utils.RegisterFunc(L, -2, "skillMove", _g_get_skillMove);
		Utils.RegisterFunc(L, -2, "heroSlotChange", _g_get_heroSlotChange);
		Utils.RegisterFunc(L, -2, "petCommonSkill", _g_get_petCommonSkill);
		Utils.RegisterFunc(L, -1, "controlId", _s_set_controlId);
		Utils.RegisterFunc(L, -1, "skillMove", _s_set_skillMove);
		Utils.RegisterFunc(L, -1, "heroSlotChange", _s_set_heroSlotChange);
		Utils.RegisterFunc(L, -1, "petCommonSkill", _s_set_petCommonSkill);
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
				BattleTeam o = new BattleTeam();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BattleSimulator.BattleTeam constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SaveData(IntPtr L)
	{
		try
		{
			((BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).SaveData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCSPetData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int heroId = LuaRef.xlua_tointeger(L, 2);
			InjectData.PetData cSPetData = battleTeam.GetCSPetData(heroId);
			objectTranslator.Push(L, cSPetData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSelectHeroList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<TeamHeroData> selectHeroList = ((BattleTeam)objectTranslator.FastGetCSObj(L, 1)).GetSelectHeroList();
			objectTranslator.Push(L, selectHeroList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTeamInfo(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int petId = LuaRef.xlua_tointeger(L, 3);
			int heroId = LuaRef.xlua_tointeger(L, 4);
			battleTeam.SetTeamInfo(index, petId, heroId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroTemplateLevelId(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int templateId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetHeroTemplateLevelId(index, templateId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroGrade(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int grade = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetHeroGrade(index, grade);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetTemplateLevelId(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int templateId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetPetTemplateLevelId(index, templateId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroSimulateDataByConfigId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			TeamHeroData heroSimulateDataByConfigId = battleTeam.GetHeroSimulateDataByConfigId(configId);
			objectTranslator.Push(L, heroSimulateDataByConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetIdByTeamIndex(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int petIdByTeamIndex = battleTeam.GetPetIdByTeamIndex(index);
			LuaRef.xlua_pushinteger(L, petIdByTeamIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroIdByTeamIndex(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int heroIdByTeamIndex = battleTeam.GetHeroIdByTeamIndex(index);
			LuaRef.xlua_pushinteger(L, heroIdByTeamIndex);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroIndexByHeroId(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int heroId = LuaRef.xlua_tointeger(L, 2);
			int heroIndexByHeroId = battleTeam.GetHeroIndexByHeroId(heroId);
			LuaRef.xlua_pushinteger(L, heroIndexByHeroId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			List<int> petSkillList = battleTeam.GetPetSkillList(index);
			objectTranslator.Push(L, petSkillList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetSmallSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			List<int> petSmallSkillList = battleTeam.GetPetSmallSkillList(index);
			objectTranslator.Push(L, petSmallSkillList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetSmallSkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetPetSmallSkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPetSkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetPetSkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSignSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			List<int> signSkillList = battleTeam.GetSignSkillList(index);
			objectTranslator.Push(L, signSkillList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.RemoveSkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveSmallSkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.RemoveSmallSkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFPropertySkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetFPropertySkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFPropertySkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			List<int> fPropertySkill = battleTeam.GetFPropertySkill(index);
			objectTranslator.Push(L, fPropertySkill);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFPropertySkillByPetId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int petId = LuaRef.xlua_tointeger(L, 2);
			List<int> fPropertySkillByPetId = battleTeam.GetFPropertySkillByPetId(petId);
			objectTranslator.Push(L, fPropertySkillByPetId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveFPropertySkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.RemoveFPropertySkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRPropertySkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetRPropertySkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRPropertySkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			List<int> rPropertySkill = battleTeam.GetRPropertySkill(index);
			objectTranslator.Push(L, rPropertySkill);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRPropertySkillByPetId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int petId = LuaRef.xlua_tointeger(L, 2);
			List<int> rPropertySkillByPetId = battleTeam.GetRPropertySkillByPetId(petId);
			objectTranslator.Push(L, rPropertySkillByPetId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveRPropertySkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.RemoveRPropertySkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMountPropertySkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.SetMountPropertySkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountPropertySkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			List<int> mountPropertySkill = battleTeam.GetMountPropertySkill(index);
			objectTranslator.Push(L, mountPropertySkill);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountPropertySkillByPetId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			int petId = LuaRef.xlua_tointeger(L, 2);
			List<int> mountPropertySkillByPetId = battleTeam.GetMountPropertySkillByPetId(petId);
			objectTranslator.Push(L, mountPropertySkillByPetId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveMountPropertySkill(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			int skillId = LuaRef.xlua_tointeger(L, 3);
			battleTeam.RemoveMountPropertySkill(index, skillId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentTeam(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleTeam.currentTeam);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controlId(IntPtr L)
	{
		try
		{
			BattleTeam battleTeam = (BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, battleTeam.controlId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillMove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleTeam.skillMove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroSlotChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleTeam.heroSlotChange);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petCommonSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleTeam battleTeam = (BattleTeam)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, battleTeam.petCommonSkill);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_controlId(IntPtr L)
	{
		try
		{
			((BattleTeam)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).controlId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillMove(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BattleTeam)objectTranslator.FastGetCSObj(L, 1)).skillMove = objectTranslator.GetDelegate<Action<int, int>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroSlotChange(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BattleTeam)objectTranslator.FastGetCSObj(L, 1)).heroSlotChange = objectTranslator.GetDelegate<Action<int>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petCommonSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BattleTeam)objectTranslator.FastGetCSObj(L, 1)).petCommonSkill = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
