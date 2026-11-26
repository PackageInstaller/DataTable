using System;
using System.Collections.Generic;
using Azur.Gameplay.Task;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesAzurWorldAdapterWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(WorldAdapter);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 85, 0, 0);
		Utils.RegisterFunc(L, -4, "SetLuaMediator", _m_SetLuaMediator_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartStorySimulate", _m_StartStorySimulate_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExitGame", _m_ExitGame_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenPageBigMap", _m_OpenPageBigMap_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanInteract", _m_CheckCanInteract_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCollectionToolTrigger", _m_CheckCollectionToolTrigger_xlua_st_);
		Utils.RegisterFunc(L, -4, "checkCollectionToolBtnShow", _m_checkCollectionToolBtnShow_xlua_st_);
		Utils.RegisterFunc(L, -4, "NotifyPlayerCollectAction", _m_NotifyPlayerCollectAction_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowBlackMask", _m_ShowBlackMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowBlackMaskPro", _m_ShowBlackMaskPro_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowUILoading", _m_ShowUILoading_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetSystemUnlock", _m_GetSystemUnlock_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCanShowButton", _m_GetCanShowButton_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckConditionIsComplete", _m_CheckConditionIsComplete_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetConditionTipDesc", _m_GetConditionTipDesc_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowItemRepairUI", _m_ShowItemRepairUI_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowItemPlayableUI", _m_ShowItemPlayableUI_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsDetectSkillOn", _m_GetIsDetectSkillOn_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerIsUnbelievable", _m_GetPlayerIsUnbelievable_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBattleStaticPosList", _m_GetBattleStaticPosList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetGameTblData", _m_GetGameTblData_xlua_st_);
		Utils.RegisterFunc(L, -4, "setTransferPosId", _m_setTransferPosId_xlua_st_);
		Utils.RegisterFunc(L, -4, "showRewards", _m_showRewards_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowCommonRewards", _m_ShowCommonRewards_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowCommonRewardsWithShowType", _m_ShowCommonRewardsWithShowType_xlua_st_);
		Utils.RegisterFunc(L, -4, "playPetCaptureFailedSound", _m_playPetCaptureFailedSound_xlua_st_);
		Utils.RegisterFunc(L, -4, "StartKiboDuelCountDown", _m_StartKiboDuelCountDown_xlua_st_);
		Utils.RegisterFunc(L, -4, "HideKiboDuelPage", _m_HideKiboDuelPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsGuidComplete", _m_GetIsGuidComplete_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIsLocalGuidComplete", _m_GetIsLocalGuidComplete_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenBlackCutLoading", _m_OpenBlackCutLoading_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowFavorabilityMsg", _m_ShowFavorabilityMsg_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowFullPageReward", _m_ShowFullPageReward_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsFirstGetPet", _m_IsFirstGetPet_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetHomeBuildInteract", _m_SetHomeBuildInteract_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetProductInfoFromLua", _m_SetProductInfoFromLua_xlua_st_);
		Utils.RegisterFunc(L, -4, "CanBuildUpgrade", _m_CanBuildUpgrade_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowRewardMsg", _m_ShowRewardMsg_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowGetEgg", _m_ShowGetEgg_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowFlyMsg", _m_ShowFlyMsg_xlua_st_);
		Utils.RegisterFunc(L, -4, "DoOneRewardDropEnd", _m_DoOneRewardDropEnd_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckObjDiscovered", _m_CheckObjDiscovered_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowPetFavorLevelUpMsg", _m_ShowPetFavorLevelUpMsg_xlua_st_);
		Utils.RegisterFunc(L, -4, "SyncPetAttr", _m_SyncPetAttr_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsBlockBattleByUI", _m_IsBlockBattleByUI_xlua_st_);
		Utils.RegisterFunc(L, -4, "SendSyncHeroServerDataList", _m_SendSyncHeroServerDataList_xlua_st_);
		Utils.RegisterFunc(L, -4, "SendSyncHeroCharData", _m_SendSyncHeroCharData_xlua_st_);
		Utils.RegisterFunc(L, -4, "HeroMarkNew", _m_HeroMarkNew_xlua_st_);
		Utils.RegisterFunc(L, -4, "HeroLevelUp", _m_HeroLevelUp_xlua_st_);
		Utils.RegisterFunc(L, -4, "HeroFavorLevelUp", _m_HeroFavorLevelUp_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetIcon", _m_GetIcon_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetQuality", _m_GetQuality_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetItemQuality", _m_GetItemQuality_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanCatchPet", _m_CheckCanCatchPet_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanScanPet", _m_CheckCanScanPet_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckShowScanPet", _m_CheckShowScanPet_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenPlayableProtoPage", _m_OpenPlayableProtoPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayerUnitLua", _m_PlayerUnitLua_xlua_st_);
		Utils.RegisterFunc(L, -4, "StoryOpenPageMask", _m_StoryOpenPageMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "StoryFadeOutPageMask", _m_StoryFadeOutPageMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "StoryOpenUI", _m_StoryOpenUI_xlua_st_);
		Utils.RegisterFunc(L, -4, "StoryRegisterShortCut", _m_StoryRegisterShortCut_xlua_st_);
		Utils.RegisterFunc(L, -4, "StoryUnRegisterShortCut", _m_StoryUnRegisterShortCut_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterCallBack", _m_UnRegisterCallBack_xlua_st_);
		Utils.RegisterFunc(L, -4, "TaskOpenPage", _m_TaskOpenPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterParamCallBack", _m_RegisterParamCallBack_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterParamCallBack", _m_UnRegisterParamCallBack_xlua_st_);
		Utils.RegisterFunc(L, -4, "OpenTaskPhotoPage", _m_OpenTaskPhotoPage_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatInterimBattleData", _m_CreatInterimBattleData_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldNowLevelByMapId", _m_GetWorldNowLevelByMapId_xlua_st_);
		Utils.RegisterFunc(L, -4, "TickTask", _m_TickTask_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateMapMark", _m_CreateMapMark_xlua_st_);
		Utils.RegisterFunc(L, -4, "ConvertPos2MapAreaId", _m_ConvertPos2MapAreaId_xlua_st_);
		Utils.RegisterFunc(L, -4, "SyncBaseTowerAttr", _m_SyncBaseTowerAttr_xlua_st_);
		Utils.RegisterFunc(L, -4, "SyncDefenseTowerAttr", _m_SyncDefenseTowerAttr_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "BATTLE_ENTER_MAP_ID", "大世界_场景白盒_设置场景ID_MapId");
		Utils.RegisterObject(L, translator, -4, "LEVEL_ENTER_MAP_ID", "大世界_场景白盒_设置关卡ID_MapId");
		Utils.RegisterObject(L, translator, -4, "KIBO_DUEL_ENTER_MAP_ID", "大世界_场景白盒_设置奇波对战模拟器场景ID_MapId");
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
				WorldAdapter o = new WorldAdapter();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLuaMediator_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.SetLuaMediator((LuaTable)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(LuaTable)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartStorySimulate_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.StartStorySimulate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenPageBigMap_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int worldGuid = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out WorldConst.EPagBigMapOpenMode v);
			WorldAdapter.OpenPageBigMap(worldGuid, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanInteract_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldAdapter.CheckCanInteract(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCollectionToolTrigger_xlua_st_(IntPtr L)
	{
		try
		{
			bool isIn = LuaRef.lua_toboolean(L, 1);
			int toolTypeId = LuaRef.xlua_tointeger(L, 2);
			WorldAdapter.CheckCollectionToolTrigger(isIn, toolTypeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_checkCollectionToolBtnShow_xlua_st_(IntPtr L)
	{
		try
		{
			bool isIn = LuaRef.lua_toboolean(L, 1);
			int toolTypeId = LuaRef.xlua_tointeger(L, 2);
			WorldAdapter.checkCollectionToolBtnShow(isIn, toolTypeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_NotifyPlayerCollectAction_xlua_st_(IntPtr L)
	{
		try
		{
			bool isCollecting = LuaRef.lua_toboolean(L, 1);
			int toolTypeId = LuaRef.xlua_tointeger(L, 2);
			WorldAdapter.NotifyPlayerCollectAction(isCollecting, toolTypeId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowBlackMask_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				float coveredTime = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn = LuaRef.lua_toboolean(L, 2);
				bool fadeOut = LuaRef.lua_toboolean(L, 3);
				bool completeClose = LuaRef.lua_toboolean(L, 4);
				bool pauseTime = LuaRef.lua_toboolean(L, 5);
				WorldAdapter.ShowBlackMask(coveredTime, fadeIn, fadeOut, completeClose, pauseTime);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float coveredTime2 = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn2 = LuaRef.lua_toboolean(L, 2);
				bool fadeOut2 = LuaRef.lua_toboolean(L, 3);
				bool completeClose2 = LuaRef.lua_toboolean(L, 4);
				WorldAdapter.ShowBlackMask(coveredTime2, fadeIn2, fadeOut2, completeClose2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				float coveredTime3 = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn3 = LuaRef.lua_toboolean(L, 2);
				bool fadeOut3 = LuaRef.lua_toboolean(L, 3);
				WorldAdapter.ShowBlackMask(coveredTime3, fadeIn3, fadeOut3);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				float coveredTime4 = (float)LuaRef.lua_tonumber(L, 1);
				bool fadeIn4 = LuaRef.lua_toboolean(L, 2);
				WorldAdapter.ShowBlackMask(coveredTime4, fadeIn4);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				WorldAdapter.ShowBlackMask((float)LuaRef.lua_tonumber(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.ShowBlackMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowBlackMaskPro_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				float fadeInTime = (float)LuaRef.lua_tonumber(L, 1);
				float stayTime = (float)LuaRef.lua_tonumber(L, 2);
				float fadeOutTime = (float)LuaRef.lua_tonumber(L, 3);
				bool forbidInput = LuaRef.lua_toboolean(L, 4);
				bool pauseTime = LuaRef.lua_toboolean(L, 5);
				WorldAdapter.ShowBlackMaskPro(fadeInTime, stayTime, fadeOutTime, forbidInput, pauseTime);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				float fadeInTime2 = (float)LuaRef.lua_tonumber(L, 1);
				float stayTime2 = (float)LuaRef.lua_tonumber(L, 2);
				float fadeOutTime2 = (float)LuaRef.lua_tonumber(L, 3);
				bool forbidInput2 = LuaRef.lua_toboolean(L, 4);
				WorldAdapter.ShowBlackMaskPro(fadeInTime2, stayTime2, fadeOutTime2, forbidInput2);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				float fadeInTime3 = (float)LuaRef.lua_tonumber(L, 1);
				float stayTime3 = (float)LuaRef.lua_tonumber(L, 2);
				float fadeOutTime3 = (float)LuaRef.lua_tonumber(L, 3);
				WorldAdapter.ShowBlackMaskPro(fadeInTime3, stayTime3, fadeOutTime3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.ShowBlackMaskPro!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowUILoading_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.ShowUILoading();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetSystemUnlock_xlua_st_(IntPtr L)
	{
		try
		{
			bool systemUnlock = WorldAdapter.GetSystemUnlock(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, systemUnlock);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCanShowButton_xlua_st_(IntPtr L)
	{
		try
		{
			bool canShowButton = WorldAdapter.GetCanShowButton(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, canShowButton);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckConditionIsComplete_xlua_st_(IntPtr L)
	{
		try
		{
			string conditionString = Lua.lua_tostring(L, 1);
			bool isGroup = LuaRef.lua_toboolean(L, 2);
			bool value = WorldAdapter.CheckConditionIsComplete(conditionString, isGroup);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetConditionTipDesc_xlua_st_(IntPtr L)
	{
		try
		{
			string conditionString = Lua.lua_tostring(L, 1);
			bool isGroup = LuaRef.lua_toboolean(L, 2);
			string conditionTipDesc = WorldAdapter.GetConditionTipDesc(conditionString, isGroup);
			Lua.lua_pushstring(L, conditionTipDesc);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowItemRepairUI_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int repairId = LuaRef.xlua_tointeger(L, 1);
			string title = Lua.lua_tostring(L, 2);
			string content = Lua.lua_tostring(L, 3);
			Action confirmCallback = objectTranslator.GetDelegate<Action>(L, 4);
			Action cancelCallback = objectTranslator.GetDelegate<Action>(L, 5);
			WorldAdapter.ShowItemRepairUI(repairId, title, content, confirmCallback, cancelCallback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowItemPlayableUI_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<List<int>> rewards = (List<List<int>>)objectTranslator.GetObject(L, 1, typeof(List<List<int>>));
			string title = Lua.lua_tostring(L, 2);
			string content = Lua.lua_tostring(L, 3);
			Action confirmCallback = objectTranslator.GetDelegate<Action>(L, 4);
			Action cancelCallback = objectTranslator.GetDelegate<Action>(L, 5);
			WorldAdapter.ShowItemPlayableUI(rewards, title, content, confirmCallback, cancelCallback);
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
			bool isDetectSkillOn = WorldAdapter.GetIsDetectSkillOn();
			LuaRef.lua_pushboolean(L, isDetectSkillOn);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerIsUnbelievable_xlua_st_(IntPtr L)
	{
		try
		{
			bool playerIsUnbelievable = WorldAdapter.GetPlayerIsUnbelievable();
			LuaRef.lua_pushboolean(L, playerIsUnbelievable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBattleStaticPosList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<Vector3> battleStaticPosList = WorldAdapter.GetBattleStaticPosList();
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
				string vDefault = Lua.lua_tostring(L, 2);
				string gameTblData = WorldAdapter.GetGameTblData(key, vDefault);
				Lua.lua_pushstring(L, gameTblData);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				string gameTblData2 = WorldAdapter.GetGameTblData(Lua.lua_tostring(L, 1));
				Lua.lua_pushstring(L, gameTblData2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.GetGameTblData!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_setTransferPosId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int posId = LuaRef.xlua_tointeger(L, 1);
			Action callback = objectTranslator.GetDelegate<Action>(L, 2);
			WorldAdapter.setTransferPosId(posId, callback);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_showRewards_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				List<WorldRewardData> dataList = (List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>));
				bool isFly = LuaRef.lua_toboolean(L, 2);
				string title = Lua.lua_tostring(L, 3);
				uint srcId = LuaRef.xlua_touint(L, 4);
				WorldAdapter.showRewards(dataList, isFly, title, srcId);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				List<WorldRewardData> dataList2 = (List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>));
				bool isFly2 = LuaRef.lua_toboolean(L, 2);
				string title2 = Lua.lua_tostring(L, 3);
				WorldAdapter.showRewards(dataList2, isFly2, title2);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				List<WorldRewardData> dataList3 = (List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>));
				bool isFly3 = LuaRef.lua_toboolean(L, 2);
				WorldAdapter.showRewards(dataList3, isFly3);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1))
			{
				WorldAdapter.showRewards((List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.showRewards!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowCommonRewards_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				List<WorldRewardData> dataList = (List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>));
				int srcId = LuaRef.xlua_tointeger(L, 2);
				string title = Lua.lua_tostring(L, 3);
				WorldAdapter.ShowCommonRewards(dataList, srcId, title);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				List<WorldRewardData> dataList2 = (List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>));
				int srcId2 = LuaRef.xlua_tointeger(L, 2);
				WorldAdapter.ShowCommonRewards(dataList2, srcId2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.ShowCommonRewards!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowCommonRewardsWithShowType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				List<WorldRewardData> dataList = (List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>));
				int showType = LuaRef.xlua_tointeger(L, 2);
				string title = Lua.lua_tostring(L, 3);
				WorldAdapter.ShowCommonRewardsWithShowType(dataList, showType, title);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<WorldRewardData>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				List<WorldRewardData> dataList2 = (List<WorldRewardData>)objectTranslator.GetObject(L, 1, typeof(List<WorldRewardData>));
				int showType2 = LuaRef.xlua_tointeger(L, 2);
				WorldAdapter.ShowCommonRewardsWithShowType(dataList2, showType2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.ShowCommonRewardsWithShowType!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_playPetCaptureFailedSound_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.playPetCaptureFailedSound(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StartKiboDuelCountDown_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.StartKiboDuelCountDown();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HideKiboDuelPage_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.HideKiboDuelPage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsGuidComplete_xlua_st_(IntPtr L)
	{
		try
		{
			int guide = LuaRef.xlua_tointeger(L, 1);
			bool isCheckOne = LuaRef.lua_toboolean(L, 2);
			bool isGuidComplete = WorldAdapter.GetIsGuidComplete(guide, isCheckOne);
			LuaRef.lua_pushboolean(L, isGuidComplete);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIsLocalGuidComplete_xlua_st_(IntPtr L)
	{
		try
		{
			bool isLocalGuidComplete = WorldAdapter.GetIsLocalGuidComplete(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, isLocalGuidComplete);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenBlackCutLoading_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.OpenBlackCutLoading(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFavorabilityMsg_xlua_st_(IntPtr L)
	{
		try
		{
			int roleId = LuaRef.xlua_tointeger(L, 1);
			int favorability = LuaRef.xlua_tointeger(L, 2);
			WorldAdapter.ShowFavorabilityMsg(roleId, favorability);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFullPageReward_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<CommonItem> dataList = (List<CommonItem>)objectTranslator.GetObject(L, 1, typeof(List<CommonItem>));
			Action closeCallback = objectTranslator.GetDelegate<Action>(L, 2);
			string title = Lua.lua_tostring(L, 3);
			WorldAdapter.ShowFullPageReward(dataList, closeCallback, title);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsFirstGetPet_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldAdapter.IsFirstGetPet(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHomeBuildInteract_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				uint guid = LuaRef.xlua_touint(L, 1);
				bool isPet = LuaRef.lua_toboolean(L, 2);
				bool forceRefresh = LuaRef.lua_toboolean(L, 3);
				WorldAdapter.SetHomeBuildInteract(guid, isPet, forceRefresh);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				uint guid2 = LuaRef.xlua_touint(L, 1);
				bool isPet2 = LuaRef.lua_toboolean(L, 2);
				WorldAdapter.SetHomeBuildInteract(guid2, isPet2);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				WorldAdapter.SetHomeBuildInteract(LuaRef.xlua_touint(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.SetHomeBuildInteract!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetProductInfoFromLua_xlua_st_(IntPtr L)
	{
		try
		{
			uint buildGuid = LuaRef.xlua_touint(L, 1);
			uint productGuid = LuaRef.xlua_touint(L, 2);
			WorldAdapter.SetProductInfoFromLua(buildGuid, productGuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanBuildUpgrade_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldAdapter.CanBuildUpgrade(LuaRef.xlua_touint(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowRewardMsg_xlua_st_(IntPtr L)
	{
		try
		{
			int itemType = LuaRef.xlua_tointeger(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			int itemNum = LuaRef.xlua_tointeger(L, 3);
			WorldAdapter.ShowRewardMsg(itemType, itemId, itemNum);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowGetEgg_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.ShowGetEgg(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowFlyMsg_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				string msgStrOrKey = Lua.lua_tostring(L, 1);
				bool isWordsKey = LuaRef.lua_toboolean(L, 2);
				string param = Lua.lua_tostring(L, 3);
				float showTime = (float)LuaRef.lua_tonumber(L, 4);
				WorldAdapter.ShowFlyMsg(msgStrOrKey, isWordsKey, param, showTime);
				return 0;
			}
			if (num == 3 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				string msgStrOrKey2 = Lua.lua_tostring(L, 1);
				bool isWordsKey2 = LuaRef.lua_toboolean(L, 2);
				string param2 = Lua.lua_tostring(L, 3);
				WorldAdapter.ShowFlyMsg(msgStrOrKey2, isWordsKey2, param2);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				string msgStrOrKey3 = Lua.lua_tostring(L, 1);
				bool isWordsKey3 = LuaRef.lua_toboolean(L, 2);
				WorldAdapter.ShowFlyMsg(msgStrOrKey3, isWordsKey3);
				return 0;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				WorldAdapter.ShowFlyMsg(Lua.lua_tostring(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.ShowFlyMsg!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DoOneRewardDropEnd_xlua_st_(IntPtr L)
	{
		try
		{
			ulong guid = LuaRef.lua_touint64(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			int itemNnum = LuaRef.xlua_tointeger(L, 3);
			int itemType = LuaRef.xlua_tointeger(L, 4);
			int sourcetype = LuaRef.xlua_tointeger(L, 5);
			int sourceToolType = LuaRef.xlua_tointeger(L, 6);
			int src = LuaRef.xlua_tointeger(L, 7);
			WorldAdapter.DoOneRewardDropEnd(guid, itemId, itemNnum, itemType, sourcetype, sourceToolType, src);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckObjDiscovered_xlua_st_(IntPtr L)
	{
		try
		{
			int mapId = LuaRef.xlua_tointeger(L, 1);
			int objectId = LuaRef.xlua_tointeger(L, 2);
			bool value = WorldAdapter.CheckObjDiscovered(mapId, objectId);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowPetFavorLevelUpMsg_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.ShowPetFavorLevelUpMsg(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncPetAttr_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.SyncPetAttr(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsBlockBattleByUI_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldAdapter.IsBlockBattleByUI();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SendSyncHeroServerDataList_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.SendSyncHeroServerDataList();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SendSyncHeroCharData_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.SendSyncHeroCharData();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HeroMarkNew_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.HeroMarkNew(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HeroLevelUp_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.HeroLevelUp(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HeroFavorLevelUp_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.HeroFavorLevelUp(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetIcon_xlua_st_(IntPtr L)
	{
		try
		{
			int itemType = LuaRef.xlua_tointeger(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			string icon = WorldAdapter.GetIcon(itemType, itemId);
			Lua.lua_pushstring(L, icon);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetQuality_xlua_st_(IntPtr L)
	{
		try
		{
			int itemType = LuaRef.xlua_tointeger(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			int quality = WorldAdapter.GetQuality(itemType, itemId);
			LuaRef.xlua_pushinteger(L, quality);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetItemQuality_xlua_st_(IntPtr L)
	{
		try
		{
			int itemType = LuaRef.xlua_tointeger(L, 1);
			int itemId = LuaRef.xlua_tointeger(L, 2);
			int itemQuality = WorldAdapter.GetItemQuality(itemType, itemId);
			LuaRef.xlua_pushinteger(L, itemQuality);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanCatchPet_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldAdapter.CheckCanCatchPet();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanScanPet_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldAdapter.CheckCanScanPet();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckShowScanPet_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = WorldAdapter.CheckShowScanPet();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenPlayableProtoPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<string> stringKeys = (List<string>)objectTranslator.GetObject(L, 1, typeof(List<string>));
			List<int> playableObject = (List<int>)objectTranslator.GetObject(L, 2, typeof(List<int>));
			List<List<float>> cameraParams = (List<List<float>>)objectTranslator.GetObject(L, 3, typeof(List<List<float>>));
			objectTranslator.Get(L, 4, out Vector3 val);
			List<float> otherParams = (List<float>)objectTranslator.GetObject(L, 5, typeof(List<float>));
			GameObject go = (GameObject)objectTranslator.GetObject(L, 6, typeof(GameObject));
			WorldAdapter.OpenPlayableProtoPage(stringKeys, playableObject, cameraParams, val, otherParams, go);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayerUnitLua_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.PlayerUnitLua(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoryOpenPageMask_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<StoryPageMaskParam>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				StoryPageMaskParam param = (StoryPageMaskParam)objectTranslator.GetObject(L, 1, typeof(StoryPageMaskParam));
				bool killAll = LuaRef.lua_toboolean(L, 2);
				WorldAdapter.StoryOpenPageMask(param, killAll);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<StoryPageMaskParam>(L, 1))
			{
				WorldAdapter.StoryOpenPageMask((StoryPageMaskParam)objectTranslator.GetObject(L, 1, typeof(StoryPageMaskParam)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.Azur.WorldAdapter.StoryOpenPageMask!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoryFadeOutPageMask_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.StoryFadeOutPageMask();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoryOpenUI_xlua_st_(IntPtr L)
	{
		try
		{
			string pageName = Lua.lua_tostring(L, 1);
			string uiParam = Lua.lua_tostring(L, 2);
			WorldAdapter.StoryOpenUI(pageName, uiParam);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoryRegisterShortCut_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string pageName = Lua.lua_tostring(L, 1);
			objectTranslator.Get(L, 2, out EInputKeyType v);
			Action action = objectTranslator.GetDelegate<Action>(L, 3);
			WorldAdapter.StoryRegisterShortCut(pageName, v, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoryUnRegisterShortCut_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.StoryUnRegisterShortCut(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterCallBack_xlua_st_(IntPtr L)
	{
		try
		{
			int taskId = LuaRef.xlua_tointeger(L, 1);
			int nodeId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			WorldAdapter.UnRegisterCallBack(taskId, nodeId, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TaskOpenPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			string pageName = Lua.lua_tostring(L, 1);
			int taskId = LuaRef.xlua_tointeger(L, 2);
			int nodeId = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			bool isOver = LuaRef.lua_toboolean(L, 5);
			Action pageCall = objectTranslator.GetDelegate<Action>(L, 6);
			Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 7);
			WorldAdapter.TaskOpenPage(pageName, taskId, nodeId, index, isOver, pageCall, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterParamCallBack_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int taskId = LuaRef.xlua_tointeger(L, 1);
			int nodeId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			Action<string> action = objectTranslator.GetDelegate<Action<string>>(L, 4);
			WorldAdapter.RegisterParamCallBack(taskId, nodeId, index, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterParamCallBack_xlua_st_(IntPtr L)
	{
		try
		{
			int taskId = LuaRef.xlua_tointeger(L, 1);
			int nodeId = LuaRef.xlua_tointeger(L, 2);
			int index = LuaRef.xlua_tointeger(L, 3);
			WorldAdapter.UnRegisterParamCallBack(taskId, nodeId, index);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OpenTaskPhotoPage_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskCondPhotoSceneData data = (TaskCondPhotoSceneData)objectTranslator.GetObject(L, 1, typeof(TaskCondPhotoSceneData));
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			int targetEntity = LuaRef.xlua_tointeger(L, 4);
			Action<bool> successCallBack = objectTranslator.GetDelegate<Action<bool>>(L, 5);
			WorldAdapter.OpenTaskPhotoPage(data, val, val2, targetEntity, successCallBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatInterimBattleData_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<int> heroTeam = (List<int>)objectTranslator.GetObject(L, 1, typeof(List<int>));
			int battleId = LuaRef.xlua_tointeger(L, 2);
			Action<bool> isWinCallBack = objectTranslator.GetDelegate<Action<bool>>(L, 3);
			WorldAdapter.CreatInterimBattleData(heroTeam, battleId, isWinCallBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldNowLevelByMapId_xlua_st_(IntPtr L)
	{
		try
		{
			int worldNowLevelByMapId = WorldAdapter.GetWorldNowLevelByMapId(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, worldNowLevelByMapId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TickTask_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.TickTask();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMapMark_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int mapId = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			WorldAdapter.CreateMapMark(mapId, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertPos2MapAreaId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			int value = WorldAdapter.ConvertPos2MapAreaId(val);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncBaseTowerAttr_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.SyncBaseTowerAttr(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SyncDefenseTowerAttr_xlua_st_(IntPtr L)
	{
		try
		{
			WorldAdapter.SyncDefenseTowerAttr(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}
}
