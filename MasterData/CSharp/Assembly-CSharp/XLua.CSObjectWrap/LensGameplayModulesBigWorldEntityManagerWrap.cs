using System;
using System.Collections.Generic;
using Azur.Gameplay.PlayerModule;
using Gameplay.Modules.HomeDorm;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using XLua.LuaDLL;
using YooAsset;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldEntityManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(EntityManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 27, 1, 1);
		Utils.RegisterFunc(L, -3, "UpdateBattleFields", _m_UpdateBattleFields);
		Utils.RegisterFunc(L, -3, "LateUpdateBattleFields", _m_LateUpdateBattleFields);
		Utils.RegisterFunc(L, -3, "ResetBattleFields", _m_ResetBattleFields);
		Utils.RegisterFunc(L, -3, "ResetControllables", _m_ResetControllables);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "Start", _m_Start);
		Utils.RegisterFunc(L, -3, "EnterGame", _m_EnterGame);
		Utils.RegisterFunc(L, -3, "GetOrCreateFrameUpdateData", _m_GetOrCreateFrameUpdateData);
		Utils.RegisterFunc(L, -3, "StopFrameUpdateOne", _m_StopFrameUpdateOne);
		Utils.RegisterFunc(L, -3, "Update", _m_Update);
		Utils.RegisterFunc(L, -3, "LateUpdate", _m_LateUpdate);
		Utils.RegisterFunc(L, -3, "FixedUpdate", _m_FixedUpdate);
		Utils.RegisterFunc(L, -3, "LateFixedUpdate", _m_LateFixedUpdate);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "Dispose", _m_Dispose);
		Utils.RegisterFunc(L, -3, "Pause", _m_Pause);
		Utils.RegisterFunc(L, -3, "Resume", _m_Resume);
		Utils.RegisterFunc(L, -3, "GetRoot", _m_GetRoot);
		Utils.RegisterFunc(L, -3, "UpdatePlayers", _m_UpdatePlayers);
		Utils.RegisterFunc(L, -3, "LateUpdatePlayers", _m_LateUpdatePlayers);
		Utils.RegisterFunc(L, -3, "ResetPlayers", _m_ResetPlayers);
		Utils.RegisterFunc(L, -3, "UpdateItems", _m_UpdateItems);
		Utils.RegisterFunc(L, -3, "LateUpdateItems", _m_LateUpdateItems);
		Utils.RegisterFunc(L, -3, "ResetItems", _m_ResetItems);
		Utils.RegisterFunc(L, -3, "ResetMonsters", _m_ResetMonsters);
		Utils.RegisterFunc(L, -3, "ResetPets", _m_ResetPets);
		Utils.RegisterFunc(L, -3, "ResetWorldEntities", _m_ResetWorldEntities);
		Utils.RegisterFunc(L, -2, "_references", _g_get__references);
		Utils.RegisterFunc(L, -1, "_references", _s_set__references);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 158, 12, 7);
		Utils.RegisterFunc(L, -4, "CreateKiBoBossEntity", _m_CreateKiBoBossEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKiBoBoss", _m_GetKiBoBoss_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateBaseTowerEntity", _m_CreateBaseTowerEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateDefenseTowerEntity", _m_CreateDefenseTowerEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKiBoList", _m_GetKiBoList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKiBoCardList", _m_GetKiBoCardList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKiBoBySourcePetUid", _m_GetKiBoBySourcePetUid_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKiBoEntityList", _m_GetKiBoEntityList_xlua_st_);
		Utils.RegisterFunc(L, -4, "RegisterKiBoSpHpChangeEvent", _m_RegisterKiBoSpHpChangeEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "UnRegisterKiBoSpHpChangeEvent", _m_UnRegisterKiBoSpHpChangeEvent_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKiBoSpHpInfo", _m_GetKiBoSpHpInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllPlayerKibo", _m_GetAllPlayerKibo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTowerNearestKiBoElementType", _m_GetTowerNearestKiBoElementType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNumMaxElementKiBoElementType", _m_GetNumMaxElementKiBoElementType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBaseTower", _m_GetBaseTower_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateKiBoEntity", _m_CreateKiBoEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "PreloadAllPlayerKibo", _m_PreloadAllPlayerKibo_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateSummonKiBoMonsterEntity", _m_CreateSummonKiBoMonsterEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateKiBoAIFriendEntity", _m_CreateKiBoAIFriendEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "BuildNestCoopKiBoPropertyInitInfoFormServer", _m_BuildNestCoopKiBoPropertyInitInfoFormServer_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateNestCoopKiBoEntityTaskByServer", _m_CreateNestCoopKiBoEntityTaskByServer_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetNestCoopTowerEntity", _m_GetNestCoopTowerEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearNestCoopEntity", _m_ClearNestCoopEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "TriggerDead", _m_TriggerDead_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnEntityDead", _m_OnEntityDead_xlua_st_);
		Utils.RegisterFunc(L, -4, "TriggerOverHurt", _m_TriggerOverHurt_xlua_st_);
		Utils.RegisterFunc(L, -4, "TriggerRevive", _m_TriggerRevive_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateBattleFieldEntity", _m_CreateBattleFieldEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetBattleField", _m_GetBattleField_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveBattleField", _m_RemoveBattleField_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearBullets", _m_ClearBullets_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnServerDeleteCatchBullet", _m_OnServerDeleteCatchBullet_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateControllableEntity", _m_CreateControllableEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetControllableUUID", _m_GetControllableUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetControllableEntity", _m_GetControllableEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetControllableByUUID", _m_GetControllableByUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateDefaultAvatarEntity", _m_CreateDefaultAvatarEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetEntity", _m_GetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetKiboEntity", _m_GetKiboEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAliveEntity", _m_GetAliveEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAliveEntityToWorldMapId", _m_GetAliveEntityToWorldMapId_xlua_st_);
		Utils.RegisterFunc(L, -4, "Walk_Unsafe", _m_Walk_Unsafe_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllAliveEntity", _m_GetAllAliveEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllEntitiesByCampMask", _m_GetAllEntitiesByCampMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllEntities", _m_GetAllEntities_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveEntityWithEntityId", _m_RemoveEntityWithEntityId_xlua_st_);
		Utils.RegisterFunc(L, -4, "ResetEntityUUID", _m_ResetEntityUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsEntityDead", _m_IsEntityDead_xlua_st_);
		Utils.RegisterFunc(L, -4, "GenerateRandomEntityId", _m_GenerateRandomEntityId_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckIsInRemoveCache", _m_CheckIsInRemoveCache_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshEntityBeforeUpdateList", _m_RefreshEntityBeforeUpdateList_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddOnEntityDeadHandler", _m_AddOnEntityDeadHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveOnEntityDeadHandler", _m_RemoveOnEntityDeadHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddOnEntityDyingHandler", _m_AddOnEntityDyingHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveOnEntityDyingHandler", _m_RemoveOnEntityDyingHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "AddEntityOnRemoveHandler", _m_AddEntityOnRemoveHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveEntityOnRemoveHandler", _m_RemoveEntityOnRemoveHandler_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHeroModelConstId", _m_GetHeroModelConstId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMainHeroEmptyPath", _m_GetMainHeroEmptyPath_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetAllHudVisible", _m_SetAllHudVisible_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPreloadComponent", _m_GetPreloadComponent_xlua_st_);
		Utils.RegisterFunc(L, -4, "DebugAllEntity", _m_DebugAllEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CaptureSnapshotEntityPreloadCom", _m_CaptureSnapshotEntityPreloadCom_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeEntityFramesUpdateState", _m_ChangeEntityFramesUpdateState_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshModEntityState", _m_RefreshModEntityState_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshModEntityStateAll", _m_RefreshModEntityStateAll_xlua_st_);
		Utils.RegisterFunc(L, -4, "GMOutput", _m_GMOutput_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateGmEntity", _m_CreateGmEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatePlayer", _m_CreatePlayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetMainPlayer", _m_SetMainPlayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerList", _m_GetPlayerList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayer", _m_GetPlayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemovePlayer", _m_RemovePlayer_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateAvatarHero", _m_CreateAvatarHero_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHero", _m_GetHero_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHeroByConfigId", _m_GetHeroByConfigId_xlua_st_);
		Utils.RegisterFunc(L, -4, "HeroMoveCommand", _m_HeroMoveCommand_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPlayerByUUID", _m_GetPlayerByUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAliveEntityByUUID", _m_GetAliveEntityByUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAliveEntityByUUIDFast", _m_GetAliveEntityByUUIDFast_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHeroByUUID", _m_GetHeroByUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllHeroes", _m_GetAllHeroes_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllLocalHeroes", _m_GetAllLocalHeroes_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllLocalPets", _m_GetAllLocalPets_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAliveHeros", _m_GetAliveHeros_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAliveHeroesOffField", _m_GetAliveHeroesOffField_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsControlEntity", _m_IsControlEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsAliveHero", _m_IsAliveHero_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateHomePetEntity", _m_CreateHomePetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHomePetEntity", _m_GetHomePetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetHomePetList", _m_GetHomePetList_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateHomeShowPetEntity", _m_CreateHomeShowPetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsPreIndependent", _m_IsPreIndependent_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemovePreIndependent", _m_RemovePreIndependent_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllItems", _m_GetAllItems_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateItem", _m_CreateItem_xlua_st_);
		Utils.RegisterFunc(L, -4, "HideOwnerItemEntity", _m_HideOwnerItemEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateKiBoFieldEntity", _m_CreateKiBoFieldEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateKiBoRingNpcEntity", _m_CreateKiBoRingNpcEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateKiBoNpcEntity", _m_CreateKiBoNpcEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateMonsterEntity", _m_CreateMonsterEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetHeroIgnoreHurt", _m_SetHeroIgnoreHurt_xlua_st_);
		Utils.RegisterFunc(L, -4, "ConvertUUID2WorldObjInfo", _m_ConvertUUID2WorldObjInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFightObjType", _m_GetFightObjType_xlua_st_);
		Utils.RegisterFunc(L, -4, "ConvertHeightEightID2FightType", _m_ConvertHeightEightID2FightType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMonsterUUID", _m_GetMonsterUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUUID", _m_GetUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMonsterEntity", _m_GetMonsterEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMonsterByUUID", _m_GetMonsterByUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllMonsters", _m_GetAllMonsters_xlua_st_);
		Utils.RegisterFunc(L, -4, "HasBoss", _m_HasBoss_xlua_st_);
		Utils.RegisterFunc(L, -4, "ShowOrHideAllMonsterHud", _m_ShowOrHideAllMonsterHud_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateMountEntity", _m_CreateMountEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMountIgnoreHit", _m_GetMountIgnoreHit_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckOutMount", _m_CheckOutMount_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCreateMount", _m_CheckCreateMount_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCanOperateFly", _m_CheckCanOperateFly_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCreatMountSpace", _m_CheckCreatMountSpace_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshPetEntity", _m_RefreshPetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshPetSkillInfo", _m_RefreshPetSkillInfo_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatePetEntity", _m_CreatePetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetEntity", _m_GetPetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPetByUUID", _m_GetPetByUUID_xlua_st_);
		Utils.RegisterFunc(L, -4, "CheckCreatePetSpace", _m_CheckCreatePetSpace_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMount", _m_GetMount_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetAllPets", _m_GetAllPets_xlua_st_);
		Utils.RegisterFunc(L, -4, "PetDecryptRoulette", _m_PetDecryptRoulette_xlua_st_);
		Utils.RegisterFunc(L, -4, "PetDecryptFinish", _m_PetDecryptFinish_xlua_st_);
		Utils.RegisterFunc(L, -4, "RefreshPetPosition", _m_RefreshPetPosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatePhotoEntity", _m_CreatePhotoEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetPhotoEntity", _m_GetPhotoEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatePlaythroughEntity", _m_CreatePlaythroughEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateSummonItem", _m_CreateSummonItem_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateSummonKiBoMonster", _m_CreateSummonKiBoMonster_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearSummonItems", _m_ClearSummonItems_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearSummons", _m_ClearSummons_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnCreateSummonSuccess", _m_OnCreateSummonSuccess_xlua_st_);
		Utils.RegisterFunc(L, -4, "OnCreateSummonFailed", _m_OnCreateSummonFailed_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsSummonCreateFailed", _m_IsSummonCreateFailed_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateUIHeroEntity", _m_CreateUIHeroEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearUIHeroEntity", _m_ClearUIHeroEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearUIHeroEntityByConfigId", _m_ClearUIHeroEntityByConfigId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIEntityLodLevel", _m_GetUIEntityLodLevel_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIEntityLodLevelInt", _m_GetUIEntityLodLevelInt_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateUIPetEntity", _m_CreateUIPetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearUIPetEntity", _m_ClearUIPetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearUIPetEntityByConfigId", _m_ClearUIPetEntityByConfigId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetUIPetEntity", _m_GetUIPetEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsEntityHide", _m_IsEntityHide_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetEntityHide", _m_SetEntityHide_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetControllingHeroEntityHide", _m_SetControllingHeroEntityHide_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetControllingPetEntityHide", _m_SetControllingPetEntityHide_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetResidentEntityId", _m_GetResidentEntityId_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetWorldEntitiesByType", _m_GetWorldEntitiesByType_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeNpcAnimatorUseLod", _m_ChangeNpcAnimatorUseLod_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateHomeDormFurnitureEntity", _m_CreateHomeDormFurnitureEntity_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "InvalidEntityIndex", -1);
		Utils.RegisterFunc(L, -2, "MainPlayer", _g_get_MainPlayer);
		Utils.RegisterFunc(L, -2, "ControllingEntity", _g_get_ControllingEntity);
		Utils.RegisterFunc(L, -2, "ControllingHeroEntity", _g_get_ControllingHeroEntity);
		Utils.RegisterFunc(L, -2, "IsHeroIgnoreHurt", _g_get_IsHeroIgnoreHurt);
		Utils.RegisterFunc(L, -2, "ControllingPetEntity", _g_get_ControllingPetEntity);
		Utils.RegisterFunc(L, -2, "entityBirthHandler", _g_get_entityBirthHandler);
		Utils.RegisterFunc(L, -2, "entityDeadHandler", _g_get_entityDeadHandler);
		Utils.RegisterFunc(L, -2, "entityDyingHandler", _g_get_entityDyingHandler);
		Utils.RegisterFunc(L, -2, "entityOnRemoveHandler", _g_get_entityOnRemoveHandler);
		Utils.RegisterFunc(L, -2, "s_GoActiveEnableUpdate", _g_get_s_GoActiveEnableUpdate);
		Utils.RegisterFunc(L, -2, "entityLog", _g_get_entityLog);
		Utils.RegisterFunc(L, -2, "AVATAR_OBJ_MODEL_INDEX", _g_get_AVATAR_OBJ_MODEL_INDEX);
		Utils.RegisterFunc(L, -1, "entityBirthHandler", _s_set_entityBirthHandler);
		Utils.RegisterFunc(L, -1, "entityDeadHandler", _s_set_entityDeadHandler);
		Utils.RegisterFunc(L, -1, "entityDyingHandler", _s_set_entityDyingHandler);
		Utils.RegisterFunc(L, -1, "entityOnRemoveHandler", _s_set_entityOnRemoveHandler);
		Utils.RegisterFunc(L, -1, "s_GoActiveEnableUpdate", _s_set_s_GoActiveEnableUpdate);
		Utils.RegisterFunc(L, -1, "entityLog", _s_set_entityLog);
		Utils.RegisterFunc(L, -1, "AVATAR_OBJ_MODEL_INDEX", _s_set_AVATAR_OBJ_MODEL_INDEX);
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
				EntityManager o = new EntityManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateKiBoBossEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateKiBoBossData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateKiBoBossEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoBoss_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle kiBoBoss = EntityManager.GetKiBoBoss();
			objectTranslator.Push(L, kiBoBoss);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBaseTowerEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateBaseTowerData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateBaseTowerEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateDefenseTowerEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateDefenseTowerData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateDefenseTowerEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && objectTranslator.Assignable<List<EntityHandle>>(L, 1))
			{
				EntityManager.GetKiBoList((List<EntityHandle>)objectTranslator.GetObject(L, 1, typeof(List<EntityHandle>)));
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<EntityHandle>>(L, 1) && objectTranslator.Assignable<EEntityType>(L, 2))
			{
				List<EntityHandle> kiBoEntities = (List<EntityHandle>)objectTranslator.GetObject(L, 1, typeof(List<EntityHandle>));
				objectTranslator.Get(L, 2, out EEntityType v);
				EntityManager.GetKiBoList(kiBoEntities, v);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<List<EntityHandle>>(L, 1) && objectTranslator.Assignable<EEntityType[]>(L, 2))
			{
				List<EntityHandle> kiBoEntities2 = (List<EntityHandle>)objectTranslator.GetObject(L, 1, typeof(List<EntityHandle>));
				EEntityType[] entityType = (EEntityType[])objectTranslator.GetObject(L, 2, typeof(EEntityType[]));
				EntityManager.GetKiBoList(kiBoEntities2, entityType);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<ECampTypeFilter>(L, 1) && objectTranslator.Assignable<EEntityType[]>(L, 2) && objectTranslator.Assignable<List<EntityHandle>>(L, 3))
			{
				objectTranslator.Get(L, 1, out ECampTypeFilter v2);
				EEntityType[] entityType2 = (EEntityType[])objectTranslator.GetObject(L, 2, typeof(EEntityType[]));
				List<EntityHandle> kiBoEntities3 = (List<EntityHandle>)objectTranslator.GetObject(L, 3, typeof(List<EntityHandle>));
				EntityManager.GetKiBoList(v2, entityType2, kiBoEntities3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.GetKiBoList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoCardList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> kiBoEntities = (List<EntityHandle>)objectTranslator.GetObject(L, 1, typeof(List<EntityHandle>));
			objectTranslator.Get(L, 2, out ECampTypeFilter v);
			EntityManager.GetKiBoCardList(kiBoEntities, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoBySourcePetUid_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle kiBoBySourcePetUid = EntityManager.GetKiBoBySourcePetUid(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, kiBoBySourcePetUid);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoEntityList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> kiBoEntityList = EntityManager.GetKiBoEntityList();
			objectTranslator.Push(L, kiBoEntityList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RegisterKiBoSpHpChangeEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong source_pet_guid = LuaRef.lua_touint64(L, 1);
			Action<EAliveSpHpChangeType, int> action = objectTranslator.GetDelegate<Action<EAliveSpHpChangeType, int>>(L, 2);
			EntityManager.RegisterKiBoSpHpChangeEvent(source_pet_guid, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UnRegisterKiBoSpHpChangeEvent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong source_pet_guid = LuaRef.lua_touint64(L, 1);
			Action<EAliveSpHpChangeType, int> action = objectTranslator.GetDelegate<Action<EAliveSpHpChangeType, int>>(L, 2);
			EntityManager.UnRegisterKiBoSpHpChangeEvent(source_pet_guid, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiBoSpHpInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityManager.KiBoSpHpInfo kiBoSpHpInfo = EntityManager.GetKiBoSpHpInfo(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, kiBoSpHpInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllPlayerKibo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allPlayerKibo = EntityManager.GetAllPlayerKibo((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
			objectTranslator.Push(L, allPlayerKibo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTowerNearestKiBoElementType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECampType v);
			int towerNearestKiBoElementType = EntityManager.GetTowerNearestKiBoElementType(v);
			LuaRef.xlua_pushinteger(L, towerNearestKiBoElementType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNumMaxElementKiBoElementType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECampType v);
			int numMaxElementKiBoElementType = EntityManager.GetNumMaxElementKiBoElementType(v);
			LuaRef.xlua_pushinteger(L, numMaxElementKiBoElementType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBaseTower_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ECampType v);
			EntityHandle baseTower = EntityManager.GetBaseTower(v);
			objectTranslator.Push(L, baseTower);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateKiBoEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateKiBoEntityData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateKiBoEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreloadAllPlayerKibo_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.PreloadAllPlayerKibo(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSummonKiBoMonsterEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityManager.CreateKiBoMonsterSummonData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3) && objectTranslator.Assignable<Action<KiBoMonsterData>>(L, 4))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoMonsterSummonData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v2);
				Action<KiBoMonsterData> onMonsterDataReady = objectTranslator.GetDelegate<Action<KiBoMonsterData>>(L, 4);
				int value = EntityManager.CreateSummonKiBoMonsterEntity(v, callBack, v2, onMonsterDataReady);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityManager.CreateKiBoMonsterSummonData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoMonsterSummonData v3);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v4);
				int value2 = EntityManager.CreateSummonKiBoMonsterEntity(v3, callBack2, v4);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateKiBoMonsterSummonData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoMonsterSummonData v5);
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value3 = EntityManager.CreateSummonKiBoMonsterEntity(v5, callBack3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateSummonKiBoMonsterEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateKiBoAIFriendEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.KiBoAIFriendInfo v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateKiBoAIFriendEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BuildNestCoopKiBoPropertyInitInfoFormServer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong sourcePetGuid = LuaRef.lua_touint64(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Quaternion val2);
			int level = LuaRef.xlua_tointeger(L, 4);
			objectTranslator.Get(L, 5, out ECampType v);
			DataPropertyUtility.KiBoPropertyInitInfo kiBoPropertyInitInfo = EntityManager.BuildNestCoopKiBoPropertyInitInfoFormServer(configID: LuaRef.xlua_tointeger(L, 6), sourcePetGuid: sourcePetGuid, position: val, rotation: val2, level: level, campType: v);
			objectTranslator.Push(L, kiBoPropertyInitInfo);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateNestCoopKiBoEntityTaskByServer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5) && objectTranslator.Assignable<Action<EntityHandle>>(L, 6))
			{
				ulong uid = LuaRef.lua_touint64(L, 1);
				ulong sourcePetGuid = LuaRef.lua_touint64(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val);
				objectTranslator.Get(L, 4, out Quaternion val2);
				int value = EntityManager.CreateNestCoopKiBoEntityTaskByServer(lv: LuaRef.xlua_tointeger(L, 5), callBack: objectTranslator.GetDelegate<Action<EntityHandle>>(L, 6), uid: uid, sourcePetGuid: sourcePetGuid, pos: val, rot: val2);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 5 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				ulong uid2 = LuaRef.lua_touint64(L, 1);
				ulong sourcePetGuid2 = LuaRef.lua_touint64(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				objectTranslator.Get(L, 4, out Quaternion val4);
				int value2 = EntityManager.CreateNestCoopKiBoEntityTaskByServer(lv: LuaRef.xlua_tointeger(L, 5), uid: uid2, sourcePetGuid: sourcePetGuid2, pos: val3, rot: val4);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateNestCoopKiBoEntityTaskByServer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetNestCoopTowerEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle nestCoopTowerEntity = EntityManager.GetNestCoopTowerEntity();
			objectTranslator.Push(L, nestCoopTowerEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearNestCoopEntity_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ClearNestCoopEntity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerDead_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.TriggerDead(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEntityDead_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int entityId = LuaRef.xlua_tointeger(L, 1);
				bool triggerDyingHandler = LuaRef.lua_toboolean(L, 2);
				EntityManager.OnEntityDead(entityId, triggerDyingHandler);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				EntityManager.OnEntityDead(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.OnEntityDead!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerOverHurt_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.TriggerOverHurt(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TriggerRevive_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.TriggerRevive(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateBattleFields(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateBattleFields();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdateBattleFields(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdateBattleFields();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetBattleFields(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetBattleFields();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBattleFieldEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateBattleFieldData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateBattleFieldData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value = EntityManager.CreateBattleFieldEntity(v, callBack);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EntityManager.CreateBattleFieldData>(L, 1))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateBattleFieldData v2);
				int value2 = EntityManager.CreateBattleFieldEntity(v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateBattleFieldEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBattleField_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle battleField = EntityManager.GetBattleField(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, battleField);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveBattleField_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.RemoveBattleField(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearBullets_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ClearBullets(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnServerDeleteCatchBullet_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.OnServerDeleteCatchBullet(LuaRef.xlua_touint(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetControllables(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetControllables();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateControllableEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateControllableData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateControllableEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetControllableUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<FightObjType>(L, 3))
			{
				int containerObjID = LuaRef.xlua_tointeger(L, 1);
				int index = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out FightObjType v);
				ulong controllableUUID = EntityManager.GetControllableUUID(containerObjID, index, v);
				LuaRef.lua_pushuint64(L, controllableUUID);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int containerObjID2 = LuaRef.xlua_tointeger(L, 1);
				int index2 = LuaRef.xlua_tointeger(L, 2);
				ulong controllableUUID2 = EntityManager.GetControllableUUID(containerObjID2, index2);
				LuaRef.lua_pushuint64(L, controllableUUID2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.GetControllableUUID!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetControllableEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle controllableEntity = EntityManager.GetControllableEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, controllableEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetControllableByUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle controllableByUUID = EntityManager.GetControllableByUUID(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, controllableByUUID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateDefaultAvatarEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateDefaultAvatarData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateDefaultAvatarEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityManager entityManager = (EntityManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Singleton<EntityManager>.Options>(L, 2))
			{
				Singleton<EntityManager>.Options options = (Singleton<EntityManager>.Options)objectTranslator.GetObject(L, 2, typeof(Singleton<EntityManager>.Options));
				entityManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				entityManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Start(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Start();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterGame(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetOrCreateFrameUpdateData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityManager entityManager = (EntityManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFrameUpdatePriority v);
			EntityManager.FrameUpdateData orCreateFrameUpdateData = entityManager.GetOrCreateFrameUpdateData(v);
			objectTranslator.Push(L, orCreateFrameUpdateData);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StopFrameUpdateOne(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityManager entityManager = (EntityManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EFrameUpdatePriority v);
			entityManager.StopFrameUpdateOne(v);
			return 0;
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
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Update();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdate(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_FixedUpdate(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).FixedUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateFixedUpdate(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateFixedUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitGame(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Dispose(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Dispose();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle entity = EntityManager.GetEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, entity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetKiboEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle kiboEntity = EntityManager.GetKiboEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, kiboEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle aliveEntity = EntityManager.GetAliveEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, aliveEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveEntityToWorldMapId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle aliveEntityToWorldMapId = EntityManager.GetAliveEntityToWorldMapId(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, aliveEntityToWorldMapId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Walk_Unsafe_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.Walk_Unsafe(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Predicate<EntityHandle>>(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllAliveEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allAliveEntity = EntityManager.GetAllAliveEntity();
			objectTranslator.Push(L, allAliveEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllEntitiesByCampMask_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out ECampTypeFilter v);
			List<EntityHandle> allEntitiesByCampMask = EntityManager.GetAllEntitiesByCampMask(v);
			objectTranslator.Push(L, allEntitiesByCampMask);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllEntities_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allEntities = EntityManager.GetAllEntities();
			objectTranslator.Push(L, allEntities);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Pause(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Pause();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Resume(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Resume();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEntityWithEntityId_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.RemoveEntityWithEntityId(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetEntityUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong uuid = LuaRef.lua_touint64(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			EntityManager.ResetEntityUUID(uuid, handle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsEntityDead_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.IsEntityDead(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GenerateRandomEntityId_xlua_st_(IntPtr L)
	{
		try
		{
			int value = EntityManager.GenerateRandomEntityId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckIsInRemoveCache_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.CheckIsInRemoveCache(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshEntityBeforeUpdateList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				EntityManager.RefreshEntityBeforeUpdateList(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EntityHandle>(L, 1))
			{
				EntityManager.RefreshEntityBeforeUpdateList((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.RefreshEntityBeforeUpdateList!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnEntityDeadHandler_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.AddOnEntityDeadHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<EntityHandle>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnEntityDeadHandler_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.RemoveOnEntityDeadHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<EntityHandle>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOnEntityDyingHandler_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.AddOnEntityDyingHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<EntityHandle>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveOnEntityDyingHandler_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.RemoveOnEntityDyingHandler(ObjectTranslatorPool.Instance.Find(L).GetDelegate<Action<EntityHandle>>(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddEntityOnRemoveHandler_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action<EntityHandle>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				Action<EntityHandle> handler = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 1);
				int entityId = LuaRef.xlua_tointeger(L, 2);
				EntityManager.AddEntityOnRemoveHandler(handler, entityId);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Action<EntityHandle>>(L, 1))
			{
				EntityManager.AddEntityOnRemoveHandler(objectTranslator.GetDelegate<Action<EntityHandle>>(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.AddEntityOnRemoveHandler!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveEntityOnRemoveHandler_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Action<EntityHandle>>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				Action<EntityHandle> handler = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 1);
				int entityId = LuaRef.xlua_tointeger(L, 2);
				EntityManager.RemoveEntityOnRemoveHandler(handler, entityId);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Action<EntityHandle>>(L, 1))
			{
				EntityManager.RemoveEntityOnRemoveHandler(objectTranslator.GetDelegate<Action<EntityHandle>>(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.RemoveEntityOnRemoveHandler!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRoot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform root = ((EntityManager)objectTranslator.FastGetCSObj(L, 1)).GetRoot();
			objectTranslator.Push(L, root);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroModelConstId_xlua_st_(IntPtr L)
	{
		try
		{
			int heroModelConstId = EntityManager.GetHeroModelConstId(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, heroModelConstId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainHeroEmptyPath_xlua_st_(IntPtr L)
	{
		try
		{
			string mainHeroEmptyPath = EntityManager.GetMainHeroEmptyPath(LuaRef.xlua_tointeger(L, 1));
			Lua.lua_pushstring(L, mainHeroEmptyPath);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAllHudVisible_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.SetAllHudVisible(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPreloadComponent_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PreloadComponent preloadComponent = EntityManager.GetPreloadComponent(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, preloadComponent);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DebugAllEntity_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.DebugAllEntity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CaptureSnapshotEntityPreloadCom_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.CaptureSnapshotEntityPreloadCom(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeEntityFramesUpdateState_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ChangeEntityFramesUpdateState();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshModEntityState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<EModUpdatePriority>(L, 2))
			{
				EntityHandle entityHandle = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				objectTranslator.Get(L, 2, out EModUpdatePriority v);
				EntityManager.RefreshModEntityState(entityHandle, v);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<EntityHandle>(L, 1))
			{
				EntityManager.RefreshModEntityState((EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.RefreshModEntityState!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshModEntityStateAll_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.RefreshModEntityStateAll();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GMOutput_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.GMOutput();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateGmEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateGmData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateGmEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdatePlayers(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdatePlayers();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdatePlayers(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdatePlayers();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPlayers(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetPlayers();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayerData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				Lens.Gameplay.Modules.BigWorld.PlayerData playerData = (Lens.Gameplay.Modules.BigWorld.PlayerData)objectTranslator.GetObject(L, 1, typeof(Lens.Gameplay.Modules.BigWorld.PlayerData));
				Action<EntityHandle> callback = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				EntityManager.CreatePlayer(playerData, callback);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Lens.Gameplay.Modules.BigWorld.PlayerData>(L, 1))
			{
				EntityManager.CreatePlayer((Lens.Gameplay.Modules.BigWorld.PlayerData)objectTranslator.GetObject(L, 1, typeof(Lens.Gameplay.Modules.BigWorld.PlayerData)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreatePlayer!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMainPlayer_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.SetMainPlayer((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> playerList = EntityManager.GetPlayerList();
			objectTranslator.Push(L, playerList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayer_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle player = EntityManager.GetPlayer(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, player);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePlayer_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.RemovePlayer(LuaRef.xlua_tointeger(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateAvatarHero_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 12 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<InjectData.ChampionFormationData>(L, 5) && objectTranslator.Assignable<AvatarData>(L, 6) && objectTranslator.Assignable<Action<EntityHandle>>(L, 7) && objectTranslator.Assignable<Action>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 10) && objectTranslator.Assignable<LoadPriority>(L, 11) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 12))
			{
				ulong guId = LuaRef.lua_touint64(L, 1);
				int configId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val);
				objectTranslator.Get(L, 4, out Quaternion val2);
				InjectData.ChampionFormationData championData = (InjectData.ChampionFormationData)objectTranslator.GetObject(L, 5, typeof(InjectData.ChampionFormationData));
				AvatarData avatarData = (AvatarData)objectTranslator.GetObject(L, 6, typeof(AvatarData));
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 7);
				Action cancelCallback = objectTranslator.GetDelegate<Action>(L, 8);
				bool isPhotoHero = LuaRef.lua_toboolean(L, 9);
				int aiId = LuaRef.xlua_tointeger(L, 10);
				objectTranslator.Get(L, 11, out LoadPriority v);
				int value = EntityManager.CreateAvatarHero(isAIControl: LuaRef.lua_toboolean(L, 12), guId: guId, configId: configId, position: val, rotation: val2, championData: championData, avatarData: avatarData, callBack: callBack, cancelCallback: cancelCallback, isPhotoHero: isPhotoHero, aiId: aiId, loadPriority: v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 11 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<InjectData.ChampionFormationData>(L, 5) && objectTranslator.Assignable<AvatarData>(L, 6) && objectTranslator.Assignable<Action<EntityHandle>>(L, 7) && objectTranslator.Assignable<Action>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 10) && objectTranslator.Assignable<LoadPriority>(L, 11))
			{
				ulong guId2 = LuaRef.lua_touint64(L, 1);
				int configId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				objectTranslator.Get(L, 4, out Quaternion val4);
				InjectData.ChampionFormationData championData2 = (InjectData.ChampionFormationData)objectTranslator.GetObject(L, 5, typeof(InjectData.ChampionFormationData));
				AvatarData avatarData2 = (AvatarData)objectTranslator.GetObject(L, 6, typeof(AvatarData));
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 7);
				Action cancelCallback2 = objectTranslator.GetDelegate<Action>(L, 8);
				bool isPhotoHero2 = LuaRef.lua_toboolean(L, 9);
				int aiId2 = LuaRef.xlua_tointeger(L, 10);
				objectTranslator.Get(L, 11, out LoadPriority v2);
				int value2 = EntityManager.CreateAvatarHero(guId2, configId2, val3, val4, championData2, avatarData2, callBack2, cancelCallback2, isPhotoHero2, aiId2, v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 10 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<InjectData.ChampionFormationData>(L, 5) && objectTranslator.Assignable<AvatarData>(L, 6) && objectTranslator.Assignable<Action<EntityHandle>>(L, 7) && objectTranslator.Assignable<Action>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 10))
			{
				ulong guId3 = LuaRef.lua_touint64(L, 1);
				int configId3 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val5);
				objectTranslator.Get(L, 4, out Quaternion val6);
				int value3 = EntityManager.CreateAvatarHero(championData: (InjectData.ChampionFormationData)objectTranslator.GetObject(L, 5, typeof(InjectData.ChampionFormationData)), avatarData: (AvatarData)objectTranslator.GetObject(L, 6, typeof(AvatarData)), callBack: objectTranslator.GetDelegate<Action<EntityHandle>>(L, 7), cancelCallback: objectTranslator.GetDelegate<Action>(L, 8), isPhotoHero: LuaRef.lua_toboolean(L, 9), aiId: LuaRef.xlua_tointeger(L, 10), guId: guId3, configId: configId3, position: val5, rotation: val6);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 9 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<InjectData.ChampionFormationData>(L, 5) && objectTranslator.Assignable<AvatarData>(L, 6) && objectTranslator.Assignable<Action<EntityHandle>>(L, 7) && objectTranslator.Assignable<Action>(L, 8) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 9))
			{
				ulong guId4 = LuaRef.lua_touint64(L, 1);
				int configId4 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val7);
				objectTranslator.Get(L, 4, out Quaternion val8);
				int value4 = EntityManager.CreateAvatarHero(championData: (InjectData.ChampionFormationData)objectTranslator.GetObject(L, 5, typeof(InjectData.ChampionFormationData)), avatarData: (AvatarData)objectTranslator.GetObject(L, 6, typeof(AvatarData)), callBack: objectTranslator.GetDelegate<Action<EntityHandle>>(L, 7), cancelCallback: objectTranslator.GetDelegate<Action>(L, 8), isPhotoHero: LuaRef.lua_toboolean(L, 9), guId: guId4, configId: configId4, position: val7, rotation: val8);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
			if (num == 8 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<InjectData.ChampionFormationData>(L, 5) && objectTranslator.Assignable<AvatarData>(L, 6) && objectTranslator.Assignable<Action<EntityHandle>>(L, 7) && objectTranslator.Assignable<Action>(L, 8))
			{
				ulong guId5 = LuaRef.lua_touint64(L, 1);
				int configId5 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val9);
				objectTranslator.Get(L, 4, out Quaternion val10);
				int value5 = EntityManager.CreateAvatarHero(championData: (InjectData.ChampionFormationData)objectTranslator.GetObject(L, 5, typeof(InjectData.ChampionFormationData)), avatarData: (AvatarData)objectTranslator.GetObject(L, 6, typeof(AvatarData)), callBack: objectTranslator.GetDelegate<Action<EntityHandle>>(L, 7), cancelCallback: objectTranslator.GetDelegate<Action>(L, 8), guId: guId5, configId: configId5, position: val9, rotation: val10);
				LuaRef.xlua_pushinteger(L, value5);
				return 1;
			}
			if (num == 7 && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) || LuaRef.lua_isuint64(L, 1)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Quaternion>(L, 4) && objectTranslator.Assignable<InjectData.ChampionFormationData>(L, 5) && objectTranslator.Assignable<AvatarData>(L, 6) && objectTranslator.Assignable<Action<EntityHandle>>(L, 7))
			{
				ulong guId6 = LuaRef.lua_touint64(L, 1);
				int configId6 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val11);
				objectTranslator.Get(L, 4, out Quaternion val12);
				int value6 = EntityManager.CreateAvatarHero(championData: (InjectData.ChampionFormationData)objectTranslator.GetObject(L, 5, typeof(InjectData.ChampionFormationData)), avatarData: (AvatarData)objectTranslator.GetObject(L, 6, typeof(AvatarData)), callBack: objectTranslator.GetDelegate<Action<EntityHandle>>(L, 7), guId: guId6, configId: configId6, position: val11, rotation: val12);
				LuaRef.xlua_pushinteger(L, value6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateAvatarHero!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHero_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle hero = EntityManager.GetHero(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, hero);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroByConfigId_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle heroByConfigId = EntityManager.GetHeroByConfigId(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, heroByConfigId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HeroMoveCommand_xlua_st_(IntPtr L)
	{
		try
		{
			float x = (float)LuaRef.lua_tonumber(L, 1);
			float y = (float)LuaRef.lua_tonumber(L, 2);
			float z = (float)LuaRef.lua_tonumber(L, 3);
			float angle = (float)LuaRef.lua_tonumber(L, 4);
			int areaID = LuaRef.xlua_tointeger(L, 5);
			int state = LuaRef.xlua_tointeger(L, 6);
			EntityManager.HeroMoveCommand(x, y, z, angle, areaID, state);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPlayerByUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle playerByUUID = EntityManager.GetPlayerByUUID(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, playerByUUID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveEntityByUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle aliveEntityByUUID = EntityManager.GetAliveEntityByUUID(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, aliveEntityByUUID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveEntityByUUIDFast_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle aliveEntityByUUIDFast = EntityManager.GetAliveEntityByUUIDFast(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, aliveEntityByUUIDFast);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHeroByUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle heroByUUID = EntityManager.GetHeroByUUID(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, heroByUUID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllHeroes_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allHeroes = EntityManager.GetAllHeroes();
			objectTranslator.Push(L, allHeroes);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllLocalHeroes_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allLocalHeroes = EntityManager.GetAllLocalHeroes();
			objectTranslator.Push(L, allLocalHeroes);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllLocalPets_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allLocalPets = EntityManager.GetAllLocalPets();
			objectTranslator.Push(L, allLocalPets);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveHeros_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> aliveHeros = EntityManager.GetAliveHeros();
			objectTranslator.Push(L, aliveHeros);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAliveHeroesOffField_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> aliveHeroesOffField = EntityManager.GetAliveHeroesOffField();
			objectTranslator.Push(L, aliveHeroesOffField);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsControlEntity_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.IsControlEntity(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsAliveHero_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.IsAliveHero(LuaRef.xlua_tointeger(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateHomePetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateHomePetData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateHomePetData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value = EntityManager.CreateHomePetEntity(v, callBack);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<EntityManager.CreateHomePetData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateHomePetData v2);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val);
				objectTranslator.Get(L, 4, out Vector3 val2);
				int value2 = EntityManager.CreateHomePetEntity(v2, callBack2, val, val2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<EntityManager.CreateHomePetData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && objectTranslator.Assignable<Vector3>(L, 4))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateHomePetData v3);
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out Vector3 val3);
				objectTranslator.Get(L, 4, out Vector3 val4);
				EntityManager.CreateHomePetEntity(out var entityID, v3, callBack3, val3, val4);
				LuaRef.xlua_pushinteger(L, entityID);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateHomePetEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomePetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle homePetEntity = EntityManager.GetHomePetEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, homePetEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetHomePetList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> homePetList = EntityManager.GetHomePetList();
			objectTranslator.Push(L, homePetList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateHomeShowPetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateHomePetData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			EntityManager.CreateHomeShowPetEntity(out var entityID, v, callBack);
			LuaRef.xlua_pushinteger(L, entityID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsPreIndependent_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.IsPreIndependent(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePreIndependent_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.RemovePreIndependent(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_UpdateItems(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).UpdateItems();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllItems_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allItems = EntityManager.GetAllItems();
			objectTranslator.Push(L, allItems);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_LateUpdateItems(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LateUpdateItems();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetItems(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetItems();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateItem_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<EntityManager.CreateItemData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<Action<ItemData>>(L, 3))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateItemData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				Action<ItemData> onItemDataComplete = objectTranslator.GetDelegate<Action<ItemData>>(L, 3);
				int value = EntityManager.CreateItem(v, callBack, onItemDataComplete);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateItemData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateItemData v2);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value2 = EntityManager.CreateItem(v2, callBack2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EntityManager.CreateItemData>(L, 1))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateItemData v3);
				int value3 = EntityManager.CreateItem(v3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HideOwnerItemEntity_xlua_st_(IntPtr L)
	{
		try
		{
			int ownerId = LuaRef.xlua_tointeger(L, 1);
			bool hide = LuaRef.lua_toboolean(L, 2);
			EntityManager.HideOwnerItemEntity(ownerId, hide);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateKiBoFieldEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateKiBoFieldData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoFieldData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value = EntityManager.CreateKiBoFieldEntity(v, callBack);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EntityManager.CreateKiBoFieldData>(L, 1))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoFieldData v2);
				int value2 = EntityManager.CreateKiBoFieldEntity(v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateKiBoFieldEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateKiBoRingNpcEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateKiBoRingNpcData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoRingNpcData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value = EntityManager.CreateKiBoRingNpcEntity(v, callBack);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EntityManager.CreateKiBoRingNpcData>(L, 1))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoRingNpcData v2);
				int value2 = EntityManager.CreateKiBoRingNpcEntity(v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateKiBoRingNpcEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateKiBoNpcEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateKiBoNpcData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoNpcData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value = EntityManager.CreateKiBoNpcEntity(v, callBack);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EntityManager.CreateKiBoNpcData>(L, 1))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateKiBoNpcData v2);
				int value2 = EntityManager.CreateKiBoNpcEntity(v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateKiBoNpcEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetMonsters(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetMonsters();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMonsterEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<EntityManager.CreateMonsterData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3) && objectTranslator.Assignable<Action<MonsterData>>(L, 4) && objectTranslator.Assignable<LoadPriority>(L, 5))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateMonsterData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v2);
				Action<MonsterData> onMonsterDataReady = objectTranslator.GetDelegate<Action<MonsterData>>(L, 4);
				objectTranslator.Get(L, 5, out LoadPriority v3);
				int value = EntityManager.CreateMonsterEntity(v, callBack, v2, onMonsterDataReady, v3);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<EntityManager.CreateMonsterData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3) && objectTranslator.Assignable<Action<MonsterData>>(L, 4))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateMonsterData v4);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v5);
				Action<MonsterData> onMonsterDataReady2 = objectTranslator.GetDelegate<Action<MonsterData>>(L, 4);
				int value2 = EntityManager.CreateMonsterEntity(v4, callBack2, v5, onMonsterDataReady2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityManager.CreateMonsterData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateMonsterData v6);
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v7);
				int value3 = EntityManager.CreateMonsterEntity(v6, callBack3, v7);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateMonsterData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateMonsterData v8);
				Action<EntityHandle> callBack4 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value4 = EntityManager.CreateMonsterEntity(v8, callBack4);
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateMonsterEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeroIgnoreHurt_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.SetHeroIgnoreHurt(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertUUID2WorldObjInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong uuid = LuaRef.lua_touint64(L, 1);
			objectTranslator.Get(L, 2, out FightObjType v);
			int containerObjID = LuaRef.xlua_tointeger(L, 3);
			int index = LuaRef.xlua_tointeger(L, 4);
			EntityManager.ConvertUUID2WorldObjInfo(uuid, ref v, ref containerObjID, ref index);
			objectTranslator.Push(L, v);
			LuaRef.xlua_pushinteger(L, containerObjID);
			LuaRef.xlua_pushinteger(L, index);
			return 3;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFightObjType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FightObjType fightObjType = EntityManager.GetFightObjType(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, fightObjType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ConvertHeightEightID2FightType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			FightObjType fightObjType = EntityManager.ConvertHeightEightID2FightType(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, fightObjType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonsterUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<FightObjType>(L, 3))
			{
				int containerObjID = LuaRef.xlua_tointeger(L, 1);
				int index = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out FightObjType v);
				ulong monsterUUID = EntityManager.GetMonsterUUID(containerObjID, index, v);
				LuaRef.lua_pushuint64(L, monsterUUID);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int containerObjID2 = LuaRef.xlua_tointeger(L, 1);
				int index2 = LuaRef.xlua_tointeger(L, 2);
				ulong monsterUUID2 = EntityManager.GetMonsterUUID(containerObjID2, index2);
				LuaRef.lua_pushuint64(L, monsterUUID2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.GetMonsterUUID!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && objectTranslator.Assignable<FightObjType>(L, 4))
			{
				int index = LuaRef.xlua_tointeger(L, 1);
				int containerObjID = LuaRef.xlua_tointeger(L, 2);
				int configID = LuaRef.xlua_tointeger(L, 3);
				objectTranslator.Get(L, 4, out FightObjType v);
				ulong uUID = EntityManager.GetUUID(index, containerObjID, configID, v);
				LuaRef.lua_pushuint64(L, uUID);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int index2 = LuaRef.xlua_tointeger(L, 1);
				int containerObjID2 = LuaRef.xlua_tointeger(L, 2);
				int configID2 = LuaRef.xlua_tointeger(L, 3);
				ulong uUID2 = EntityManager.GetUUID(index2, containerObjID2, configID2);
				LuaRef.lua_pushuint64(L, uUID2);
				return 1;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int index3 = LuaRef.xlua_tointeger(L, 1);
				int containerObjID3 = LuaRef.xlua_tointeger(L, 2);
				ulong uUID3 = EntityManager.GetUUID(index3, containerObjID3);
				LuaRef.lua_pushuint64(L, uUID3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.GetUUID!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonsterEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle monsterEntity = EntityManager.GetMonsterEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, monsterEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMonsterByUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle monsterByUUID = EntityManager.GetMonsterByUUID(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, monsterByUUID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllMonsters_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allMonsters = EntityManager.GetAllMonsters();
			objectTranslator.Push(L, allMonsters);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasBoss_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.HasBoss();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ShowOrHideAllMonsterHud_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ShowOrHideAllMonsterHud(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMountEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreateMountData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreateMountEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMountIgnoreHit_xlua_st_(IntPtr L)
	{
		try
		{
			bool mountIgnoreHit = EntityManager.GetMountIgnoreHit((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			LuaRef.lua_pushboolean(L, mountIgnoreHit);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckOutMount_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.CheckOutMount();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCreateMount_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.CheckCreateMount(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCanOperateFly_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.CheckCanOperateFly();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCreatMountSpace_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMountType>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				int configId = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out EMountType val);
				bool value = EntityManager.CheckCreatMountSpace(inAir: LuaRef.lua_toboolean(L, 4), entity: entity, configId: configId, mountType: val);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<EMountType>(L, 3))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				int configId2 = LuaRef.xlua_tointeger(L, 2);
				objectTranslator.Get(L, 3, out EMountType val2);
				bool value2 = EntityManager.CheckCreatMountSpace(entity2, configId2, val2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CheckCreatMountSpace!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetPets(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetPets();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int entityID = LuaRef.xlua_tointeger(L, 1);
				int level = LuaRef.xlua_tointeger(L, 2);
				EntityManager.RefreshPetEntity(entityID, level);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int entityID2 = LuaRef.xlua_tointeger(L, 1);
				bool flashParam = LuaRef.lua_toboolean(L, 2);
				EntityManager.RefreshPetEntity(entityID2, flashParam);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<List<Lens.Gameplay.Modules.BigWorld.AttrInfo>>(L, 2))
			{
				int entityID3 = LuaRef.xlua_tointeger(L, 1);
				List<Lens.Gameplay.Modules.BigWorld.AttrInfo> attrInfos = (List<Lens.Gameplay.Modules.BigWorld.AttrInfo>)objectTranslator.GetObject(L, 2, typeof(List<Lens.Gameplay.Modules.BigWorld.AttrInfo>));
				EntityManager.RefreshPetEntity(entityID3, attrInfos);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.RefreshPetEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPetSkillInfo_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int entityID = LuaRef.xlua_tointeger(L, 1);
			List<InjectData.SkillInfo> skillInfos = (List<InjectData.SkillInfo>)objectTranslator.GetObject(L, 2, typeof(List<InjectData.SkillInfo>));
			EntityManager.RefreshPetSkillInfo(entityID, skillInfos);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.CreatePetData v);
			Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
			int value = EntityManager.CreatePetEntity(v, callBack);
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle petEntity = EntityManager.GetPetEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, petEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPetByUUID_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle petByUUID = EntityManager.GetPetByUUID(LuaRef.lua_touint64(L, 1));
			objectTranslator.Push(L, petByUUID);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckCreatePetSpace_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
			int configId = LuaRef.xlua_tointeger(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			objectTranslator.Get(L, 4, out Vector3 val2);
			bool value = EntityManager.CheckCreatePetSpace(entity, configId, val, val2);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMount_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle mount = EntityManager.GetMount(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, mount);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetAllPets_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<EntityHandle> allPets = EntityManager.GetAllPets();
			objectTranslator.Push(L, allPets);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetDecryptRoulette_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ulong uid = LuaRef.lua_touint64(L, 1);
			objectTranslator.Get(L, 2, out EntityManager.CreatePetData v);
			Action<EntityHandle, bool> callBack = objectTranslator.GetDelegate<Action<EntityHandle, bool>>(L, 3);
			EntityManager.PetDecryptRoulette(uid, v, callBack);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PetDecryptFinish_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int decryptingPetEntityID = LuaRef.xlua_tointeger(L, 1);
				bool isForced = LuaRef.lua_toboolean(L, 2);
				EntityManager.PetDecryptFinish(decryptingPetEntityID, isForced);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				EntityManager.PetDecryptFinish(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.PetDecryptFinish!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RefreshPetPosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int entityId = LuaRef.xlua_tointeger(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			objectTranslator.Get(L, 3, out Vector3 val2);
			EntityManager.RefreshPetPosition(entityId, val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePhotoEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityManager.CreatePhotoEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3) && objectTranslator.Assignable<Action<PhotoEntityData>>(L, 4))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreatePhotoEntityData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v2);
				Action<PhotoEntityData> onPhotoEntityDataReady = objectTranslator.GetDelegate<Action<PhotoEntityData>>(L, 4);
				int value = EntityManager.CreatePhotoEntity(v, callBack, v2, onPhotoEntityDataReady);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityManager.CreatePhotoEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreatePhotoEntityData v3);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v4);
				int value2 = EntityManager.CreatePhotoEntity(v3, callBack2, v4);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreatePhotoEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreatePhotoEntityData v5);
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value3 = EntityManager.CreatePhotoEntity(v5, callBack3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreatePhotoEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPhotoEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle photoEntity = EntityManager.GetPhotoEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, photoEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlaythroughEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreatePlaythroughData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreatePlaythroughData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value = EntityManager.CreatePlaythroughEntity(v, callBack);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<EntityManager.CreatePlaythroughData>(L, 1))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreatePlaythroughData v2);
				int value2 = EntityManager.CreatePlaythroughEntity(v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 2 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				string path = Lua.lua_tostring(L, 1);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value3 = EntityManager.CreatePlaythroughEntity(path, callBack2);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
			if (num == 1 && (Lua.lua_isnil(L, 1) || LuaRef.lua_type(L, 1) == LuaTypes.LUA_TSTRING))
			{
				int value4 = EntityManager.CreatePlaythroughEntity(Lua.lua_tostring(L, 1));
				LuaRef.xlua_pushinteger(L, value4);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<List<string>>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				List<string> paths = (List<string>)objectTranslator.GetObject(L, 1, typeof(List<string>));
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value5 = EntityManager.CreatePlaythroughEntity(paths, callBack3);
				LuaRef.xlua_pushinteger(L, value5);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<List<string>>(L, 1))
			{
				int value6 = EntityManager.CreatePlaythroughEntity((List<string>)objectTranslator.GetObject(L, 1, typeof(List<string>)));
				LuaRef.xlua_pushinteger(L, value6);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreatePlaythroughEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSummonItem_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ItemData>(L, 1) && objectTranslator.Assignable<EntityManager.ESummonGenerateType>(L, 2) && objectTranslator.Assignable<Action<EntityHandle>>(L, 3))
			{
				ItemData itemData = (ItemData)objectTranslator.GetObject(L, 1, typeof(ItemData));
				objectTranslator.Get(L, 2, out EntityManager.ESummonGenerateType v);
				int value = EntityManager.CreateSummonItem(callBack: objectTranslator.GetDelegate<Action<EntityHandle>>(L, 3), itemData: itemData, generateType: v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<ItemData>(L, 1) && objectTranslator.Assignable<EntityManager.ESummonGenerateType>(L, 2))
			{
				ItemData itemData2 = (ItemData)objectTranslator.GetObject(L, 1, typeof(ItemData));
				objectTranslator.Get(L, 2, out EntityManager.ESummonGenerateType v2);
				int value2 = EntityManager.CreateSummonItem(itemData2, v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 6 && objectTranslator.Assignable<EntityManager.SummonInfo>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isuint64(L, 2)) && objectTranslator.Assignable<EntityHandle>(L, 3) && objectTranslator.Assignable<Dictionary<int, BattlePropertyData>>(L, 4) && objectTranslator.Assignable<EntityHandle>(L, 5) && objectTranslator.Assignable<EntityManager.ESummonGenerateType>(L, 6))
			{
				objectTranslator.Get(L, 1, out EntityManager.SummonInfo v3);
				ulong sourceUid = LuaRef.lua_touint64(L, 2);
				EntityHandle owner = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
				Dictionary<int, BattlePropertyData> attribute = (Dictionary<int, BattlePropertyData>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, BattlePropertyData>));
				EntityHandle target = (EntityHandle)objectTranslator.GetObject(L, 5, typeof(EntityHandle));
				objectTranslator.Get(L, 6, out EntityManager.ESummonGenerateType v4);
				EntityManager.CreateSummonItem(v3, sourceUid, owner, attribute, target, v4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateSummonItem!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateSummonKiBoMonster_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EntityManager.SummonInfo v);
			ulong sourceUid = LuaRef.lua_touint64(L, 2);
			EntityHandle owner = (EntityHandle)objectTranslator.GetObject(L, 3, typeof(EntityHandle));
			Dictionary<int, BattlePropertyData> attribute = (Dictionary<int, BattlePropertyData>)objectTranslator.GetObject(L, 4, typeof(Dictionary<int, BattlePropertyData>));
			EntityHandle target = (EntityHandle)objectTranslator.GetObject(L, 5, typeof(EntityHandle));
			objectTranslator.Get(L, 6, out EntityManager.ESummonGenerateType v2);
			EntityManager.CreateSummonKiBoMonster(v, sourceUid, owner, attribute, target, v2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearSummonItems_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ClearSummonItems(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearSummons_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ClearSummons();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCreateSummonSuccess_xlua_st_(IntPtr L)
	{
		try
		{
			ulong battleIndex = LuaRef.lua_touint64(L, 1);
			ulong uuid = LuaRef.lua_touint64(L, 2);
			EntityManager.OnCreateSummonSuccess(battleIndex, uuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCreateSummonFailed_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.OnCreateSummonFailed(LuaRef.lua_touint64(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsSummonCreateFailed_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.IsSummonCreateFailed(LuaRef.lua_touint64(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateUIHeroEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityManager.CreateUIHeroEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3) && objectTranslator.Assignable<Action<UIHeroEntityData>>(L, 4))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateUIHeroEntityData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v2);
				Action<UIHeroEntityData> onUIHeroEntityDataReady = objectTranslator.GetDelegate<Action<UIHeroEntityData>>(L, 4);
				int value = EntityManager.CreateUIHeroEntity(v, callBack, v2, onUIHeroEntityDataReady);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityManager.CreateUIHeroEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateUIHeroEntityData v3);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v4);
				int value2 = EntityManager.CreateUIHeroEntity(v3, callBack2, v4);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateUIHeroEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateUIHeroEntityData v5);
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value3 = EntityManager.CreateUIHeroEntity(v5, callBack3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateUIHeroEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearUIHeroEntity_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ClearUIHeroEntity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearUIHeroEntityByConfigId_xlua_st_(IntPtr L)
	{
		try
		{
			int configId = LuaRef.xlua_tointeger(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			EntityManager.ClearUIHeroEntityByConfigId(configId, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIEntityLodLevel_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EUIEntityEntranceType v);
			PartAsset.LodLv uIEntityLodLevel = EntityManager.GetUIEntityLodLevel(v);
			objectTranslator.Push(L, uIEntityLodLevel);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIEntityLodLevelInt_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EUIEntityEntranceType v);
			int uIEntityLodLevelInt = EntityManager.GetUIEntityLodLevelInt(v);
			LuaRef.xlua_pushinteger(L, uIEntityLodLevelInt);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateUIPetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityManager.CreateUIPetEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3) && objectTranslator.Assignable<Action<UIPetEntityData>>(L, 4))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateUIPetEntityData v);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v2);
				Action<UIPetEntityData> onUIPetEntityDataReady = objectTranslator.GetDelegate<Action<UIPetEntityData>>(L, 4);
				int value = EntityManager.CreateUIPetEntity(v, callBack, v2, onUIPetEntityDataReady);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<EntityManager.CreateUIPetEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 3))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateUIPetEntityData v3);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				objectTranslator.Get(L, 3, out ExternalManager.ELoadMode v4);
				int value2 = EntityManager.CreateUIPetEntity(v3, callBack2, v4);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<EntityManager.CreateUIPetEntityData>(L, 1) && objectTranslator.Assignable<Action<EntityHandle>>(L, 2))
			{
				objectTranslator.Get(L, 1, out EntityManager.CreateUIPetEntityData v5);
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 2);
				int value3 = EntityManager.CreateUIPetEntity(v5, callBack3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateUIPetEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearUIPetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ClearUIPetEntity();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearUIPetEntityByConfigId_xlua_st_(IntPtr L)
	{
		try
		{
			int petConfigId = LuaRef.xlua_tointeger(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			EntityManager.ClearUIPetEntityByConfigId(petConfigId, entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetUIPetEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle uIPetEntity = EntityManager.GetUIPetEntity(LuaRef.xlua_tointeger(L, 1));
			objectTranslator.Push(L, uIPetEntity);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsEntityHide_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = EntityManager.IsEntityHide((EntityHandle)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EntityHandle)));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityHide_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int entityId = LuaRef.xlua_tointeger(L, 1);
				int source = LuaRef.xlua_tointeger(L, 2);
				bool hide = LuaRef.lua_toboolean(L, 3);
				float duration = (float)LuaRef.lua_tonumber(L, 4);
				EntityManager.SetEntityHide(entityId, source, hide, duration);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int entityId2 = LuaRef.xlua_tointeger(L, 1);
				int source2 = LuaRef.xlua_tointeger(L, 2);
				bool hide2 = LuaRef.lua_toboolean(L, 3);
				EntityManager.SetEntityHide(entityId2, source2, hide2);
				return 0;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<EEntityHideSource>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				int entityId3 = LuaRef.xlua_tointeger(L, 1);
				objectTranslator.Get(L, 2, out EEntityHideSource v);
				EntityManager.SetEntityHide(hide: LuaRef.lua_toboolean(L, 3), duration: (float)LuaRef.lua_tonumber(L, 4), entityId: entityId3, source: v);
				return 0;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<EEntityHideSource>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				int entityId4 = LuaRef.xlua_tointeger(L, 1);
				objectTranslator.Get(L, 2, out EEntityHideSource v2);
				EntityManager.SetEntityHide(hide: LuaRef.lua_toboolean(L, 3), entityId: entityId4, source: v2);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<EEntityHideSource>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				objectTranslator.Get(L, 2, out EEntityHideSource v3);
				EntityManager.SetEntityHide(hide: LuaRef.lua_toboolean(L, 3), duration: (float)LuaRef.lua_tonumber(L, 4), handle: handle, source: v3);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 1) && objectTranslator.Assignable<EEntityHideSource>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				EntityHandle handle2 = (EntityHandle)objectTranslator.GetObject(L, 1, typeof(EntityHandle));
				objectTranslator.Get(L, 2, out EEntityHideSource v4);
				EntityManager.SetEntityHide(hide: LuaRef.lua_toboolean(L, 3), handle: handle2, source: v4);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.SetEntityHide!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllingHeroEntityHide_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int source = LuaRef.xlua_tointeger(L, 1);
				bool hide = LuaRef.lua_toboolean(L, 2);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				EntityManager.SetControllingHeroEntityHide(source, hide, duration);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int source2 = LuaRef.xlua_tointeger(L, 1);
				bool hide2 = LuaRef.lua_toboolean(L, 2);
				EntityManager.SetControllingHeroEntityHide(source2, hide2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.SetControllingHeroEntityHide!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllingPetEntityHide_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int source = LuaRef.xlua_tointeger(L, 1);
				bool hide = LuaRef.lua_toboolean(L, 2);
				float duration = (float)LuaRef.lua_tonumber(L, 3);
				EntityManager.SetControllingPetEntityHide(source, hide, duration);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				int source2 = LuaRef.xlua_tointeger(L, 1);
				bool hide2 = LuaRef.lua_toboolean(L, 2);
				EntityManager.SetControllingPetEntityHide(source2, hide2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.SetControllingPetEntityHide!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetResidentEntityId_xlua_st_(IntPtr L)
	{
		try
		{
			int residentEntityId = EntityManager.GetResidentEntityId(LuaRef.xlua_tointeger(L, 1));
			LuaRef.xlua_pushinteger(L, residentEntityId);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetWorldEntities(IntPtr L)
	{
		try
		{
			((EntityManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ResetWorldEntities();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWorldEntitiesByType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out EWorldObjectType v);
			List<EntityHandle> worldEntitiesByType = EntityManager.GetWorldEntitiesByType(v);
			objectTranslator.Push(L, worldEntitiesByType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeNpcAnimatorUseLod_xlua_st_(IntPtr L)
	{
		try
		{
			EntityManager.ChangeNpcAnimatorUseLod(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateHomeDormFurnitureEntity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<EntityHandle>>(L, 3) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 4) && objectTranslator.Assignable<Action<HomeDormFurnitureEntityData>>(L, 5))
			{
				int furnitureId = LuaRef.xlua_tointeger(L, 1);
				int homeObjectId = LuaRef.xlua_tointeger(L, 2);
				Action<EntityHandle> callBack = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 3);
				objectTranslator.Get(L, 4, out ExternalManager.ELoadMode v);
				int value = EntityManager.CreateHomeDormFurnitureEntity(OnHomeDormFurnitureEntityDataReady: objectTranslator.GetDelegate<Action<HomeDormFurnitureEntityData>>(L, 5), furnitureId: furnitureId, homeObjectId: homeObjectId, callBack: callBack, loadMode: v);
				LuaRef.xlua_pushinteger(L, value);
				return 1;
			}
			if (num == 4 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<EntityHandle>>(L, 3) && objectTranslator.Assignable<ExternalManager.ELoadMode>(L, 4))
			{
				int furnitureId2 = LuaRef.xlua_tointeger(L, 1);
				int homeObjectId2 = LuaRef.xlua_tointeger(L, 2);
				Action<EntityHandle> callBack2 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 3);
				objectTranslator.Get(L, 4, out ExternalManager.ELoadMode v2);
				int value2 = EntityManager.CreateHomeDormFurnitureEntity(furnitureId2, homeObjectId2, callBack2, v2);
				LuaRef.xlua_pushinteger(L, value2);
				return 1;
			}
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && objectTranslator.Assignable<Action<EntityHandle>>(L, 3))
			{
				int furnitureId3 = LuaRef.xlua_tointeger(L, 1);
				int homeObjectId3 = LuaRef.xlua_tointeger(L, 2);
				Action<EntityHandle> callBack3 = objectTranslator.GetDelegate<Action<EntityHandle>>(L, 3);
				int value3 = EntityManager.CreateHomeDormFurnitureEntity(furnitureId3, homeObjectId3, callBack3);
				LuaRef.xlua_pushinteger(L, value3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.EntityManager.CreateHomeDormFurnitureEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MainPlayer(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.MainPlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ControllingEntity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.ControllingEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ControllingHeroEntity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.ControllingHeroEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsHeroIgnoreHurt(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, EntityManager.IsHeroIgnoreHurt);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ControllingPetEntity(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.ControllingPetEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityBirthHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.entityBirthHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityDeadHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.entityDeadHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityDyingHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.entityDyingHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityOnRemoveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, EntityManager.entityOnRemoveHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_s_GoActiveEnableUpdate(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, EntityManager.s_GoActiveEnableUpdate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityLog(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, EntityManager.entityLog);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get__references(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityManager entityManager = (EntityManager)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, entityManager._references);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AVATAR_OBJ_MODEL_INDEX(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, EntityManager.AVATAR_OBJ_MODEL_INDEX);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entityBirthHandler(IntPtr L)
	{
		try
		{
			EntityManager.entityBirthHandler = (SafeEventListHandler<EntityHandle>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(SafeEventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entityDeadHandler(IntPtr L)
	{
		try
		{
			EntityManager.entityDeadHandler = (SafeEventListHandler<EntityHandle>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(SafeEventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entityDyingHandler(IntPtr L)
	{
		try
		{
			EntityManager.entityDyingHandler = (SafeEventListHandler<EntityHandle>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(SafeEventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entityOnRemoveHandler(IntPtr L)
	{
		try
		{
			EntityManager.entityOnRemoveHandler = (SafeEventListHandler<EntityHandle>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(SafeEventListHandler<EntityHandle>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_s_GoActiveEnableUpdate(IntPtr L)
	{
		try
		{
			EntityManager.s_GoActiveEnableUpdate = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_entityLog(IntPtr L)
	{
		try
		{
			EntityManager.entityLog = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set__references(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((EntityManager)objectTranslator.FastGetCSObj(L, 1))._references = (Dictionary<int, WeakReference>)objectTranslator.GetObject(L, 2, typeof(Dictionary<int, WeakReference>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AVATAR_OBJ_MODEL_INDEX(IntPtr L)
	{
		try
		{
			EntityManager.AVATAR_OBJ_MODEL_INDEX = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
