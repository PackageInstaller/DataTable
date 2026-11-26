using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleHeroDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Azur.Gameplay.PlayerModule.HeroData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 10, 35, 33);
		Utils.RegisterFunc(L, -3, "GetIsTrialHero", _m_GetIsTrialHero);
		Utils.RegisterFunc(L, -3, "GetIsNormalHero", _m_GetIsNormalHero);
		Utils.RegisterFunc(L, -3, "SetConfigIds", _m_SetConfigIds);
		Utils.RegisterFunc(L, -3, "GetWearPet", _m_GetWearPet);
		Utils.RegisterFunc(L, -3, "GetRankReward", _m_GetRankReward);
		Utils.RegisterFunc(L, -3, "GetAttrInfoes", _m_GetAttrInfoes);
		Utils.RegisterFunc(L, -3, "GetCloneAttrInfoDic", _m_GetCloneAttrInfoDic);
		Utils.RegisterFunc(L, -3, "GetCloneSkillLevel", _m_GetCloneSkillLevel);
		Utils.RegisterFunc(L, -3, "Populate", _m_Populate);
		Utils.RegisterFunc(L, -3, "ClearDynamicData", _m_ClearDynamicData);
		Utils.RegisterFunc(L, -2, "attrInfoDic", _g_get_attrInfoDic);
		Utils.RegisterFunc(L, -2, "displayAttrInfoDic", _g_get_displayAttrInfoDic);
		Utils.RegisterFunc(L, -2, "guid", _g_get_guid);
		Utils.RegisterFunc(L, -2, "serverConfigId", _g_get_serverConfigId);
		Utils.RegisterFunc(L, -2, "configId", _g_get_configId);
		Utils.RegisterFunc(L, -2, "clothingId", _g_get_clothingId);
		Utils.RegisterFunc(L, -2, "lv", _g_get_lv);
		Utils.RegisterFunc(L, -2, "heroExp", _g_get_heroExp);
		Utils.RegisterFunc(L, -2, "heroRank", _g_get_heroRank);
		Utils.RegisterFunc(L, -2, "soulEssenceGuid", _g_get_soulEssenceGuid);
		Utils.RegisterFunc(L, -2, "systemSkillLevel", _g_get_systemSkillLevel);
		Utils.RegisterFunc(L, -2, "heroStar", _g_get_heroStar);
		Utils.RegisterFunc(L, -2, "heroGrade", _g_get_heroGrade);
		Utils.RegisterFunc(L, -2, "accessoryGuidList", _g_get_accessoryGuidList);
		Utils.RegisterFunc(L, -2, "waguid", _g_get_waguid);
		Utils.RegisterFunc(L, -2, "petId", _g_get_petId);
		Utils.RegisterFunc(L, -2, "favorabilityExp", _g_get_favorabilityExp);
		Utils.RegisterFunc(L, -2, "favorabilityLevel", _g_get_favorabilityLevel);
		Utils.RegisterFunc(L, -2, "storeFavorRewards", _g_get_storeFavorRewards);
		Utils.RegisterFunc(L, -2, "runeIds", _g_get_runeIds);
		Utils.RegisterFunc(L, -2, "type", _g_get_type);
		Utils.RegisterFunc(L, -2, "trailPetId", _g_get_trailPetId);
		Utils.RegisterFunc(L, -2, "charKiboState", _g_get_charKiboState);
		Utils.RegisterFunc(L, -2, "rankReward", _g_get_rankReward);
		Utils.RegisterFunc(L, -2, "playerId", _g_get_playerId);
		Utils.RegisterFunc(L, -2, "furnitures", _g_get_furnitures);
		Utils.RegisterFunc(L, -2, "dailyGiftNum", _g_get_dailyGiftNum);
		Utils.RegisterFunc(L, -2, "attrInfoCollection", _g_get_attrInfoCollection);
		Utils.RegisterFunc(L, -2, "displayAttrInfoCollection", _g_get_displayAttrInfoCollection);
		Utils.RegisterFunc(L, -2, "skillDic", _g_get_skillDic);
		Utils.RegisterFunc(L, -2, "attrModuleInfo", _g_get_attrModuleInfo);
		Utils.RegisterFunc(L, -2, "skillInfoDic", _g_get_skillInfoDic);
		Utils.RegisterFunc(L, -2, "spiritSkillDic", _g_get_spiritSkillDic);
		Utils.RegisterFunc(L, -2, "ornamentSkillDic", _g_get_ornamentSkillDic);
		Utils.RegisterFunc(L, -2, "kiBoDuelSkills", _g_get_kiBoDuelSkills);
		Utils.RegisterFunc(L, -1, "guid", _s_set_guid);
		Utils.RegisterFunc(L, -1, "serverConfigId", _s_set_serverConfigId);
		Utils.RegisterFunc(L, -1, "configId", _s_set_configId);
		Utils.RegisterFunc(L, -1, "clothingId", _s_set_clothingId);
		Utils.RegisterFunc(L, -1, "lv", _s_set_lv);
		Utils.RegisterFunc(L, -1, "heroExp", _s_set_heroExp);
		Utils.RegisterFunc(L, -1, "heroRank", _s_set_heroRank);
		Utils.RegisterFunc(L, -1, "soulEssenceGuid", _s_set_soulEssenceGuid);
		Utils.RegisterFunc(L, -1, "systemSkillLevel", _s_set_systemSkillLevel);
		Utils.RegisterFunc(L, -1, "heroStar", _s_set_heroStar);
		Utils.RegisterFunc(L, -1, "heroGrade", _s_set_heroGrade);
		Utils.RegisterFunc(L, -1, "accessoryGuidList", _s_set_accessoryGuidList);
		Utils.RegisterFunc(L, -1, "waguid", _s_set_waguid);
		Utils.RegisterFunc(L, -1, "petId", _s_set_petId);
		Utils.RegisterFunc(L, -1, "favorabilityExp", _s_set_favorabilityExp);
		Utils.RegisterFunc(L, -1, "favorabilityLevel", _s_set_favorabilityLevel);
		Utils.RegisterFunc(L, -1, "storeFavorRewards", _s_set_storeFavorRewards);
		Utils.RegisterFunc(L, -1, "runeIds", _s_set_runeIds);
		Utils.RegisterFunc(L, -1, "type", _s_set_type);
		Utils.RegisterFunc(L, -1, "trailPetId", _s_set_trailPetId);
		Utils.RegisterFunc(L, -1, "charKiboState", _s_set_charKiboState);
		Utils.RegisterFunc(L, -1, "rankReward", _s_set_rankReward);
		Utils.RegisterFunc(L, -1, "playerId", _s_set_playerId);
		Utils.RegisterFunc(L, -1, "furnitures", _s_set_furnitures);
		Utils.RegisterFunc(L, -1, "dailyGiftNum", _s_set_dailyGiftNum);
		Utils.RegisterFunc(L, -1, "attrInfoCollection", _s_set_attrInfoCollection);
		Utils.RegisterFunc(L, -1, "displayAttrInfoCollection", _s_set_displayAttrInfoCollection);
		Utils.RegisterFunc(L, -1, "skillDic", _s_set_skillDic);
		Utils.RegisterFunc(L, -1, "attrModuleInfo", _s_set_attrModuleInfo);
		Utils.RegisterFunc(L, -1, "skillInfoDic", _s_set_skillInfoDic);
		Utils.RegisterFunc(L, -1, "spiritSkillDic", _s_set_spiritSkillDic);
		Utils.RegisterFunc(L, -1, "ornamentSkillDic", _s_set_ornamentSkillDic);
		Utils.RegisterFunc(L, -1, "kiBoDuelSkills", _s_set_kiBoDuelSkills);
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
				Azur.Gameplay.PlayerModule.HeroData o = new Azur.Gameplay.PlayerModule.HeroData(LuaRef.lua_touint64(L, 2));
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsTrialHero(IntPtr L)
	{
		try
		{
			bool isTrialHero = ((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsTrialHero();
			LuaRef.lua_pushboolean(L, isTrialHero);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsNormalHero(IntPtr L)
	{
		try
		{
			bool isNormalHero = ((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetIsNormalHero();
			LuaRef.lua_pushboolean(L, isNormalHero);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetConfigIds(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool trail = LuaRef.lua_toboolean(L, 2);
			int confId = LuaRef.xlua_tointeger(L, 3);
			heroData.SetConfigIds(trail, confId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWearPet(IntPtr L)
	{
		try
		{
			ulong wearPet = ((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetWearPet();
			LuaRef.lua_pushuint64(L, wearPet);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRankReward(IntPtr L)
	{
		try
		{
			ulong rankReward = ((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetRankReward();
			LuaRef.lua_pushuint64(L, rankReward);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAttrInfoes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<Lens.Gameplay.Modules.BigWorld.AttrInfo> attrInfoes = ((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).GetAttrInfoes();
			objectTranslator.Push(L, attrInfoes);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCloneAttrInfoDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> cloneAttrInfoDic = ((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).GetCloneAttrInfoDic();
			objectTranslator.Push(L, cloneAttrInfoDic);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCloneSkillLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<InjectData.SkillInfo> cloneSkillLevel = ((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).GetCloneSkillLevel();
			objectTranslator.Push(L, cloneSkillLevel);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<HeroAttrInfo>(L, 2))
			{
				HeroAttrInfo heroInfo = (HeroAttrInfo)objectTranslator.GetObject(L, 2, typeof(HeroAttrInfo));
				heroData.Populate(heroInfo);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<KiboDuelHeroAttrInfo>(L, 2))
			{
				KiboDuelHeroAttrInfo heroInfo2 = (KiboDuelHeroAttrInfo)objectTranslator.GetObject(L, 2, typeof(KiboDuelHeroAttrInfo));
				heroData.Populate(heroInfo2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<HeroItemInfo>(L, 2))
			{
				HeroItemInfo heroInfo3 = (HeroItemInfo)objectTranslator.GetObject(L, 2, typeof(HeroItemInfo));
				heroData.Populate(heroInfo3);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<HeroBattleInfo>(L, 2))
			{
				HeroBattleInfo data = (HeroBattleInfo)objectTranslator.GetObject(L, 2, typeof(HeroBattleInfo));
				heroData.Populate(data);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroData.Populate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearDynamicData(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearDynamicData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_attrInfoDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.attrInfoDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_displayAttrInfoDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.displayAttrInfoDic);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, heroData.guid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_serverConfigId(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.serverConfigId);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.configId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_clothingId(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.clothingId);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.lv);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroExp(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.heroExp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroRank(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.heroRank);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_soulEssenceGuid(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.soulEssenceGuid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_systemSkillLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.systemSkillLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroStar(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.heroStar);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_heroGrade(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.heroGrade);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_accessoryGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.accessoryGuidList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waguid(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.waguid);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petId(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, heroData.petId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_favorabilityExp(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.favorabilityExp);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_favorabilityLevel(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, heroData.favorabilityLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_storeFavorRewards(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.storeFavorRewards);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runeIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.runeIds);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, heroData.type);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_trailPetId(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, heroData.trailPetId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_charKiboState(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, heroData.charKiboState);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rankReward(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, heroData.rankReward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_playerId(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, heroData.playerId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_furnitures(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.furnitures);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dailyGiftNum(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, heroData.dailyGiftNum);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.attrInfoCollection);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_displayAttrInfoCollection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.displayAttrInfoCollection);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.skillDic);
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
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.attrModuleInfo);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_skillInfoDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.skillInfoDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_spiritSkillDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.spiritSkillDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ornamentSkillDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.ornamentSkillDic);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiBoDuelSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, heroData.kiBoDuelSkills);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_guid(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).guid = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_serverConfigId(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).serverConfigId = LuaRef.xlua_tointeger(L, 2);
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
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).configId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_clothingId(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).clothingId = LuaRef.xlua_tointeger(L, 2);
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
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lv = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroExp(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).heroExp = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroRank(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).heroRank = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_soulEssenceGuid(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).soulEssenceGuid = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_systemSkillLevel(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).systemSkillLevel = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroStar(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).heroStar = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_heroGrade(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).heroGrade = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_accessoryGuidList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).accessoryGuidList = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waguid(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waguid = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petId(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).petId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_favorabilityExp(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).favorabilityExp = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_favorabilityLevel(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).favorabilityLevel = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_storeFavorRewards(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).storeFavorRewards = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_runeIds(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).runeIds = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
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
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).type = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_trailPetId(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).trailPetId = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_charKiboState(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).charKiboState = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rankReward(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rankReward = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_playerId(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).playerId = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_furnitures(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).furnitures = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_dailyGiftNum(IntPtr L)
	{
		try
		{
			((Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).dailyGiftNum = LuaRef.xlua_touint(L, 2);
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
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).attrInfoCollection = (AttrInfoCollectionData)objectTranslator.GetObject(L, 2, typeof(AttrInfoCollectionData));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_displayAttrInfoCollection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).displayAttrInfoCollection = (AttrInfoCollectionData)objectTranslator.GetObject(L, 2, typeof(AttrInfoCollectionData));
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
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).skillDic = (Dictionary<int, int>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, int>));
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
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).attrModuleInfo = (AttrModuleInfo)objectTranslator.GetObject(L, 2, typeof(AttrModuleInfo));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_skillInfoDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).skillInfoDic = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_spiritSkillDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).spiritSkillDic = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ornamentSkillDic(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).ornamentSkillDic = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_kiBoDuelSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((Azur.Gameplay.PlayerModule.HeroData)objectTranslator.FastGetCSObj(L, 1)).kiBoDuelSkills = (List<InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(List<InjectData.SkillInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
