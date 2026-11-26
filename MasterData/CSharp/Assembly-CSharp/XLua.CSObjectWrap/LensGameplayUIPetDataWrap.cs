using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIPetDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Lens.Gameplay.UI.PetData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 40, 64, 64);
		Utils.RegisterFunc(L, -3, "IsWorkPausing", _m_IsWorkPausing);
		Utils.RegisterFunc(L, -3, "Populate", _m_Populate);
		Utils.RegisterFunc(L, -3, "IsHomePetEntityWorkingInBuilding", _m_IsHomePetEntityWorkingInBuilding);
		Utils.RegisterFunc(L, -3, "IsWorking", _m_IsWorking);
		Utils.RegisterFunc(L, -3, "IsProducting", _m_IsProducting);
		Utils.RegisterFunc(L, -3, "IsWildWorking", _m_IsWildWorking);
		Utils.RegisterFunc(L, -3, "IsRest", _m_IsRest);
		Utils.RegisterFunc(L, -3, "IsInMountRoulette", _m_IsInMountRoulette);
		Utils.RegisterFunc(L, -3, "IsInCanteen", _m_IsInCanteen);
		Utils.RegisterFunc(L, -3, "GetGamePlayStatus", _m_GetGamePlayStatus);
		Utils.RegisterFunc(L, -3, "IsSpecialPet", _m_IsSpecialPet);
		Utils.RegisterFunc(L, -3, "GetIsSpecialPet", _m_GetIsSpecialPet);
		Utils.RegisterFunc(L, -3, "GetSpecialParam", _m_GetSpecialParam);
		Utils.RegisterFunc(L, -3, "HasFlashGene", _m_HasFlashGene);
		Utils.RegisterFunc(L, -3, "GetPetName", _m_GetPetName);
		Utils.RegisterFunc(L, -3, "PetCfgId", _m_PetCfgId);
		Utils.RegisterFunc(L, -3, "PetGuid", _m_PetGuid);
		Utils.RegisterFunc(L, -3, "PetLv", _m_PetLv);
		Utils.RegisterFunc(L, -3, "GetExp", _m_GetExp);
		Utils.RegisterFunc(L, -3, "PetCatchItemId", _m_PetCatchItemId);
		Utils.RegisterFunc(L, -3, "GetAutoWorkState", _m_GetAutoWorkState);
		Utils.RegisterFunc(L, -3, "PetFavorVal", _m_PetFavorVal);
		Utils.RegisterFunc(L, -3, "PetFavorLv", _m_PetFavorLv);
		Utils.RegisterFunc(L, -3, "GetDailyFavorInfo", _m_GetDailyFavorInfo);
		Utils.RegisterFunc(L, -3, "GetHeroId", _m_GetHeroId);
		Utils.RegisterFunc(L, -3, "GetIsTrial", _m_GetIsTrial);
		Utils.RegisterFunc(L, -3, "GetPetGrade", _m_GetPetGrade);
		Utils.RegisterFunc(L, -3, "GetPetAbilityAllAttriDecay", _m_GetPetAbilityAllAttriDecay);
		Utils.RegisterFunc(L, -3, "GetPetAbilityLimited", _m_GetPetAbilityLimited);
		Utils.RegisterFunc(L, -3, "GetNoAnnoyMinCatchForce", _m_GetNoAnnoyMinCatchForce);
		Utils.RegisterFunc(L, -3, "GetTargetAttributeComprehension", _m_GetTargetAttributeComprehension);
		Utils.RegisterFunc(L, -3, "GetLaborInfoList", _m_GetLaborInfoList);
		Utils.RegisterFunc(L, -3, "GetIsFreeWork", _m_GetIsFreeWork);
		Utils.RegisterFunc(L, -3, "GetIsStationLock", _m_GetIsStationLock);
		Utils.RegisterFunc(L, -3, "GetSatietyVal", _m_GetSatietyVal);
		Utils.RegisterFunc(L, -3, "GetWorkPause", _m_GetWorkPause);
		Utils.RegisterFunc(L, -3, "GetCanteenId", _m_GetCanteenId);
		Utils.RegisterFunc(L, -3, "GetWorkBuildingGuid", _m_GetWorkBuildingGuid);
		Utils.RegisterFunc(L, -3, "GetIsInHomeHub", _m_GetIsInHomeHub);
		Utils.RegisterFunc(L, -3, "GetMaxSatietyVal", _m_GetMaxSatietyVal);
		Utils.RegisterFunc(L, -2, "petName", _g_get_petName);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "feature", _g_get_feature);
		Utils.RegisterFunc(L, -2, "lv", _g_get_lv);
		Utils.RegisterFunc(L, -2, "configId", _g_get_configId);
		Utils.RegisterFunc(L, -2, "exp", _g_get_exp);
		Utils.RegisterFunc(L, -2, "rank", _g_get_rank);
		Utils.RegisterFunc(L, -2, "heroId", _g_get_heroId);
		Utils.RegisterFunc(L, -2, "isLock", _g_get_isLock);
		Utils.RegisterFunc(L, -2, "geneState", _g_get_geneState);
		Utils.RegisterFunc(L, -2, "urPos", _g_get_urPos);
		Utils.RegisterFunc(L, -2, "speed", _g_get_speed);
		Utils.RegisterFunc(L, -2, "workStatus", _g_get_workStatus);
		Utils.RegisterFunc(L, -2, "workHungry", _g_get_workHungry);
		Utils.RegisterFunc(L, -2, "workBuild", _g_get_workBuild);
		Utils.RegisterFunc(L, -2, "talentIds", _g_get_talentIds);
		Utils.RegisterFunc(L, -2, "capacityId", _g_get_capacityId);
		Utils.RegisterFunc(L, -2, "roulettePos", _g_get_roulettePos);
		Utils.RegisterFunc(L, -2, "satietyVal", _g_get_satietyVal);
		Utils.RegisterFunc(L, -2, "canteenId", _g_get_canteenId);
		Utils.RegisterFunc(L, -2, "workStartTime", _g_get_workStartTime);
		Utils.RegisterFunc(L, -2, "workPause", _g_get_workPause);
		Utils.RegisterFunc(L, -2, "boxId", _g_get_boxId);
		Utils.RegisterFunc(L, -2, "grade", _g_get_grade);
		Utils.RegisterFunc(L, -2, "special", _g_get_special);
		Utils.RegisterFunc(L, -2, "baseLv", _g_get_baseLv);
		Utils.RegisterFunc(L, -2, "catchItem", _g_get_catchItem);
		Utils.RegisterFunc(L, -2, "autoWorkState", _g_get_autoWorkState);
		Utils.RegisterFunc(L, -2, "stationTime", _g_get_stationTime);
		Utils.RegisterFunc(L, -2, "favorVal", _g_get_favorVal);
		Utils.RegisterFunc(L, -2, "favorLv", _g_get_favorLv);
		Utils.RegisterFunc(L, -2, "dailyFavorCountSyncTime", _g_get_dailyFavorCountSyncTime);
		Utils.RegisterFunc(L, -2, "dailyFavorCount", _g_get_dailyFavorCount);
		Utils.RegisterFunc(L, -2, "dailyFavorInfoList", _g_get_dailyFavorInfoList);
		Utils.RegisterFunc(L, -2, "type", _g_get_type);
		Utils.RegisterFunc(L, -2, "color", _g_get_color);
		Utils.RegisterFunc(L, -2, "cardIndex", _g_get_cardIndex);
		Utils.RegisterFunc(L, -2, "catchLevel", _g_get_catchLevel);
		Utils.RegisterFunc(L, -2, "enemyType", _g_get_enemyType);
		Utils.RegisterFunc(L, -2, "tourState", _g_get_tourState);
		Utils.RegisterFunc(L, -2, "colorMatId", _g_get_colorMatId);
		Utils.RegisterFunc(L, -2, "wearSkinId", _g_get_wearSkinId);
		Utils.RegisterFunc(L, -2, "paragliderDismountTime", _g_get_paragliderDismountTime);
		Utils.RegisterFunc(L, -2, "paragliderDismountStamina", _g_get_paragliderDismountStamina);
		Utils.RegisterFunc(L, -2, "canNotRelease", _g_get_canNotRelease);
		Utils.RegisterFunc(L, -2, "comprehension", _g_get_comprehension);
		Utils.RegisterFunc(L, -2, "skills", _g_get_skills);
		Utils.RegisterFunc(L, -2, "showBuildGuid", _g_get_showBuildGuid);
		Utils.RegisterFunc(L, -2, "geneInfos", _g_get_geneInfos);
		Utils.RegisterFunc(L, -2, "geneSkills", _g_get_geneSkills);
		Utils.RegisterFunc(L, -2, "inherentSkills", _g_get_inherentSkills);
		Utils.RegisterFunc(L, -2, "mountSkills", _g_get_mountSkills);
		Utils.RegisterFunc(L, -2, "petSlotInfo", _g_get_petSlotInfo);
		Utils.RegisterFunc(L, -2, "skillDic", _g_get_skillDic);
		Utils.RegisterFunc(L, -2, "attrInfoCollection", _g_get_attrInfoCollection);
		Utils.RegisterFunc(L, -2, "attrDict", _g_get_attrDict);
		Utils.RegisterFunc(L, -2, "geneAttrDict", _g_get_geneAttrDict);
		Utils.RegisterFunc(L, -2, "nonGeneAttrDict", _g_get_nonGeneAttrDict);
		Utils.RegisterFunc(L, -2, "attrModuleInfo", _g_get_attrModuleInfo);
		Utils.RegisterFunc(L, -2, "starSoulStage", _g_get_starSoulStage);
		Utils.RegisterFunc(L, -2, "starSoulNode", _g_get_starSoulNode);
		Utils.RegisterFunc(L, -2, "localAttrDict", _g_get_localAttrDict);
		Utils.RegisterFunc(L, -2, "attrDirty", _g_get_attrDirty);
		Utils.RegisterFunc(L, -2, "hasServerAttr", _g_get_hasServerAttr);
		Utils.RegisterFunc(L, -1, "petName", _s_set_petName);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "feature", _s_set_feature);
		Utils.RegisterFunc(L, -1, "lv", _s_set_lv);
		Utils.RegisterFunc(L, -1, "configId", _s_set_configId);
		Utils.RegisterFunc(L, -1, "exp", _s_set_exp);
		Utils.RegisterFunc(L, -1, "rank", _s_set_rank);
		Utils.RegisterFunc(L, -1, "heroId", _s_set_heroId);
		Utils.RegisterFunc(L, -1, "isLock", _s_set_isLock);
		Utils.RegisterFunc(L, -1, "geneState", _s_set_geneState);
		Utils.RegisterFunc(L, -1, "urPos", _s_set_urPos);
		Utils.RegisterFunc(L, -1, "speed", _s_set_speed);
		Utils.RegisterFunc(L, -1, "workStatus", _s_set_workStatus);
		Utils.RegisterFunc(L, -1, "workHungry", _s_set_workHungry);
		Utils.RegisterFunc(L, -1, "workBuild", _s_set_workBuild);
		Utils.RegisterFunc(L, -1, "talentIds", _s_set_talentIds);
		Utils.RegisterFunc(L, -1, "capacityId", _s_set_capacityId);
		Utils.RegisterFunc(L, -1, "roulettePos", _s_set_roulettePos);
		Utils.RegisterFunc(L, -1, "satietyVal", _s_set_satietyVal);
		Utils.RegisterFunc(L, -1, "canteenId", _s_set_canteenId);
		Utils.RegisterFunc(L, -1, "workStartTime", _s_set_workStartTime);
		Utils.RegisterFunc(L, -1, "workPause", _s_set_workPause);
		Utils.RegisterFunc(L, -1, "boxId", _s_set_boxId);
		Utils.RegisterFunc(L, -1, "grade", _s_set_grade);
		Utils.RegisterFunc(L, -1, "special", _s_set_special);
		Utils.RegisterFunc(L, -1, "baseLv", _s_set_baseLv);
		Utils.RegisterFunc(L, -1, "catchItem", _s_set_catchItem);
		Utils.RegisterFunc(L, -1, "autoWorkState", _s_set_autoWorkState);
		Utils.RegisterFunc(L, -1, "stationTime", _s_set_stationTime);
		Utils.RegisterFunc(L, -1, "favorVal", _s_set_favorVal);
		Utils.RegisterFunc(L, -1, "favorLv", _s_set_favorLv);
		Utils.RegisterFunc(L, -1, "dailyFavorCountSyncTime", _s_set_dailyFavorCountSyncTime);
		Utils.RegisterFunc(L, -1, "dailyFavorCount", _s_set_dailyFavorCount);
		Utils.RegisterFunc(L, -1, "dailyFavorInfoList", _s_set_dailyFavorInfoList);
		Utils.RegisterFunc(L, -1, "type", _s_set_type);
		Utils.RegisterFunc(L, -1, "color", _s_set_color);
		Utils.RegisterFunc(L, -1, "cardIndex", _s_set_cardIndex);
		Utils.RegisterFunc(L, -1, "catchLevel", _s_set_catchLevel);
		Utils.RegisterFunc(L, -1, "enemyType", _s_set_enemyType);
		Utils.RegisterFunc(L, -1, "tourState", _s_set_tourState);
		Utils.RegisterFunc(L, -1, "colorMatId", _s_set_colorMatId);
		Utils.RegisterFunc(L, -1, "wearSkinId", _s_set_wearSkinId);
		Utils.RegisterFunc(L, -1, "paragliderDismountTime", _s_set_paragliderDismountTime);
		Utils.RegisterFunc(L, -1, "paragliderDismountStamina", _s_set_paragliderDismountStamina);
		Utils.RegisterFunc(L, -1, "canNotRelease", _s_set_canNotRelease);
		Utils.RegisterFunc(L, -1, "comprehension", _s_set_comprehension);
		Utils.RegisterFunc(L, -1, "skills", _s_set_skills);
		Utils.RegisterFunc(L, -1, "showBuildGuid", _s_set_showBuildGuid);
		Utils.RegisterFunc(L, -1, "geneInfos", _s_set_geneInfos);
		Utils.RegisterFunc(L, -1, "geneSkills", _s_set_geneSkills);
		Utils.RegisterFunc(L, -1, "inherentSkills", _s_set_inherentSkills);
		Utils.RegisterFunc(L, -1, "mountSkills", _s_set_mountSkills);
		Utils.RegisterFunc(L, -1, "petSlotInfo", _s_set_petSlotInfo);
		Utils.RegisterFunc(L, -1, "skillDic", _s_set_skillDic);
		Utils.RegisterFunc(L, -1, "attrInfoCollection", _s_set_attrInfoCollection);
		Utils.RegisterFunc(L, -1, "attrDict", _s_set_attrDict);
		Utils.RegisterFunc(L, -1, "geneAttrDict", _s_set_geneAttrDict);
		Utils.RegisterFunc(L, -1, "nonGeneAttrDict", _s_set_nonGeneAttrDict);
		Utils.RegisterFunc(L, -1, "attrModuleInfo", _s_set_attrModuleInfo);
		Utils.RegisterFunc(L, -1, "starSoulStage", _s_set_starSoulStage);
		Utils.RegisterFunc(L, -1, "starSoulNode", _s_set_starSoulNode);
		Utils.RegisterFunc(L, -1, "localAttrDict", _s_set_localAttrDict);
		Utils.RegisterFunc(L, -1, "attrDirty", _s_set_attrDirty);
		Utils.RegisterFunc(L, -1, "hasServerAttr", _s_set_hasServerAttr);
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
			if (LuaRef.lua_gettop(L) == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				Lens.Gameplay.UI.PetData o = new Lens.Gameplay.UI.PetData(LuaRef.lua_touint64(L, 2));
				objectTranslator.Push(L, o);
				return 1;
			}
			if (LuaRef.lua_gettop(L) == 2 && objectTranslator.Assignable<Lens.Gameplay.UI.PetData>(L, 2))
			{
				Lens.Gameplay.UI.PetData o2 = new Lens.Gameplay.UI.PetData((Lens.Gameplay.UI.PetData)objectTranslator.GetObject(L, 2, typeof(Lens.Gameplay.UI.PetData)));
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWorkPausing(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsWorkPausing();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Populate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HeroAttrInfo>(L, 2))
			{
				HeroAttrInfo petInfo = (HeroAttrInfo)objectTranslator.GetObject(L, 2, typeof(HeroAttrInfo));
				petData.Populate(petInfo);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<PetAttrInfo>(L, 2))
			{
				PetAttrInfo petInfo2 = (PetAttrInfo)objectTranslator.GetObject(L, 2, typeof(PetAttrInfo));
				petData.Populate(petInfo2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<PetbaseInfo>(L, 2))
			{
				PetbaseInfo petBaseInfo = (PetbaseInfo)objectTranslator.GetObject(L, 2, typeof(PetbaseInfo));
				petData.Populate(petBaseInfo);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetData.Populate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHomePetEntityWorkingInBuilding(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsHomePetEntityWorkingInBuilding();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWorking(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsWorking();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsProducting(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsProducting();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsWildWorking(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsWildWorking();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRest(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRest();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInMountRoulette(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInMountRoulette();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInCanteen(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInCanteen();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGamePlayStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetState gamePlayStatus = ((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).GetGamePlayStatus();
			objectTranslator.Push(L, gamePlayStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSpecialPet(IntPtr L)
	{
		try
		{
			uint value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsSpecialPet();
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsSpecialPet(IntPtr L)
	{
		try
		{
			bool isSpecialPet = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsSpecialPet();
			LuaRef.lua_pushboolean(L, isSpecialPet);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSpecialParam(IntPtr L)
	{
		try
		{
			int specialParam = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSpecialParam();
			LuaRef.xlua_pushinteger(L, specialParam);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasFlashGene(IntPtr L)
	{
		try
		{
			bool value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).HasFlashGene();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetName(IntPtr L)
	{
		try
		{
			string petName = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPetName();
			Lua.lua_pushstring(L, petName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetCfgId(IntPtr L)
	{
		try
		{
			int value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetCfgId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetGuid(IntPtr L)
	{
		try
		{
			ulong n = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetGuid();
			LuaRef.lua_pushuint64(L, n);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetLv(IntPtr L)
	{
		try
		{
			int value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetLv();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetExp(IntPtr L)
	{
		try
		{
			uint exp = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetExp();
			LuaRef.xlua_pushuint(L, exp);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetCatchItemId(IntPtr L)
	{
		try
		{
			uint value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetCatchItemId();
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAutoWorkState(IntPtr L)
	{
		try
		{
			uint autoWorkState = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetAutoWorkState();
			LuaRef.xlua_pushuint(L, autoWorkState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetFavorVal(IntPtr L)
	{
		try
		{
			uint value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetFavorVal();
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetFavorLv(IntPtr L)
	{
		try
		{
			uint value = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PetFavorLv();
			LuaRef.xlua_pushuint(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDailyFavorInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			int sourceType = LuaRef.xlua_tointeger(L, 2);
			DailyFavorInfo dailyFavorInfo = petData.GetDailyFavorInfo(sourceType);
			objectTranslator.Push(L, dailyFavorInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroId(IntPtr L)
	{
		try
		{
			ulong heroId = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHeroId();
			LuaRef.lua_pushuint64(L, heroId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsTrial(IntPtr L)
	{
		try
		{
			bool isTrial = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsTrial();
			LuaRef.lua_pushboolean(L, isTrial);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetGrade(IntPtr L)
	{
		try
		{
			uint petGrade = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPetGrade();
			LuaRef.xlua_pushuint(L, petGrade);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetAbilityAllAttriDecay(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<long?>(L, 2))
			{
				objectTranslator.Get(L, 2, out long? v);
				int petAbilityAllAttriDecay = petData.GetPetAbilityAllAttriDecay(v);
				LuaRef.xlua_pushinteger(L, petAbilityAllAttriDecay);
				return 1;
			}
			if (num == 1)
			{
				int petAbilityAllAttriDecay2 = petData.GetPetAbilityAllAttriDecay();
				LuaRef.xlua_pushinteger(L, petAbilityAllAttriDecay2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.PetData.GetPetAbilityAllAttriDecay!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetAbilityLimited(IntPtr L)
	{
		try
		{
			bool petAbilityLimited = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetPetAbilityLimited();
			LuaRef.lua_pushboolean(L, petAbilityLimited);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNoAnnoyMinCatchForce(IntPtr L)
	{
		try
		{
			int noAnnoyMinCatchForce = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetNoAnnoyMinCatchForce();
			LuaRef.xlua_pushinteger(L, noAnnoyMinCatchForce);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTargetAttributeComprehension(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			uint attrEnumNum = LuaRef.xlua_touint(L, 2);
			Comprehension targetAttributeComprehension = petData.GetTargetAttributeComprehension(attrEnumNum);
			objectTranslator.Push(L, targetAttributeComprehension);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLaborInfoList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<laborInfo> laborInfoList = ((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).GetLaborInfoList();
			objectTranslator.Push(L, laborInfoList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsFreeWork(IntPtr L)
	{
		try
		{
			bool isFreeWork = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsFreeWork();
			LuaRef.lua_pushboolean(L, isFreeWork);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsStationLock(IntPtr L)
	{
		try
		{
			bool isStationLock = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsStationLock();
			LuaRef.lua_pushboolean(L, isStationLock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSatietyVal(IntPtr L)
	{
		try
		{
			uint satietyVal = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetSatietyVal();
			LuaRef.xlua_pushuint(L, satietyVal);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorkPause(IntPtr L)
	{
		try
		{
			bool workPause = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWorkPause();
			LuaRef.lua_pushboolean(L, workPause);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanteenId(IntPtr L)
	{
		try
		{
			uint canteenId = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetCanteenId();
			LuaRef.xlua_pushuint(L, canteenId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorkBuildingGuid(IntPtr L)
	{
		try
		{
			uint workBuildingGuid = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWorkBuildingGuid();
			LuaRef.xlua_pushuint(L, workBuildingGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsInHomeHub(IntPtr L)
	{
		try
		{
			bool isInHomeHub = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsInHomeHub();
			LuaRef.lua_pushboolean(L, isInHomeHub);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMaxSatietyVal(IntPtr L)
	{
		try
		{
			int maxSatietyVal = ((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetMaxSatietyVal();
			LuaRef.xlua_pushinteger(L, maxSatietyVal);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petName(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, petData.petName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_guid(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, petData.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_feature(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.feature);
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
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.lv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_configId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.configId);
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
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.exp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rank(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.rank);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, petData.heroId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLock(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.isLock);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_geneState(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.geneState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_urPos(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.urPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_speed(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.speed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_workStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.workStatus);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_workHungry(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.workHungry);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_workBuild(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.workBuild);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_talentIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.talentIds);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_capacityId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.capacityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_roulettePos(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.roulettePos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_satietyVal(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.satietyVal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canteenId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.canteenId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_workStartTime(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.workStartTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_workPause(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.workPause);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_boxId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.boxId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_grade(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.grade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_special(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.special);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseLv(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.baseLv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchItem(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.catchItem);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_autoWorkState(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.autoWorkState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stationTime(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.stationTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_favorVal(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.favorVal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_favorLv(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.favorLv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dailyFavorCountSyncTime(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, petData.dailyFavorCountSyncTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dailyFavorCount(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.dailyFavorCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dailyFavorInfoList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.dailyFavorInfoList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_type(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.type);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_color(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.color);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cardIndex(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.cardIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_catchLevel(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.catchLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enemyType(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.enemyType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tourState(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.tourState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_colorMatId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.colorMatId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_wearSkinId(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.wearSkinId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_paragliderDismountTime(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, petData.paragliderDismountTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_paragliderDismountStamina(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, petData.paragliderDismountStamina);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canNotRelease(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.canNotRelease);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_comprehension(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.comprehension);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.skills);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_showBuildGuid(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, petData.showBuildGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_geneInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.geneInfos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_geneSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.geneSkills);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_inherentSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.inherentSkills);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.mountSkills);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petSlotInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.petSlotInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.skillDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attrInfoCollection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.attrInfoCollection);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.attrDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_geneAttrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.geneAttrDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_nonGeneAttrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.nonGeneAttrDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attrModuleInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.attrModuleInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_starSoulStage(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.starSoulStage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_starSoulNode(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, petData.starSoulNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_localAttrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, petData.localAttrDict);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attrDirty(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.attrDirty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hasServerAttr(IntPtr L)
	{
		try
		{
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, petData.hasServerAttr);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petName(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petName = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_feature(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).feature = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lv(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lv = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_configId(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).configId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_exp(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).exp = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rank(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rank = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroId(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).heroId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLock(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isLock = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_geneState(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).geneState = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_urPos(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).urPos = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_speed(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speed = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_workStatus(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PetStationedWorkStatusType v);
			petData.workStatus = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_workHungry(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).workHungry = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_workBuild(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).workBuild = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_talentIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).talentIds = (List<uint>)objectTranslator.GetObject(L, 2, typeof(List<uint>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_capacityId(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).capacityId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_roulettePos(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).roulettePos = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_satietyVal(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).satietyVal = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_canteenId(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).canteenId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_workStartTime(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).workStartTime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_workPause(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).workPause = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_boxId(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).boxId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_grade(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).grade = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_special(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Lens.Gameplay.UI.PetData petData = (Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out PetSpecialType v);
			petData.special = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_baseLv(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).baseLv = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_catchItem(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).catchItem = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_autoWorkState(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).autoWorkState = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_stationTime(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).stationTime = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_favorVal(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).favorVal = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_favorLv(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).favorLv = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dailyFavorCountSyncTime(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dailyFavorCountSyncTime = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dailyFavorCount(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dailyFavorCount = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dailyFavorInfoList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).dailyFavorInfoList = (List<DailyFavorInfo>)objectTranslator.GetObject(L, 2, typeof(List<DailyFavorInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_type(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).type = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_color(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).color = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cardIndex(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).cardIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_catchLevel(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).catchLevel = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_enemyType(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).enemyType = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_tourState(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).tourState = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_colorMatId(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).colorMatId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_wearSkinId(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).wearSkinId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_paragliderDismountTime(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).paragliderDismountTime = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_paragliderDismountStamina(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).paragliderDismountStamina = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_canNotRelease(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).canNotRelease = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_comprehension(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).comprehension = (List<Comprehension>)objectTranslator.GetObject(L, 2, typeof(List<Comprehension>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).skills = (List<PetSkillInfo>)objectTranslator.GetObject(L, 2, typeof(List<PetSkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_showBuildGuid(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).showBuildGuid = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_geneInfos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).geneInfos = (List<CNewGeneInfo>)objectTranslator.GetObject(L, 2, typeof(List<CNewGeneInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_geneSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).geneSkills = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_inherentSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).inherentSkills = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).mountSkills = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petSlotInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).petSlotInfo = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).skillDic = (Dictionary<int, int>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attrInfoCollection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).attrInfoCollection = (AttrInfoCollectionData)objectTranslator.GetObject(L, 2, typeof(AttrInfoCollectionData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).attrDict = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_geneAttrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).geneAttrDict = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_nonGeneAttrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).nonGeneAttrDict = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attrModuleInfo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).attrModuleInfo = (AttrModuleInfo)objectTranslator.GetObject(L, 2, typeof(AttrModuleInfo));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_starSoulStage(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).starSoulStage = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_starSoulNode(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).starSoulNode = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_localAttrDict(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Lens.Gameplay.UI.PetData)objectTranslator.FastGetCSObj(L, 1)).localAttrDict = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_attrDirty(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).attrDirty = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hasServerAttr(IntPtr L)
	{
		try
		{
			((Lens.Gameplay.UI.PetData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).hasServerAttr = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
