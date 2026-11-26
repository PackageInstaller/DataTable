using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class AzurGameplayPlayerModuleHeroManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(HeroManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 54, 0, 0);
		Utils.RegisterFunc(L, -3, "CreateHeroEntity", _m_CreateHeroEntity);
		Utils.RegisterFunc(L, -3, "GetElements", _m_GetElements);
		Utils.RegisterFunc(L, -3, "HeroHintInfo", _m_HeroHintInfo);
		Utils.RegisterFunc(L, -3, "GetHeroNameWithDefault", _m_GetHeroNameWithDefault);
		Utils.RegisterFunc(L, -3, "FormatLevel", _m_FormatLevel);
		Utils.RegisterFunc(L, -3, "AddComma", _m_AddComma);
		Utils.RegisterFunc(L, -3, "SliderChange", _m_SliderChange);
		Utils.RegisterFunc(L, -3, "GetPreviewHeroData", _m_GetPreviewHeroData);
		Utils.RegisterFunc(L, -3, "GetHeroAllSystemSkills", _m_GetHeroAllSystemSkills);
		Utils.RegisterFunc(L, -3, "GetHeroSystemSkillList", _m_GetHeroSystemSkillList);
		Utils.RegisterFunc(L, -3, "GetHeroConfigProperty", _m_GetHeroConfigProperty);
		Utils.RegisterFunc(L, -3, "GetHeroStarGiftByHeroIdAndRank", _m_GetHeroStarGiftByHeroIdAndRank);
		Utils.RegisterFunc(L, -3, "AddRuneAttributes", _m_AddRuneAttributes);
		Utils.RegisterFunc(L, -3, "SortAttrById", _m_SortAttrById);
		Utils.RegisterFunc(L, -3, "AutoLvUp", _m_AutoLvUp);
		Utils.RegisterFunc(L, -3, "ReqWearPetWithCheck", _m_ReqWearPetWithCheck);
		Utils.RegisterFunc(L, -3, "ReqUpgradeHeroSkill", _m_ReqUpgradeHeroSkill);
		Utils.RegisterFunc(L, -3, "ReqUpgradeHero", _m_ReqUpgradeHero);
		Utils.RegisterFunc(L, -3, "ReqStarUpHero", _m_ReqStarUpHero);
		Utils.RegisterFunc(L, -3, "ReqGradeUpHero", _m_ReqGradeUpHero);
		Utils.RegisterFunc(L, -3, "ReqWearPet", _m_ReqWearPet);
		Utils.RegisterFunc(L, -3, "ReqUpdateHeroCharData", _m_ReqUpdateHeroCharData);
		Utils.RegisterFunc(L, -3, "ReqHeroRuneEquip", _m_ReqHeroRuneEquip);
		Utils.RegisterFunc(L, -3, "RequestHeroRuneEquip", _m_RequestHeroRuneEquip);
		Utils.RegisterFunc(L, -3, "ReqUpgradeHeroRune", _m_ReqUpgradeHeroRune);
		Utils.RegisterFunc(L, -3, "ReqEquipClothing", _m_ReqEquipClothing);
		Utils.RegisterFunc(L, -3, "ReqGetCharKibo", _m_ReqGetCharKibo);
		Utils.RegisterFunc(L, -3, "RegisterNetListener", _m_RegisterNetListener);
		Utils.RegisterFunc(L, -3, "UnregisterNetListener", _m_UnregisterNetListener);
		Utils.RegisterFunc(L, -3, "OnSocket_CSProtoSyncPlayerCharData", _m_OnSocket_CSProtoSyncPlayerCharData);
		Utils.RegisterFunc(L, -3, "SyncMyPlayerHeroData", _m_SyncMyPlayerHeroData);
		Utils.RegisterFunc(L, -3, "DispatchSyncHeroServerData", _m_DispatchSyncHeroServerData);
		Utils.RegisterFunc(L, -3, "MarkHeroNewRead", _m_MarkHeroNewRead);
		Utils.RegisterFunc(L, -3, "CheckGradeItemReddot", _m_CheckGradeItemReddot);
		Utils.RegisterFunc(L, -3, "CheckTalentRewardReddot", _m_CheckTalentRewardReddot);
		Utils.RegisterFunc(L, -3, "CheckTalentRankUpReddot", _m_CheckTalentRankUpReddot);
		Utils.RegisterFunc(L, -3, "CheckTalentBlessReddot", _m_CheckTalentBlessReddot);
		Utils.RegisterFunc(L, -3, "CheckHeroPetReddot", _m_CheckHeroPetReddot);
		Utils.RegisterFunc(L, -3, "getIsCharDataRead", _m_getIsCharDataRead);
		Utils.RegisterFunc(L, -3, "CheckHeroCharDataItemReddot", _m_CheckHeroCharDataItemReddot);
		Utils.RegisterFunc(L, -3, "DispatchRefreshMainPlayer", _m_DispatchRefreshMainPlayer);
		Utils.RegisterFunc(L, -3, "GetDefaultHeroGuid", _m_GetDefaultHeroGuid);
		Utils.RegisterFunc(L, -3, "GetHero", _m_GetHero);
		Utils.RegisterFunc(L, -3, "GetNormalHero", _m_GetNormalHero);
		Utils.RegisterFunc(L, -3, "GetNormalHeroNOGC", _m_GetNormalHeroNOGC);
		Utils.RegisterFunc(L, -3, "GetHeroByConfigId", _m_GetHeroByConfigId);
		Utils.RegisterFunc(L, -3, "GetHeroName", _m_GetHeroName);
		Utils.RegisterFunc(L, -3, "GetHeroPlayerName", _m_GetHeroPlayerName);
		Utils.RegisterFunc(L, -3, "GetHeroPetGuid", _m_GetHeroPetGuid);
		Utils.RegisterFunc(L, -3, "GetCharDataInfoList", _m_GetCharDataInfoList);
		Utils.RegisterFunc(L, -3, "GetCharKiboState", _m_GetCharKiboState);
		Utils.RegisterFunc(L, -3, "GetUsingClothingId", _m_GetUsingClothingId);
		Utils.RegisterFunc(L, -3, "HasHeroClothing", _m_HasHeroClothing);
		Utils.RegisterFunc(L, -3, "IsHeroClothingNew", _m_IsHeroClothingNew);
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
				HeroManager o = new HeroManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateHeroEntity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<HeroCreateData>(L, 2) && objectTranslator.Assignable<Action<EntityHandle>>(L, 3))
			{
				HeroCreateData data = (HeroCreateData)objectTranslator.GetObject(L, 2, typeof(HeroCreateData));
				Action<EntityHandle> callback = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 3);
				int value = heroManager.CreateHeroEntity(data, callback);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<HeroCreateData>(L, 2))
			{
				HeroCreateData data2 = (HeroCreateData)objectTranslator.GetObject(L, 2, typeof(HeroCreateData));
				int value2 = heroManager.CreateHeroEntity(data2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroManager.CreateHeroEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetElements(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			int heroId = LuaRef.xlua_tointeger(L, 2);
			List<TDElementType> elements = heroManager.GetElements(heroId);
			objectTranslator.Push(L, elements);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HeroHintInfo(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int hintCode = LuaRef.xlua_tointeger(L, 2);
			heroManager.HeroHintInfo(hintCode);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroNameWithDefault(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				ulong heroId = LuaRef.lua_touint64(L, 2);
				int heroConfigId = LuaRef.xlua_tointeger(L, 3);
				string heroNameWithDefault = heroManager.GetHeroNameWithDefault(heroId, heroConfigId);
				Lua.lua_pushstring(L, heroNameWithDefault);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong heroId2 = LuaRef.lua_touint64(L, 2);
				string heroNameWithDefault2 = heroManager.GetHeroNameWithDefault(heroId2);
				Lua.lua_pushstring(L, heroNameWithDefault2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroManager.GetHeroNameWithDefault!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FormatLevel(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int lv = LuaRef.xlua_tointeger(L, 2);
			string str = heroManager.FormatLevel(lv);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddComma(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long value = LuaRef.lua_toint64(L, 2);
			string str = heroManager.AddComma(value);
			Lua.lua_pushstring(L, str);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SliderChange(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			float num = heroManager.SliderChange(value);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreviewHeroData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				ulong heroId = LuaRef.lua_touint64(L, 2);
				bool isMaxLevel = LuaRef.lua_toboolean(L, 3);
				bool showCurrentProperty = LuaRef.lua_toboolean(L, 4);
				HeroPreviewData previewHeroData = heroManager.GetPreviewHeroData(heroId, isMaxLevel, showCurrentProperty);
				objectTranslator.Push(L, previewHeroData);
				return 1;
			}
			if (num == 3 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				ulong heroId2 = LuaRef.lua_touint64(L, 2);
				bool isMaxLevel2 = LuaRef.lua_toboolean(L, 3);
				HeroPreviewData previewHeroData2 = heroManager.GetPreviewHeroData(heroId2, isMaxLevel2);
				objectTranslator.Push(L, previewHeroData2);
				return 1;
			}
			if (num == 2 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)))
			{
				ulong heroId3 = LuaRef.lua_touint64(L, 2);
				HeroPreviewData previewHeroData3 = heroManager.GetPreviewHeroData(heroId3);
				objectTranslator.Push(L, previewHeroData3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroManager.GetPreviewHeroData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroAllSystemSkills(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			HeroPreviewData heroItemInfo = (HeroPreviewData)objectTranslator.GetObject(L, 2, typeof(HeroPreviewData));
			Dictionary<int, HeroSkillMap> heroAllSystemSkills = heroManager.GetHeroAllSystemSkills(heroItemInfo);
			objectTranslator.Push(L, heroAllSystemSkills);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroSystemSkillList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			HeroPreviewData heroItemInfo = (HeroPreviewData)objectTranslator.GetObject(L, 2, typeof(HeroPreviewData));
			List<HeroSkillMap> heroSystemSkillList = heroManager.GetHeroSystemSkillList(heroItemInfo);
			objectTranslator.Push(L, heroSystemSkillList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroConfigProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<HeroPreviewData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				HeroPreviewData heroData = (HeroPreviewData)objectTranslator.GetObject(L, 2, typeof(HeroPreviewData));
				int lv = LuaRef.xlua_tointeger(L, 3);
				int rank = LuaRef.xlua_tointeger(L, 4);
				Dictionary<int, float> heroConfigProperty = heroManager.GetHeroConfigProperty(heroData, lv, rank);
				objectTranslator.Push(L, heroConfigProperty);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<HeroPreviewData>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				HeroPreviewData heroData2 = (HeroPreviewData)objectTranslator.GetObject(L, 2, typeof(HeroPreviewData));
				int lv2 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, float> heroConfigProperty2 = heroManager.GetHeroConfigProperty(heroData2, lv2);
				objectTranslator.Push(L, heroConfigProperty2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<HeroPreviewData>(L, 2))
			{
				HeroPreviewData heroData3 = (HeroPreviewData)objectTranslator.GetObject(L, 2, typeof(HeroPreviewData));
				Dictionary<int, float> heroConfigProperty3 = heroManager.GetHeroConfigProperty(heroData3);
				objectTranslator.Push(L, heroConfigProperty3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroManager.GetHeroConfigProperty!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroStarGiftByHeroIdAndRank(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<List<int>>(L, 4))
			{
				int configId = LuaRef.xlua_tointeger(L, 2);
				int rank = LuaRef.xlua_tointeger(L, 3);
				List<int> runeIds = (List<int>)objectTranslator.GetObject(L, 4, typeof(List<int>));
				Dictionary<int, float> heroStarGiftByHeroIdAndRank = heroManager.GetHeroStarGiftByHeroIdAndRank(configId, rank, runeIds);
				objectTranslator.Push(L, heroStarGiftByHeroIdAndRank);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int configId2 = LuaRef.xlua_tointeger(L, 2);
				int rank2 = LuaRef.xlua_tointeger(L, 3);
				Dictionary<int, float> heroStarGiftByHeroIdAndRank2 = heroManager.GetHeroStarGiftByHeroIdAndRank(configId2, rank2);
				objectTranslator.Push(L, heroStarGiftByHeroIdAndRank2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroManager.GetHeroStarGiftByHeroIdAndRank!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddRuneAttributes(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			List<int> runeIds = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			Dictionary<int, float> attributeAll = (Dictionary<int, float>)objectTranslator.GetObject(L, 3, typeof(Dictionary<int, float>));
			heroManager.AddRuneAttributes(runeIds, attributeAll);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SortAttrById(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			List<AttrSortData> datas = (List<AttrSortData>)objectTranslator.GetObject(L, 2, typeof(List<AttrSortData>));
			heroManager.SortAttrById(datas);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AutoLvUp(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			Dictionary<int, int> expBookTable = (Dictionary<int, int>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, int>));
			long upExp = LuaRef.lua_toint64(L, 3);
			Dictionary<int, int> o = heroManager.AutoLvUp(expBookTable, upExp);
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqWearPetWithCheck(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			ulong petGuid = LuaRef.lua_touint64(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			heroManager.ReqWearPetWithCheck(heroGuid, petGuid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUpgradeHeroSkill(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			uint skillId = LuaRef.xlua_touint(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			heroManager.ReqUpgradeHeroSkill(heroGuid, skillId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUpgradeHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			LuaTable items = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			heroManager.ReqUpgradeHero(heroGuid, items, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqStarUpHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			heroManager.ReqStarUpHero(heroGuid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGradeUpHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			heroManager.ReqGradeUpHero(heroGuid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqWearPet(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			ulong petGuid = LuaRef.lua_touint64(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			heroManager.ReqWearPet(heroGuid, petGuid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUpdateHeroCharData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			uint heroConfigId = LuaRef.xlua_touint(L, 2);
			uint type = LuaRef.xlua_touint(L, 3);
			LuaTable recordIds = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 5);
			heroManager.ReqUpdateHeroCharData(heroConfigId, type, recordIds, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqHeroRuneEquip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			LuaTable slotIds = (LuaTable)objectTranslator.GetObject(L, 3, typeof(LuaTable));
			LuaTable costItems = (LuaTable)objectTranslator.GetObject(L, 4, typeof(LuaTable));
			bool useGiftItem = LuaRef.lua_toboolean(L, 5);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 6);
			heroManager.ReqHeroRuneEquip(heroGuid, slotIds, costItems, useGiftItem, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RequestHeroRuneEquip(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			int[] slotIds = (int[])objectTranslator.GetObject(L, 3, typeof(int[]));
			TypeItem[] costItems = (TypeItem[])objectTranslator.GetObject(L, 4, typeof(TypeItem[]));
			bool useGiftItem = LuaRef.lua_toboolean(L, 5);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 6);
			heroManager.RequestHeroRuneEquip(heroGuid, slotIds, costItems, useGiftItem, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqUpgradeHeroRune(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 3);
			heroManager.ReqUpgradeHeroRune(heroGuid, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqEquipClothing(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			int clothingId = LuaRef.xlua_tointeger(L, 3);
			Action<bool> callback = objectTranslator.GetDelegate<Action<bool>>(L, 4);
			heroManager.ReqEquipClothing(heroGuid, clothingId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ReqGetCharKibo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			int kiBoConfigId = LuaRef.xlua_tointeger(L, 3);
			OnNetMsgCallback callback = objectTranslator.GetDelegate<OnNetMsgCallback>(L, 4);
			heroManager.ReqGetCharKibo(heroGuid, kiBoConfigId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterNetListener(IntPtr L)
	{
		try
		{
			((HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RegisterNetListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnregisterNetListener(IntPtr L)
	{
		try
		{
			((HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UnregisterNetListener();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnSocket_CSProtoSyncPlayerCharData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			int protoId = LuaRef.xlua_tointeger(L, 2);
			object netInfo = objectTranslator.GetObject(L, 3, typeof(object));
			heroManager.OnSocket_CSProtoSyncPlayerCharData(protoId, netInfo);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncMyPlayerHeroData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			PlayerHerosInfo data = (PlayerHerosInfo)objectTranslator.GetObject(L, 2, typeof(PlayerHerosInfo));
			bool isEnterGame = LuaRef.lua_toboolean(L, 3);
			heroManager.SyncMyPlayerHeroData(data, isEnterGame);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchSyncHeroServerData(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			heroManager.DispatchSyncHeroServerData(heroGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MarkHeroNewRead(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			heroManager.MarkHeroNewRead(heroGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckGradeItemReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool value = heroManager.CheckGradeItemReddot(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTalentRewardReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool value = heroManager.CheckTalentRewardReddot(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTalentRankUpReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool value = heroManager.CheckTalentRankUpReddot(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckTalentBlessReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool value = heroManager.CheckTalentBlessReddot(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckHeroPetReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool value = heroManager.CheckHeroPetReddot(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_getIsCharDataRead(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			uint dataType = LuaRef.xlua_touint(L, 3);
			uint dataId = LuaRef.xlua_touint(L, 4);
			bool isCharDataRead = heroManager.getIsCharDataRead(heroGuid, dataType, dataId);
			LuaRef.lua_pushboolean(L, isCharDataRead);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckHeroCharDataItemReddot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			RedDotNode node = (RedDotNode)objectTranslator.GetObject(L, 2, typeof(RedDotNode));
			bool value = heroManager.CheckHeroCharDataItemReddot(node);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DispatchRefreshMainPlayer(IntPtr L)
	{
		try
		{
			((HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).DispatchRefreshMainPlayer();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetDefaultHeroGuid(IntPtr L)
	{
		try
		{
			ulong defaultHeroGuid = ((HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetDefaultHeroGuid();
			LuaRef.lua_pushuint64(L, defaultHeroGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			switch (LuaRef.lua_gettop(L))
			{
			case 1:
			{
				Dictionary<ulong, Azur.Gameplay.PlayerModule.HeroData> hero2 = heroManager.GetHero();
				objectTranslator.Push(L, hero2);
				return 1;
			}
			case 2:
				if (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2))
				{
					ulong heroGuid = LuaRef.lua_touint64(L, 2);
					Azur.Gameplay.PlayerModule.HeroData hero = heroManager.GetHero(heroGuid);
					objectTranslator.Push(L, hero);
					return 1;
				}
				break;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Azur.Gameplay.PlayerModule.HeroManager.GetHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNormalHero(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<ulong, Azur.Gameplay.PlayerModule.HeroData> normalHero = ((HeroManager)objectTranslator.FastGetCSObj(L, 1)).GetNormalHero();
			objectTranslator.Push(L, normalHero);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNormalHeroNOGC(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Dictionary<ulong, Azur.Gameplay.PlayerModule.HeroData> normalHeroNOGC = ((HeroManager)objectTranslator.FastGetCSObj(L, 1)).GetNormalHeroNOGC();
			objectTranslator.Push(L, normalHeroNOGC);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroByConfigId(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			int heroConfigId = LuaRef.xlua_tointeger(L, 2);
			Azur.Gameplay.PlayerModule.HeroData heroByConfigId = heroManager.GetHeroByConfigId(heroConfigId);
			objectTranslator.Push(L, heroByConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroName(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			string heroName = heroManager.GetHeroName(heroGuid);
			Lua.lua_pushstring(L, heroName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroPlayerName(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			string heroPlayerName = heroManager.GetHeroPlayerName(heroGuid);
			Lua.lua_pushstring(L, heroPlayerName);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroPetGuid(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			ulong heroPetGuid = heroManager.GetHeroPetGuid(heroGuid);
			LuaRef.lua_pushuint64(L, heroPetGuid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharDataInfoList(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HeroManager heroManager = (HeroManager)objectTranslator.FastGetCSObj(L, 1);
			uint heroConfigId = LuaRef.xlua_touint(L, 2);
			Dictionary<uint, HeroCharDataSingle> charDataInfoList = heroManager.GetCharDataInfoList(heroConfigId);
			objectTranslator.Push(L, charDataInfoList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCharKiboState(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			uint charKiboState = heroManager.GetCharKiboState(heroGuid);
			LuaRef.xlua_pushuint(L, charKiboState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUsingClothingId(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			ulong heroGuid = LuaRef.lua_touint64(L, 2);
			int heroConfigId = LuaRef.xlua_tointeger(L, 3);
			int usingClothingId = heroManager.GetUsingClothingId(heroGuid, heroConfigId);
			LuaRef.xlua_pushinteger(L, usingClothingId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasHeroClothing(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothingId = LuaRef.xlua_tointeger(L, 2);
			bool value = heroManager.HasHeroClothing(clothingId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsHeroClothingNew(IntPtr L)
	{
		try
		{
			HeroManager heroManager = (HeroManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int clothingId = LuaRef.xlua_tointeger(L, 2);
			bool value = heroManager.IsHeroClothingNew(clothingId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
