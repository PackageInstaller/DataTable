using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using LitJson;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayUIUtilGameUtilWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(GameUtil);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 66, 0, 0);
		Utils.RegisterFunc(L, -4, "RefreshPetSkills", _m_RefreshPetSkills_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshOnePetSkillModule", _m_RefreshOnePetSkillModule_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshSkillInfo", _m_RefreshSkillInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshInherentSkillInfo", _m_RefreshInherentSkillInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshSkill", _m_RefreshSkill_xlua_st_);
		Utils.RegisterFunc(L, -4, "PackAttrInfoByFightAttr", _m_PackAttrInfoByFightAttr_xlua_st_);
		Utils.RegisterFunc(L, -4, "PackHeroAttrModules", _m_PackHeroAttrModules_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryGetHeroDisplayAttrTotal", _m_TryGetHeroDisplayAttrTotal_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDisplayAttrTotal", _m_GetDisplayAttrTotal_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDisplayAttrShowValue", _m_GetDisplayAttrShowValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "TryBuildHeroAttItemNumbers", _m_TryBuildHeroAttItemNumbers_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExtAttributeAdd", _m_ExtAttributeAdd_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowCommonTip", _m_ShowCommonTip_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowCommonTipCost", _m_ShowCommonTipCost_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowCommonTipFLua", _m_ShowCommonTipFLua_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowNetCommonTip", _m_ShowNetCommonTip_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLocalStringVal", _m_GetLocalStringVal_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLocalUlongVal", _m_GetLocalUlongVal_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLocalIntVal", _m_GetLocalIntVal_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLocalBoolValue", _m_GetLocalBoolValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLocalValue", _m_SetLocalValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLocalBoolValue", _m_SetLocalBoolValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearLocalValue", _m_ClearLocalValue_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowNormalTextBox", _m_ShowNormalTextBox_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenPageLanguagePack", _m_OpenPageLanguagePack_xlua_st_);
		Utils.RegisterFunc(L, -4, "HttpMask", _m_HttpMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "FillColor", _m_FillColor_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAliveEntityAngle", _m_SetAliveEntityAngle_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetEntityEyeBlink", _m_SetEntityEyeBlink_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMainHeroPath", _m_GetMainHeroPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetModComponent", _m_GetModComponent_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerModData", _m_GetPlayerModData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDefaultData", _m_GetDefaultData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSkillDesc", _m_GetSkillDesc_xlua_st_);
		Utils.RegisterFunc(L, -4, "ScrollToItemHorizontal", _m_ScrollToItemHorizontal_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsMainHero", _m_IsMainHero_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSexByHeroId", _m_GetSexByHeroId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetClothesIds", _m_GetClothesIds_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetReplaceWeaponPathByHeroId", _m_GetReplaceWeaponPathByHeroId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWeaponClothIdByUUID", _m_GetWeaponClothIdByUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWeaponClothIdByHeroId", _m_GetWeaponClothIdByHeroId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTimelimitById", _m_GetTimelimitById_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetResourceIdByItemId", _m_GetResourceIdByItemId_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenMask", _m_OpenMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBattleStaticPosList", _m_GetBattleStaticPosList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGameTblData", _m_GetGameTblData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetDefaultHeroId", _m_GetDefaultHeroId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAvatarTexturePath", _m_GetAvatarTexturePath_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerModHeadImgName", _m_GetPlayerModHeadImgName_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAvatarModelPathByUnitId", _m_GetAvatarModelPathByUnitId_xlua_st_);
		Utils.RegisterFunc(L, -4, "ForceRebuildLayout", _m_ForceRebuildLayout_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsDetectSkillOn", _m_GetIsDetectSkillOn_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsInDungeon", _m_IsInDungeon_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckGameCondition", _m_CheckGameCondition_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogEvent", _m_LogEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "LogClientADEvent", _m_LogClientADEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnterLoginResourceCheckPrecheck", _m_EnterLoginResourceCheckPrecheck_xlua_st_);
		Utils.RegisterFunc(L, -4, "CancelLoginResourceCheckPrecheck", _m_CancelLoginResourceCheckPrecheck_xlua_st_);
		Utils.RegisterFunc(L, -4, "BeginLoginResourceCheck", _m_BeginLoginResourceCheck_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartVerifyAllPackages", _m_StartVerifyAllPackages_xlua_st_);
		Utils.RegisterFunc(L, -4, "EndLoginResourceCheck", _m_EndLoginResourceCheck_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsLoginResourceCheckFlowActive", _m_IsLoginResourceCheckFlowActive_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLoginResourceCheckSkipRestore", _m_SetLoginResourceCheckSkipRestore_xlua_st_);
		Utils.RegisterFunc(L, -4, "QuitAndRestartAppFromLogin", _m_QuitAndRestartAppFromLogin_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckClothingBlocked", _m_CheckClothingBlocked_xlua_st_);
		Utils.RegisterFunc(L, -4, "FormatLargeNumberCN", _m_FormatLargeNumberCN_xlua_st_);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.UI.Util.GameUtil does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPetSkills_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<HeroAttrModuleInfo> moduleInfo = (List<HeroAttrModuleInfo>)objectTranslator.GetObject(L, 1, typeof(List<HeroAttrModuleInfo>));
			Lens.Gameplay.UI.PetData pet = (Lens.Gameplay.UI.PetData)objectTranslator.GetObject(L, 2, typeof(Lens.Gameplay.UI.PetData));
			GameUtil.RefreshPetSkills(moduleInfo, pet);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshOnePetSkillModule_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroAttrModuleInfo info = (HeroAttrModuleInfo)objectTranslator.GetObject(L, 1, typeof(HeroAttrModuleInfo));
			Lens.Gameplay.UI.PetData pet = (Lens.Gameplay.UI.PetData)objectTranslator.GetObject(L, 2, typeof(Lens.Gameplay.UI.PetData));
			GameUtil.RefreshOnePetSkillModule(info, pet);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshSkillInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<UnitSkillInfo> skills = (List<UnitSkillInfo>)objectTranslator.GetObject(L, 1, typeof(List<UnitSkillInfo>));
			Dictionary<int, InjectData.SkillInfo> skillDict = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
			GameUtil.RefreshSkillInfo(skills, skillDict);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshInherentSkillInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<UnitSkillInfo> skills = (List<UnitSkillInfo>)objectTranslator.GetObject(L, 1, typeof(List<UnitSkillInfo>));
			Dictionary<int, InjectData.SkillInfo> inherentSkillDict = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, InjectData.SkillInfo>));
			Dictionary<int, InjectData.SkillInfo> mountSkillDict = (Dictionary<int, InjectData.SkillInfo>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, InjectData.SkillInfo>));
			GameUtil.RefreshInherentSkillInfo(skills, inherentSkillDict, mountSkillDict);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshSkill_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int skillId = LuaRef.xlua_tointeger(L, 1);
			int lv = LuaRef.xlua_tointeger(L, 2);
			Dictionary<int, int> skillDic = (Dictionary<int, int>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, int>));
			GameUtil.RefreshSkill(skillId, lv, skillDic);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PackAttrInfoByFightAttr_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FightAttr fa = (FightAttr)objectTranslator.GetObject(L, 1, typeof(FightAttr));
			Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
			GameUtil.PackAttrInfoByFightAttr(fa, result);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PackHeroAttrModules_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<AttrModuleInfo>(L, 1) && objectTranslator.Assignable<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				AttrModuleInfo info = (AttrModuleInfo)objectTranslator.GetObject(L, 1, typeof(AttrModuleInfo));
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				bool isBattle = LuaRef.lua_toboolean(L, 3);
				GameUtil.PackHeroAttrModules(info, result, isBattle);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<AttrModuleInfo>(L, 1) && objectTranslator.Assignable<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 2))
			{
				AttrModuleInfo info2 = (AttrModuleInfo)objectTranslator.GetObject(L, 1, typeof(AttrModuleInfo));
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result2 = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				GameUtil.PackHeroAttrModules(info2, result2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<AttrModuleInfo>(L, 1) && objectTranslator.Assignable<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 2) && objectTranslator.Assignable<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				AttrModuleInfo info3 = (AttrModuleInfo)objectTranslator.GetObject(L, 1, typeof(AttrModuleInfo));
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result3 = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> displayResult = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				bool isBattle2 = LuaRef.lua_toboolean(L, 4);
				GameUtil.PackHeroAttrModules(info3, result3, displayResult, isBattle2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<AttrModuleInfo>(L, 1) && objectTranslator.Assignable<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 2) && objectTranslator.Assignable<Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 3))
			{
				AttrModuleInfo info4 = (AttrModuleInfo)objectTranslator.GetObject(L, 1, typeof(AttrModuleInfo));
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result4 = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> displayResult2 = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				GameUtil.PackHeroAttrModules(info4, result4, displayResult2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.PackHeroAttrModules!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryGetHeroDisplayAttrTotal_xlua_st_(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Azur.Gameplay.PlayerModule.HeroData));
			int battleInfoId = LuaRef.xlua_tointeger(L, 2);
			bool value = GameUtil.TryGetHeroDisplayAttrTotal(heroData, battleInfoId, out var totalValue);
			LuaRef.lua_pushboolean(L, value);
			LuaRef.lua_pushnumber(L, totalValue);
			return 2;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDisplayAttrTotal_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Lens.Gameplay.Modules.BigWorld.AttrInfo v);
			int battleInfoId = LuaRef.xlua_tointeger(L, 2);
			float displayAttrTotal = GameUtil.GetDisplayAttrTotal(v, battleInfoId);
			LuaRef.lua_pushnumber(L, displayAttrTotal);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDisplayAttrShowValue_xlua_st_(IntPtr L)
	{
		try
		{
			int battleInfoId = LuaRef.xlua_tointeger(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			int displayAttrShowValue = GameUtil.GetDisplayAttrShowValue(battleInfoId, value);
			LuaRef.xlua_pushinteger(L, displayAttrShowValue);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryBuildHeroAttItemNumbers_xlua_st_(IntPtr L)
	{
		try
		{
			Azur.Gameplay.PlayerModule.HeroData heroData = (Azur.Gameplay.PlayerModule.HeroData)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Azur.Gameplay.PlayerModule.HeroData));
			int battleInfoId = LuaRef.xlua_tointeger(L, 2);
			bool value = GameUtil.TryBuildHeroAttItemNumbers(heroData, battleInfoId, out var baseNumber, out var extraNumber);
			LuaRef.lua_pushboolean(L, value);
			Lua.lua_pushstring(L, baseNumber);
			Lua.lua_pushstring(L, extraNumber);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExtAttributeAdd_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo> result = (Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 1, typeof(Dictionary<int, Lens.Gameplay.Modules.BigWorld.AttrInfo>));
			objectTranslator.Get(L, 2, out Lens.Gameplay.Modules.BigWorld.AttrInfo v);
			GameUtil.ExtAttributeAdd(result, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowCommonTip_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.ShowCommonTip((PageCommonTipParams)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(PageCommonTipParams)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowCommonTipCost_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.ShowCommonTipCost((PageCommonTipCostParams)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(PageCommonTipCostParams)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowCommonTipFLua_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.ShowCommonTipFLua((LuaTable)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaTable)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowNetCommonTip_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.ShowNetCommonTip((PageCommonTipParams)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(PageCommonTipParams)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLocalStringVal_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string str = Lua.lua_tostring(L, 1);
				string defaultVal = Lua.lua_tostring(L, 2);
				string localStringVal = GameUtil.GetLocalStringVal(str, defaultVal);
				Lua.lua_pushstring(L, localStringVal);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string localStringVal2 = GameUtil.GetLocalStringVal(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, localStringVal2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetLocalStringVal!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLocalUlongVal_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				string str = Lua.lua_tostring(L, 1);
				ulong defaultVal = LuaRef.lua_touint64(L, 2);
				ulong localUlongVal = GameUtil.GetLocalUlongVal(str, defaultVal);
				LuaRef.lua_pushuint64(L, localUlongVal);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				ulong localUlongVal2 = GameUtil.GetLocalUlongVal(Lua.lua_tostring(L, 1), 0uL);
				LuaRef.lua_pushuint64(L, localUlongVal2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetLocalUlongVal!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLocalIntVal_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string str = Lua.lua_tostring(L, 1);
				int defaultVal = LuaRef.xlua_tointeger(L, 2);
				int localIntVal = GameUtil.GetLocalIntVal(str, defaultVal);
				LuaRef.xlua_pushinteger(L, localIntVal);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				int localIntVal2 = GameUtil.GetLocalIntVal(Lua.lua_tostring(L, 1));
				LuaRef.xlua_pushinteger(L, localIntVal2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetLocalIntVal!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLocalBoolValue_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string str = Lua.lua_tostring(L, 1);
				int defaultVal = LuaRef.xlua_tointeger(L, 2);
				bool localBoolValue = GameUtil.GetLocalBoolValue(str, defaultVal);
				LuaRef.lua_pushboolean(L, localBoolValue);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				bool localBoolValue2 = GameUtil.GetLocalBoolValue(Lua.lua_tostring(L, 1));
				LuaRef.lua_pushboolean(L, localBoolValue2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetLocalBoolValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLocalValue_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				string str = Lua.lua_tostring(L, 1);
				ulong value = LuaRef.lua_touint64(L, 2);
				GameUtil.SetLocalValue(str, value);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				string str2 = Lua.lua_tostring(L, 1);
				int value2 = LuaRef.xlua_tointeger(L, 2);
				GameUtil.SetLocalValue(str2, value2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string str3 = Lua.lua_tostring(L, 1);
				string value3 = Lua.lua_tostring(L, 2);
				GameUtil.SetLocalValue(str3, value3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.SetLocalValue!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLocalBoolValue_xlua_st_(IntPtr L)
	{
		try
		{
			string str = Lua.lua_tostring(L, 1);
			bool flag = LuaRef.lua_toboolean(L, 2);
			GameUtil.SetLocalBoolValue(str, flag);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearLocalValue_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.ClearLocalValue(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowNormalTextBox_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.ShowNormalTextBox((LuaUIOptions)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaUIOptions)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenPageLanguagePack_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.OpenPageLanguagePack(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HttpMask_xlua_st_(IntPtr L)
	{
		try
		{
			bool isMask = LuaRef.lua_toboolean(L, 1);
			string desc = Lua.lua_tostring(L, 2);
			GameUtil.HttpMask(isMask, desc);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FillColor_xlua_st_(IntPtr L)
	{
		try
		{
			string key = Lua.lua_tostring(L, 1);
			string colorKey = Lua.lua_tostring(L, 2);
			string str = GameUtil.FillColor(key, colorKey);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAliveEntityAngle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
			objectTranslator.Get(L, 2, out Vector3 val);
			GameUtil.SetAliveEntityAngle(handle, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityEyeBlink_xlua_st_(IntPtr L)
	{
		try
		{
			EntityHandle handle = (EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle));
			bool isEyeBlink = LuaRef.lua_toboolean(L, 2);
			GameUtil.SetEntityEyeBlink(handle, isEyeBlink);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainHeroPath_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<AvatarData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int heroConfigId = LuaRef.xlua_tointeger(L, 1);
				AvatarData avatarData = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
				int clothId = LuaRef.xlua_tointeger(L, 3);
				string mainHeroPath = GameUtil.GetMainHeroPath(heroConfigId, avatarData, clothId);
				Lua.lua_pushstring(L, mainHeroPath);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<AvatarData>(L, 2))
			{
				int heroConfigId2 = LuaRef.xlua_tointeger(L, 1);
				AvatarData avatarData2 = (AvatarData)objectTranslator.GetObject(L, 2, typeof(AvatarData));
				string mainHeroPath2 = GameUtil.GetMainHeroPath(heroConfigId2, avatarData2);
				Lua.lua_pushstring(L, mainHeroPath2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetMainHeroPath!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetModComponent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Type tType = (Type)objectTranslator.GetObject(L, 1, typeof(Type));
			GameObject go = (GameObject)objectTranslator.GetObject(L, 2, typeof(GameObject));
			Component modComponent = GameUtil.GetModComponent(tType, go);
			objectTranslator.Push(L, modComponent);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerModData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData playerModData = GameUtil.GetPlayerModData(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, playerModData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			AvatarData defaultData = GameUtil.GetDefaultData(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, defaultData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSkillDesc_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int skillId = LuaRef.xlua_tointeger(L, 1);
				int skillLevel = LuaRef.xlua_tointeger(L, 2);
				string skillDesc = GameUtil.GetSkillDesc(skillId, skillLevel);
				Lua.lua_pushstring(L, skillDesc);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				string skillDesc2 = GameUtil.GetSkillDesc(LuaRef.xlua_tointeger(L, 1));
				Lua.lua_pushstring(L, skillDesc2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetSkillDesc!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ScrollToItemHorizontal_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<RectTransform>(L, 1) && objectTranslator.Assignable<RectTransform>(L, 2) && objectTranslator.Assignable<RectTransform>(L, 3) && objectTranslator.Assignable<Action<bool>>(L, 4))
			{
				RectTransform viewRect = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
				RectTransform contentRect = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				RectTransform itemRect = (RectTransform)objectTranslator.GetObject(L, 3, typeof(RectTransform));
				Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 4);
				GameUtil.ScrollToItemHorizontal(viewRect, contentRect, itemRect, callback);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<RectTransform>(L, 1) && objectTranslator.Assignable<RectTransform>(L, 2) && objectTranslator.Assignable<RectTransform>(L, 3))
			{
				RectTransform viewRect2 = (RectTransform)objectTranslator.GetObject(L, 1, typeof(RectTransform));
				RectTransform contentRect2 = (RectTransform)objectTranslator.GetObject(L, 2, typeof(RectTransform));
				RectTransform itemRect2 = (RectTransform)objectTranslator.GetObject(L, 3, typeof(RectTransform));
				GameUtil.ScrollToItemHorizontal(viewRect2, contentRect2, itemRect2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.ScrollToItemHorizontal!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsMainHero_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameUtil.IsMainHero(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSexByHeroId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EPlayerSexType sexByHeroId = GameUtil.GetSexByHeroId(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, sexByHeroId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetClothesIds_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<AzurPlayerData>(L, 1))
			{
				List<int> clothesIds = GameUtil.GetClothesIds((AzurPlayerData)objectTranslator.GetObject(L, 1, typeof(AzurPlayerData)));
				objectTranslator.Push(L, clothesIds);
				return 1;
			}
			if (num == 0)
			{
				List<int> clothesIds2 = GameUtil.GetClothesIds();
				objectTranslator.Push(L, clothesIds2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetClothesIds!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetReplaceWeaponPathByHeroId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<AzurPlayerData>(L, 2))
			{
				int heroId = LuaRef.xlua_tointeger(L, 1);
				AzurPlayerData playerData = (AzurPlayerData)objectTranslator.GetObject(L, 2, typeof(AzurPlayerData));
				string replaceWeaponPathByHeroId = GameUtil.GetReplaceWeaponPathByHeroId(heroId, playerData);
				Lua.lua_pushstring(L, replaceWeaponPathByHeroId);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				string replaceWeaponPathByHeroId2 = GameUtil.GetReplaceWeaponPathByHeroId(LuaRef.xlua_tointeger(L, 1));
				Lua.lua_pushstring(L, replaceWeaponPathByHeroId2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetReplaceWeaponPathByHeroId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeaponClothIdByUUID_xlua_st_(IntPtr L)
	{
		try
		{
			int weaponClothIdByUUID = GameUtil.GetWeaponClothIdByUUID(LuaRef.lua_touint64(L, 1));
			LuaRef.xlua_pushinteger(L, weaponClothIdByUUID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWeaponClothIdByHeroId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<AzurPlayerData>(L, 2))
			{
				int heroId = LuaRef.xlua_tointeger(L, 1);
				AzurPlayerData playerData = (AzurPlayerData)objectTranslator.GetObject(L, 2, typeof(AzurPlayerData));
				int weaponClothIdByHeroId = GameUtil.GetWeaponClothIdByHeroId(heroId, playerData);
				LuaRef.xlua_pushinteger(L, weaponClothIdByHeroId);
				return 1;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				int weaponClothIdByHeroId2 = GameUtil.GetWeaponClothIdByHeroId(LuaRef.xlua_tointeger(L, 1));
				LuaRef.xlua_pushinteger(L, weaponClothIdByHeroId2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetWeaponClothIdByHeroId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTimelimitById_xlua_st_(IntPtr L)
	{
		try
		{
			bool timelimitById = GameUtil.GetTimelimitById(LuaRef.xlua_tointeger(L, 1), out var startTime, out var endTime);
			LuaRef.lua_pushboolean(L, timelimitById);
			LuaRef.lua_pushnumber(L, startTime);
			LuaRef.lua_pushnumber(L, endTime);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetResourceIdByItemId_xlua_st_(IntPtr L)
	{
		try
		{
			int resourceIdByItemId = GameUtil.GetResourceIdByItemId(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, resourceIdByItemId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenMask_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				float coveredTime = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn = LuaRef.lua_toboolean(L, 2);
				bool fadeOut = LuaRef.lua_toboolean(L, 3);
				bool completeClose = LuaRef.lua_toboolean(L, 4);
				bool notInputLock = LuaRef.lua_toboolean(L, 5);
				bool notPauseTime = LuaRef.lua_toboolean(L, 6);
				GameUtil.OpenMask(coveredTime, fadeIn, fadeOut, completeClose, notInputLock, notPauseTime);
				return 0;
			}
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				float coveredTime2 = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn2 = LuaRef.lua_toboolean(L, 2);
				bool fadeOut2 = LuaRef.lua_toboolean(L, 3);
				bool completeClose2 = LuaRef.lua_toboolean(L, 4);
				bool notInputLock2 = LuaRef.lua_toboolean(L, 5);
				GameUtil.OpenMask(coveredTime2, fadeIn2, fadeOut2, completeClose2, notInputLock2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float coveredTime3 = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn3 = LuaRef.lua_toboolean(L, 2);
				bool fadeOut3 = LuaRef.lua_toboolean(L, 3);
				bool completeClose3 = LuaRef.lua_toboolean(L, 4);
				GameUtil.OpenMask(coveredTime3, fadeIn3, fadeOut3, completeClose3);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float coveredTime4 = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn4 = LuaRef.lua_toboolean(L, 2);
				bool fadeOut4 = LuaRef.lua_toboolean(L, 3);
				GameUtil.OpenMask(coveredTime4, fadeIn4, fadeOut4);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				float coveredTime5 = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn5 = LuaRef.lua_toboolean(L, 2);
				GameUtil.OpenMask(coveredTime5, fadeIn5);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				GameUtil.OpenMask((float)LuaRef.lua_tonumber(L, 1));
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<LuaUIOptions>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				LuaUIOptions luaUIOptions = (LuaUIOptions)objectTranslator.GetObject(L, 1, typeof(LuaUIOptions));
				bool notInputLock3 = LuaRef.lua_toboolean(L, 2);
				bool notPauseTime2 = LuaRef.lua_toboolean(L, 3);
				GameUtil.OpenMask(luaUIOptions, notInputLock3, notPauseTime2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<LuaUIOptions>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				LuaUIOptions luaUIOptions2 = (LuaUIOptions)objectTranslator.GetObject(L, 1, typeof(LuaUIOptions));
				bool notInputLock4 = LuaRef.lua_toboolean(L, 2);
				GameUtil.OpenMask(luaUIOptions2, notInputLock4);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<LuaUIOptions>(L, 1))
			{
				GameUtil.OpenMask((LuaUIOptions)objectTranslator.GetObject(L, 1, typeof(LuaUIOptions)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.OpenMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBattleStaticPosList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<Vector3> battleStaticPosList = GameUtil.GetBattleStaticPosList();
			objectTranslator.Push(L, battleStaticPosList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGameTblData_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string key = Lua.lua_tostring(L, 1);
				string defaultVal = Lua.lua_tostring(L, 2);
				string gameTblData = GameUtil.GetGameTblData(key, defaultVal);
				Lua.lua_pushstring(L, gameTblData);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string gameTblData2 = GameUtil.GetGameTblData(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, gameTblData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetGameTblData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultHeroId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				int defaultHeroId = GameUtil.GetDefaultHeroId(LuaRef.xlua_tointeger(L, 1));
				LuaRef.xlua_pushinteger(L, defaultHeroId);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<DataConst.SexType?>(L, 1))
			{
				objectTranslator.Get(L, 1, out DataConst.SexType? v);
				int defaultHeroId2 = GameUtil.GetDefaultHeroId(v);
				LuaRef.xlua_pushinteger(L, defaultHeroId2);
				return 1;
			}
			if (num == 0)
			{
				int defaultHeroId3 = GameUtil.GetDefaultHeroId();
				LuaRef.xlua_pushinteger(L, defaultHeroId3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.GetDefaultHeroId!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAvatarTexturePath_xlua_st_(IntPtr L)
	{
		try
		{
			int clothingId = LuaRef.xlua_tointeger(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			string avatarTexturePath = GameUtil.GetAvatarTexturePath(clothingId, index);
			Lua.lua_pushstring(L, avatarTexturePath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerModHeadImgName_xlua_st_(IntPtr L)
	{
		try
		{
			string playerModHeadImgName = GameUtil.GetPlayerModHeadImgName();
			Lua.lua_pushstring(L, playerModHeadImgName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAvatarModelPathByUnitId_xlua_st_(IntPtr L)
	{
		try
		{
			int unitId = LuaRef.xlua_tointeger(L, 1);
			int index = LuaRef.xlua_tointeger(L, 2);
			string avatarModelPathByUnitId = GameUtil.GetAvatarModelPathByUnitId(unitId, index);
			Lua.lua_pushstring(L, avatarModelPathByUnitId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ForceRebuildLayout_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.ForceRebuildLayout((RectTransform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(RectTransform)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsDetectSkillOn_xlua_st_(IntPtr L)
	{
		try
		{
			bool isDetectSkillOn = GameUtil.GetIsDetectSkillOn();
			LuaRef.lua_pushboolean(L, isDetectSkillOn);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInDungeon_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameUtil.IsInDungeon();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckGameCondition_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameUtil.CheckGameCondition(Lua.lua_tostring(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<JsonData>(L, 2))
			{
				string eventName = Lua.lua_tostring(L, 1);
				JsonData evenData = (JsonData)objectTranslator.GetObject(L, 2, typeof(JsonData));
				GameUtil.LogEvent(eventName, evenData);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string eventName2 = Lua.lua_tostring(L, 1);
				string evenData2 = Lua.lua_tostring(L, 2);
				GameUtil.LogEvent(eventName2, evenData2);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				GameUtil.LogEvent(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.LogEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LogClientADEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<object>(L, 2))
			{
				string eventName = Lua.lua_tostring(L, 1);
				object customData = objectTranslator.GetObject(L, 2, typeof(object));
				GameUtil.LogClientADEvent(eventName, customData);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				GameUtil.LogClientADEvent(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.LogClientADEvent!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterLoginResourceCheckPrecheck_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.EnterLoginResourceCheckPrecheck();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelLoginResourceCheckPrecheck_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action>(L, 1))
			{
				GameUtil.CancelLoginResourceCheckPrecheck(objectTranslator.GetDelegate<Action>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				GameUtil.CancelLoginResourceCheckPrecheck();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.CancelLoginResourceCheckPrecheck!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BeginLoginResourceCheck_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Action<float> onProgress = objectTranslator.GetDelegate<Action<float>>(L, 1);
			Action<int> onVerifyComplete = objectTranslator.GetDelegate<Action<int>>(L, 2);
			GameUtil.BeginLoginResourceCheck(onProgress, onVerifyComplete);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartVerifyAllPackages_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Action<float> onProgress = objectTranslator.GetDelegate<Action<float>>(L, 1);
			Action<int> onComplete = objectTranslator.GetDelegate<Action<int>>(L, 2);
			GameUtil.StartVerifyAllPackages(onProgress, onComplete);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EndLoginResourceCheck_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<Action>(L, 1))
			{
				GameUtil.EndLoginResourceCheck(objectTranslator.GetDelegate<Action>(L, 1));
				return 0;
			}
			if (num == 0)
			{
				GameUtil.EndLoginResourceCheck();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.EndLoginResourceCheck!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsLoginResourceCheckFlowActive_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameUtil.IsLoginResourceCheckFlowActive();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLoginResourceCheckSkipRestore_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.SetLoginResourceCheckSkipRestore(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_QuitAndRestartAppFromLogin_xlua_st_(IntPtr L)
	{
		try
		{
			GameUtil.QuitAndRestartAppFromLogin();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckClothingBlocked_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = GameUtil.CheckClothingBlocked();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FormatLargeNumberCN_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isint64(L, 1)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				long value = LuaRef.lua_toint64(L, 1);
				bool useNumber = LuaRef.lua_toboolean(L, 2);
				string str = GameUtil.FormatLargeNumberCN(value, useNumber);
				Lua.lua_pushstring(L, str);
				return 1;
			}
			if (num == 1 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isint64(L, 1)))
			{
				string str2 = GameUtil.FormatLargeNumberCN(LuaRef.lua_toint64(L, 1));
				Lua.lua_pushstring(L, str2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.UI.Util.GameUtil.FormatLargeNumberCN!");
	}
}
