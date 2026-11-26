using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldMacroWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(Macro);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 0, 0, 0);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 8, 137, 131);
		Utils.RegisterFunc(L, -4, "DebugCancleEntity", _m_DebugCancleEntity_xlua_st_);
		Utils.RegisterFunc(L, -4, "DebugCancleMark", _m_DebugCancleMark_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "DEVELOPMENT_BUILD", true);
		Utils.RegisterObject(L, translator, -4, "commonElementId", 10000);
		Utils.RegisterObject(L, translator, -4, "UNIT_GROUP_CONFIG_PATH", "Config/Battle/Formations/");
		Utils.RegisterObject(L, translator, -4, "DEFAULT_BATTLE_STATE", EFormationBattleStateType.Engage);
		Utils.RegisterObject(L, translator, -4, "PET_TEMPLATE_DIFFICULTY_ID", 5001001);
		Utils.RegisterFunc(L, -2, "MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT", _g_get_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT);
		Utils.RegisterFunc(L, -2, "forceSyncLoadAssetMask", _g_get_forceSyncLoadAssetMask);
		Utils.RegisterFunc(L, -2, "isForceSyncLoadAsset", _g_get_isForceSyncLoadAsset);
		Utils.RegisterFunc(L, -2, "OPEN_ENTITY_PROFILER_MARKER", _g_get_OPEN_ENTITY_PROFILER_MARKER);
		Utils.RegisterFunc(L, -2, "OPEN_ModEntity", _g_get_OPEN_ModEntity);
		Utils.RegisterFunc(L, -2, "isPause", _g_get_isPause);
		Utils.RegisterFunc(L, -2, "EFFECT_SIMULATE_OPTIMIZATION", _g_get_EFFECT_SIMULATE_OPTIMIZATION);
		Utils.RegisterFunc(L, -2, "ENABLE_PLAYABLE_ANIMATOR", _g_get_ENABLE_PLAYABLE_ANIMATOR);
		Utils.RegisterFunc(L, -2, "MOUNT_PRELOAD", _g_get_MOUNT_PRELOAD);
		Utils.RegisterFunc(L, -2, "BULLET_PRELOAD", _g_get_BULLET_PRELOAD);
		Utils.RegisterFunc(L, -2, "SUMMONED_PRELOAD", _g_get_SUMMONED_PRELOAD);
		Utils.RegisterFunc(L, -2, "BATTLE_FSM_MULTITHREAD_ENABLED", _g_get_BATTLE_FSM_MULTITHREAD_ENABLED);
		Utils.RegisterFunc(L, -2, "BATTLE_ANIMATOR_MULTITHREAD_ENABLED", _g_get_BATTLE_ANIMATOR_MULTITHREAD_ENABLED);
		Utils.RegisterFunc(L, -2, "BATTLE_GLOBAL_AI_ENABLED", _g_get_BATTLE_GLOBAL_AI_ENABLED);
		Utils.RegisterFunc(L, -2, "BATTLE_GLOBAL_PARTICLE_ENABLED", _g_get_BATTLE_GLOBAL_PARTICLE_ENABLED);
		Utils.RegisterFunc(L, -2, "OPEN_OLD_HEIGHT_MAP_MODE", _g_get_OPEN_OLD_HEIGHT_MAP_MODE);
		Utils.RegisterFunc(L, -2, "OPEN_ENTITY_FRAMES_LOAD", _g_get_OPEN_ENTITY_FRAMES_LOAD);
		Utils.RegisterFunc(L, -2, "MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING", _g_get_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING);
		Utils.RegisterFunc(L, -2, "MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE", _g_get_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE);
		Utils.RegisterFunc(L, -2, "OPEN_WAIT_EFFECT_LOAD_CREATEENTITY", _g_get_OPEN_WAIT_EFFECT_LOAD_CREATEENTITY);
		Utils.RegisterFunc(L, -2, "OPEN_CREATE_EFFECT_PRE_INSTANCE", _g_get_OPEN_CREATE_EFFECT_PRE_INSTANCE);
		Utils.RegisterFunc(L, -2, "EFFECT_ASYNC_INSTANTIATE", _g_get_EFFECT_ASYNC_INSTANTIATE);
		Utils.RegisterFunc(L, -2, "USE_NAV_MOVE_FOR_NPC", _g_get_USE_NAV_MOVE_FOR_NPC);
		Utils.RegisterFunc(L, -2, "FAST_GROUND_FOR_NPC", _g_get_FAST_GROUND_FOR_NPC);
		Utils.RegisterFunc(L, -2, "SUB_OBJ_TEST", _g_get_SUB_OBJ_TEST);
		Utils.RegisterFunc(L, -2, "FORBID_PLAYER_INPUT", _g_get_FORBID_PLAYER_INPUT);
		Utils.RegisterFunc(L, -2, "CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE", _g_get_CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE);
		Utils.RegisterFunc(L, -2, "OPEN_ASYNC_LOAD_CLIP", _g_get_OPEN_ASYNC_LOAD_CLIP);
		Utils.RegisterFunc(L, -2, "OPEN_LOADINGSCENE_SYNC_LOAD", _g_get_OPEN_LOADINGSCENE_SYNC_LOAD);
		Utils.RegisterFunc(L, -2, "isLoadingSceneBlockFrames", _g_get_isLoadingSceneBlockFrames);
		Utils.RegisterFunc(L, -2, "isLoadingSceneClearPool", _g_get_isLoadingSceneClearPool);
		Utils.RegisterFunc(L, -2, "ASYNC_LOAD_TIMELINE", _g_get_ASYNC_LOAD_TIMELINE);
		Utils.RegisterFunc(L, -2, "ASYNC_INST_TIMELINE", _g_get_ASYNC_INST_TIMELINE);
		Utils.RegisterFunc(L, -2, "KIBO_VERSUS_AI_RUN_SERVICE", _g_get_KIBO_VERSUS_AI_RUN_SERVICE);
		Utils.RegisterFunc(L, -2, "KIBO_RING_ASSET_ALL_LOAD", _g_get_KIBO_RING_ASSET_ALL_LOAD);
		Utils.RegisterFunc(L, -2, "AdjustMonsterToGround", _g_get_AdjustMonsterToGround);
		Utils.RegisterFunc(L, -2, "WaitTillGroundReady", _g_get_WaitTillGroundReady);
		Utils.RegisterFunc(L, -2, "FindSuggestGround", _g_get_FindSuggestGround);
		Utils.RegisterFunc(L, -2, "AutoCloseAOI", _g_get_AutoCloseAOI);
		Utils.RegisterFunc(L, -2, "BATTLE_ATTR_STORE_OPT", _g_get_BATTLE_ATTR_STORE_OPT);
		Utils.RegisterFunc(L, -2, "USE_SKILL_MODE", _g_get_USE_SKILL_MODE);
		Utils.RegisterFunc(L, -2, "USE_DYNAMIC_ITEM_RENDERER", _g_get_USE_DYNAMIC_ITEM_RENDERER);
		Utils.RegisterFunc(L, -2, "isInitEntityAsync", _g_get_isInitEntityAsync);
		Utils.RegisterFunc(L, -2, "OPEN_INSTANTIATEASYNC", _g_get_OPEN_INSTANTIATEASYNC);
		Utils.RegisterFunc(L, -2, "OPEN_LOADALLCLIP", _g_get_OPEN_LOADALLCLIP);
		Utils.RegisterFunc(L, -2, "OPEN_MODUPDATE", _g_get_OPEN_MODUPDATE);
		Utils.RegisterFunc(L, -2, "OPEN_WORLDITEMSILENCE", _g_get_OPEN_WORLDITEMSILENCE);
		Utils.RegisterFunc(L, -2, "OPEN_DYNAMICFRAMESUPDATEBATCH", _g_get_OPEN_DYNAMICFRAMESUPDATEBATCH);
		Utils.RegisterFunc(L, -2, "OPEN_EFFECTPRIORITYBLOCK", _g_get_OPEN_EFFECTPRIORITYBLOCK);
		Utils.RegisterFunc(L, -2, "DEBUG_AllSkillCDMultiValue", _g_get_DEBUG_AllSkillCDMultiValue);
		Utils.RegisterFunc(L, -2, "OPEN_ManualCrash", _g_get_OPEN_ManualCrash);
		Utils.RegisterFunc(L, -2, "OPEN_DETAIL_PROFILER", _g_get_OPEN_DETAIL_PROFILER);
		Utils.RegisterFunc(L, -2, "OPEN_KIBO_SIMPLE_TERRAIN", _g_get_OPEN_KIBO_SIMPLE_TERRAIN);
		Utils.RegisterFunc(L, -2, "DEBUG_KiboDuelOptimizationMask", _g_get_DEBUG_KiboDuelOptimizationMask);
		Utils.RegisterFunc(L, -2, "OPEN_BLOCKEFFECTGET", _g_get_OPEN_BLOCKEFFECTGET);
		Utils.RegisterFunc(L, -2, "OPEN_BLOCKBUFFEFFECT", _g_get_OPEN_BLOCKBUFFEFFECT);
		Utils.RegisterFunc(L, -2, "OPEN_BLOCKHITEFFECT", _g_get_OPEN_BLOCKHITEFFECT);
		Utils.RegisterFunc(L, -2, "OPEN_BLOCKWORLDITEM", _g_get_OPEN_BLOCKWORLDITEM);
		Utils.RegisterFunc(L, -2, "OPEN_LogicUpdateBreakByEntity", _g_get_OPEN_LogicUpdateBreakByEntity);
		Utils.RegisterFunc(L, -2, "OPEN_MAINCONTROL_BLOCKEFFECT", _g_get_OPEN_MAINCONTROL_BLOCKEFFECT);
		Utils.RegisterFunc(L, -2, "OPEN_PET_BLOCKEFFECT", _g_get_OPEN_PET_BLOCKEFFECT);
		Utils.RegisterFunc(L, -2, "EFFECT_OPTPERCENT", _g_get_EFFECT_OPTPERCENT);
		Utils.RegisterFunc(L, -2, "EFFECT_LOW_STATE", _g_get_EFFECT_LOW_STATE);
		Utils.RegisterFunc(L, -2, "EFFECT_MID_STATE", _g_get_EFFECT_MID_STATE);
		Utils.RegisterFunc(L, -2, "EFFECT_HIGH_STATE", _g_get_EFFECT_HIGH_STATE);
		Utils.RegisterFunc(L, -2, "EFFECT_PREF_STATE", _g_get_EFFECT_PREF_STATE);
		Utils.RegisterFunc(L, -2, "USE_NEW_EFFECTMANAGER", _g_get_USE_NEW_EFFECTMANAGER);
		Utils.RegisterFunc(L, -2, "debugCancleEntityList", _g_get_debugCancleEntityList);
		Utils.RegisterFunc(L, -2, "debugCancleMarkList", _g_get_debugCancleMarkList);
		Utils.RegisterFunc(L, -2, "OPEN_BloackBattleUIMask", _g_get_OPEN_BloackBattleUIMask);
		Utils.RegisterFunc(L, -2, "languageAbbrev", _g_get_languageAbbrev);
		Utils.RegisterFunc(L, -2, "log", _g_get_log);
		Utils.RegisterFunc(L, -2, "timeScale", _g_get_timeScale);
		Utils.RegisterFunc(L, -2, "drawPath", _g_get_drawPath);
		Utils.RegisterFunc(L, -2, "IsRePlay", _g_get_IsRePlay);
		Utils.RegisterFunc(L, -2, "IsRecordFrameData", _g_get_IsRecordFrameData);
		Utils.RegisterFunc(L, -2, "IsBattleSimulator", _g_get_IsBattleSimulator);
		Utils.RegisterFunc(L, -2, "IsKiboDuelSimulator", _g_get_IsKiboDuelSimulator);
		Utils.RegisterFunc(L, -2, "IsKiboRingSimulator", _g_get_IsKiboRingSimulator);
		Utils.RegisterFunc(L, -2, "IsSkipCreatePlayer", _g_get_IsSkipCreatePlayer);
		Utils.RegisterFunc(L, -2, "IsAirTravel", _g_get_IsAirTravel);
		Utils.RegisterFunc(L, -2, "IsProfilerMode", _g_get_IsProfilerMode);
		Utils.RegisterFunc(L, -2, "OpenMemoryCheck", _g_get_OpenMemoryCheck);
		Utils.RegisterFunc(L, -2, "isDebugFindPoint", _g_get_isDebugFindPoint);
		Utils.RegisterFunc(L, -2, "isDebugMode", _g_get_isDebugMode);
		Utils.RegisterFunc(L, -2, "useDebugCMD", _g_get_useDebugCMD);
		Utils.RegisterFunc(L, -2, "useNewEnterBattle", _g_get_useNewEnterBattle);
		Utils.RegisterFunc(L, -2, "isTeamBattle", _g_get_isTeamBattle);
		Utils.RegisterFunc(L, -2, "showPlayerDamageText", _g_get_showPlayerDamageText);
		Utils.RegisterFunc(L, -2, "showSoliderDamageText", _g_get_showSoliderDamageText);
		Utils.RegisterFunc(L, -2, "isFormationObjectActive", _g_get_isFormationObjectActive);
		Utils.RegisterFunc(L, -2, "AICastSkillType", _g_get_AICastSkillType);
		Utils.RegisterFunc(L, -2, "GameControlType", _g_get_GameControlType);
		Utils.RegisterFunc(L, -2, "isAutoTestBattle", _g_get_isAutoTestBattle);
		Utils.RegisterFunc(L, -2, "isCollectCount", _g_get_isCollectCount);
		Utils.RegisterFunc(L, -2, "numWorkers", _g_get_numWorkers);
		Utils.RegisterFunc(L, -2, "funcIndex", _g_get_funcIndex);
		Utils.RegisterFunc(L, -2, "funcIndex1", _g_get_funcIndex1);
		Utils.RegisterFunc(L, -2, "isMonoCecil", _g_get_isMonoCecil);
		Utils.RegisterFunc(L, -2, "useAvatarHero", _g_get_useAvatarHero);
		Utils.RegisterFunc(L, -2, "behaviorTreeDebug", _g_get_behaviorTreeDebug);
		Utils.RegisterFunc(L, -2, "displayCollisionCheckBox", _g_get_displayCollisionCheckBox);
		Utils.RegisterFunc(L, -2, "displayBulletMovePath", _g_get_displayBulletMovePath);
		Utils.RegisterFunc(L, -2, "open_bullet_debug_info", _g_get_open_bullet_debug_info);
		Utils.RegisterFunc(L, -2, "displayServerSkillTarget", _g_get_displayServerSkillTarget);
		Utils.RegisterFunc(L, -2, "gmOpenForbidFlyArea", _g_get_gmOpenForbidFlyArea);
		Utils.RegisterFunc(L, -2, "timelineBehaivorSoft", _g_get_timelineBehaivorSoft);
		Utils.RegisterFunc(L, -2, "timelineBehaivorToArray", _g_get_timelineBehaivorToArray);
		Utils.RegisterFunc(L, -2, "fxLayer", _g_get_fxLayer);
		Utils.RegisterFunc(L, -2, "timeLineLayer", _g_get_timeLineLayer);
		Utils.RegisterFunc(L, -2, "hiddenLayer", _g_get_hiddenLayer);
		Utils.RegisterFunc(L, -2, "mountFlyWaterEffect", _g_get_mountFlyWaterEffect);
		Utils.RegisterFunc(L, -2, "mountFlyWaterCamEffect", _g_get_mountFlyWaterCamEffect);
		Utils.RegisterFunc(L, -2, "PET_COMBOBREAK_THRESHOLD_FORMULA", _g_get_PET_COMBOBREAK_THRESHOLD_FORMULA);
		Utils.RegisterFunc(L, -2, "SkillEditorLoadAsset", _g_get_SkillEditorLoadAsset);
		Utils.RegisterFunc(L, -2, "SkillEditorSaveAsset", _g_get_SkillEditorSaveAsset);
		Utils.RegisterFunc(L, -2, "openRVO", _g_get_openRVO);
		Utils.RegisterFunc(L, -2, "openAIControlMove", _g_get_openAIControlMove);
		Utils.RegisterFunc(L, -2, "IgnoreMountSatiety", _g_get_IgnoreMountSatiety);
		Utils.RegisterFunc(L, -2, "OPEN_NPC_OPTIMIZATION", _g_get_OPEN_NPC_OPTIMIZATION);
		Utils.RegisterFunc(L, -2, "OPEN_KIBOLEITAI_PRELOAD_TEST", _g_get_OPEN_KIBOLEITAI_PRELOAD_TEST);
		Utils.RegisterFunc(L, -2, "OPEN_SKILL_MOVE_OPTIMIZATION", _g_get_OPEN_SKILL_MOVE_OPTIMIZATION);
		Utils.RegisterFunc(L, -2, "OPEN_BAKE_EFFECT_BONE_OFFEST", _g_get_OPEN_BAKE_EFFECT_BONE_OFFEST);
		Utils.RegisterFunc(L, -2, "LastPostRemoveEntityWithEntityId", _g_get_LastPostRemoveEntityWithEntityId);
		Utils.RegisterFunc(L, -2, "PERLOAD_BREAK_RECORD", _g_get_PERLOAD_BREAK_RECORD);
		Utils.RegisterFunc(L, -2, "OPEN_OBSTACLECROSSING", _g_get_OPEN_OBSTACLECROSSING);
		Utils.RegisterFunc(L, -2, "ENTITY_SYSTEM_FORCE_OPT", _g_get_ENTITY_SYSTEM_FORCE_OPT);
		Utils.RegisterFunc(L, -2, "EFFECT_FORCE_SIMULATE_OPTIMIZATION", _g_get_EFFECT_FORCE_SIMULATE_OPTIMIZATION);
		Utils.RegisterFunc(L, -2, "EFFECT_FORCE_SIMULATE_SKIP_FRAMES", _g_get_EFFECT_FORCE_SIMULATE_SKIP_FRAMES);
		Utils.RegisterFunc(L, -2, "OPEN_OBSTACLECROSSING_SYNC", _g_get_OPEN_OBSTACLECROSSING_SYNC);
		Utils.RegisterFunc(L, -2, "HEAD_MONO_OPT", _g_get_HEAD_MONO_OPT);
		Utils.RegisterFunc(L, -2, "HEAD_MONO_OPT_UseManualUpdateLod", _g_get_HEAD_MONO_OPT_UseManualUpdateLod);
		Utils.RegisterFunc(L, -2, "LOGIC_MAX_FRAMERATE", _g_get_LOGIC_MAX_FRAMERATE);
		Utils.RegisterFunc(L, -2, "MONSTER_SKILL_BATTLE_PRELOAD", _g_get_MONSTER_SKILL_BATTLE_PRELOAD);
		Utils.RegisterFunc(L, -2, "ENTITY_WAIT_ANIMATION_LOADED", _g_get_ENTITY_WAIT_ANIMATION_LOADED);
		Utils.RegisterFunc(L, -2, "DRAW_COLLIDER_TRIGGER", _g_get_DRAW_COLLIDER_TRIGGER);
		Utils.RegisterFunc(L, -1, "forceSyncLoadAssetMask", _s_set_forceSyncLoadAssetMask);
		Utils.RegisterFunc(L, -1, "OPEN_ENTITY_PROFILER_MARKER", _s_set_OPEN_ENTITY_PROFILER_MARKER);
		Utils.RegisterFunc(L, -1, "OPEN_ModEntity", _s_set_OPEN_ModEntity);
		Utils.RegisterFunc(L, -1, "isPause", _s_set_isPause);
		Utils.RegisterFunc(L, -1, "ENABLE_PLAYABLE_ANIMATOR", _s_set_ENABLE_PLAYABLE_ANIMATOR);
		Utils.RegisterFunc(L, -1, "BATTLE_FSM_MULTITHREAD_ENABLED", _s_set_BATTLE_FSM_MULTITHREAD_ENABLED);
		Utils.RegisterFunc(L, -1, "BATTLE_ANIMATOR_MULTITHREAD_ENABLED", _s_set_BATTLE_ANIMATOR_MULTITHREAD_ENABLED);
		Utils.RegisterFunc(L, -1, "BATTLE_GLOBAL_AI_ENABLED", _s_set_BATTLE_GLOBAL_AI_ENABLED);
		Utils.RegisterFunc(L, -1, "BATTLE_GLOBAL_PARTICLE_ENABLED", _s_set_BATTLE_GLOBAL_PARTICLE_ENABLED);
		Utils.RegisterFunc(L, -1, "OPEN_OLD_HEIGHT_MAP_MODE", _s_set_OPEN_OLD_HEIGHT_MAP_MODE);
		Utils.RegisterFunc(L, -1, "OPEN_ENTITY_FRAMES_LOAD", _s_set_OPEN_ENTITY_FRAMES_LOAD);
		Utils.RegisterFunc(L, -1, "MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING", _s_set_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING);
		Utils.RegisterFunc(L, -1, "MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE", _s_set_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE);
		Utils.RegisterFunc(L, -1, "OPEN_WAIT_EFFECT_LOAD_CREATEENTITY", _s_set_OPEN_WAIT_EFFECT_LOAD_CREATEENTITY);
		Utils.RegisterFunc(L, -1, "OPEN_CREATE_EFFECT_PRE_INSTANCE", _s_set_OPEN_CREATE_EFFECT_PRE_INSTANCE);
		Utils.RegisterFunc(L, -1, "EFFECT_ASYNC_INSTANTIATE", _s_set_EFFECT_ASYNC_INSTANTIATE);
		Utils.RegisterFunc(L, -1, "USE_NAV_MOVE_FOR_NPC", _s_set_USE_NAV_MOVE_FOR_NPC);
		Utils.RegisterFunc(L, -1, "FAST_GROUND_FOR_NPC", _s_set_FAST_GROUND_FOR_NPC);
		Utils.RegisterFunc(L, -1, "SUB_OBJ_TEST", _s_set_SUB_OBJ_TEST);
		Utils.RegisterFunc(L, -1, "FORBID_PLAYER_INPUT", _s_set_FORBID_PLAYER_INPUT);
		Utils.RegisterFunc(L, -1, "CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE", _s_set_CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE);
		Utils.RegisterFunc(L, -1, "OPEN_ASYNC_LOAD_CLIP", _s_set_OPEN_ASYNC_LOAD_CLIP);
		Utils.RegisterFunc(L, -1, "OPEN_LOADINGSCENE_SYNC_LOAD", _s_set_OPEN_LOADINGSCENE_SYNC_LOAD);
		Utils.RegisterFunc(L, -1, "isLoadingSceneBlockFrames", _s_set_isLoadingSceneBlockFrames);
		Utils.RegisterFunc(L, -1, "isLoadingSceneClearPool", _s_set_isLoadingSceneClearPool);
		Utils.RegisterFunc(L, -1, "ASYNC_LOAD_TIMELINE", _s_set_ASYNC_LOAD_TIMELINE);
		Utils.RegisterFunc(L, -1, "ASYNC_INST_TIMELINE", _s_set_ASYNC_INST_TIMELINE);
		Utils.RegisterFunc(L, -1, "KIBO_VERSUS_AI_RUN_SERVICE", _s_set_KIBO_VERSUS_AI_RUN_SERVICE);
		Utils.RegisterFunc(L, -1, "KIBO_RING_ASSET_ALL_LOAD", _s_set_KIBO_RING_ASSET_ALL_LOAD);
		Utils.RegisterFunc(L, -1, "AdjustMonsterToGround", _s_set_AdjustMonsterToGround);
		Utils.RegisterFunc(L, -1, "WaitTillGroundReady", _s_set_WaitTillGroundReady);
		Utils.RegisterFunc(L, -1, "FindSuggestGround", _s_set_FindSuggestGround);
		Utils.RegisterFunc(L, -1, "AutoCloseAOI", _s_set_AutoCloseAOI);
		Utils.RegisterFunc(L, -1, "BATTLE_ATTR_STORE_OPT", _s_set_BATTLE_ATTR_STORE_OPT);
		Utils.RegisterFunc(L, -1, "USE_SKILL_MODE", _s_set_USE_SKILL_MODE);
		Utils.RegisterFunc(L, -1, "USE_DYNAMIC_ITEM_RENDERER", _s_set_USE_DYNAMIC_ITEM_RENDERER);
		Utils.RegisterFunc(L, -1, "isInitEntityAsync", _s_set_isInitEntityAsync);
		Utils.RegisterFunc(L, -1, "OPEN_INSTANTIATEASYNC", _s_set_OPEN_INSTANTIATEASYNC);
		Utils.RegisterFunc(L, -1, "OPEN_LOADALLCLIP", _s_set_OPEN_LOADALLCLIP);
		Utils.RegisterFunc(L, -1, "OPEN_MODUPDATE", _s_set_OPEN_MODUPDATE);
		Utils.RegisterFunc(L, -1, "OPEN_WORLDITEMSILENCE", _s_set_OPEN_WORLDITEMSILENCE);
		Utils.RegisterFunc(L, -1, "OPEN_DYNAMICFRAMESUPDATEBATCH", _s_set_OPEN_DYNAMICFRAMESUPDATEBATCH);
		Utils.RegisterFunc(L, -1, "OPEN_EFFECTPRIORITYBLOCK", _s_set_OPEN_EFFECTPRIORITYBLOCK);
		Utils.RegisterFunc(L, -1, "DEBUG_AllSkillCDMultiValue", _s_set_DEBUG_AllSkillCDMultiValue);
		Utils.RegisterFunc(L, -1, "OPEN_ManualCrash", _s_set_OPEN_ManualCrash);
		Utils.RegisterFunc(L, -1, "OPEN_DETAIL_PROFILER", _s_set_OPEN_DETAIL_PROFILER);
		Utils.RegisterFunc(L, -1, "OPEN_KIBO_SIMPLE_TERRAIN", _s_set_OPEN_KIBO_SIMPLE_TERRAIN);
		Utils.RegisterFunc(L, -1, "DEBUG_KiboDuelOptimizationMask", _s_set_DEBUG_KiboDuelOptimizationMask);
		Utils.RegisterFunc(L, -1, "OPEN_BLOCKEFFECTGET", _s_set_OPEN_BLOCKEFFECTGET);
		Utils.RegisterFunc(L, -1, "OPEN_BLOCKBUFFEFFECT", _s_set_OPEN_BLOCKBUFFEFFECT);
		Utils.RegisterFunc(L, -1, "OPEN_BLOCKHITEFFECT", _s_set_OPEN_BLOCKHITEFFECT);
		Utils.RegisterFunc(L, -1, "OPEN_BLOCKWORLDITEM", _s_set_OPEN_BLOCKWORLDITEM);
		Utils.RegisterFunc(L, -1, "OPEN_LogicUpdateBreakByEntity", _s_set_OPEN_LogicUpdateBreakByEntity);
		Utils.RegisterFunc(L, -1, "OPEN_MAINCONTROL_BLOCKEFFECT", _s_set_OPEN_MAINCONTROL_BLOCKEFFECT);
		Utils.RegisterFunc(L, -1, "OPEN_PET_BLOCKEFFECT", _s_set_OPEN_PET_BLOCKEFFECT);
		Utils.RegisterFunc(L, -1, "EFFECT_OPTPERCENT", _s_set_EFFECT_OPTPERCENT);
		Utils.RegisterFunc(L, -1, "EFFECT_LOW_STATE", _s_set_EFFECT_LOW_STATE);
		Utils.RegisterFunc(L, -1, "EFFECT_MID_STATE", _s_set_EFFECT_MID_STATE);
		Utils.RegisterFunc(L, -1, "EFFECT_HIGH_STATE", _s_set_EFFECT_HIGH_STATE);
		Utils.RegisterFunc(L, -1, "EFFECT_PREF_STATE", _s_set_EFFECT_PREF_STATE);
		Utils.RegisterFunc(L, -1, "USE_NEW_EFFECTMANAGER", _s_set_USE_NEW_EFFECTMANAGER);
		Utils.RegisterFunc(L, -1, "debugCancleEntityList", _s_set_debugCancleEntityList);
		Utils.RegisterFunc(L, -1, "debugCancleMarkList", _s_set_debugCancleMarkList);
		Utils.RegisterFunc(L, -1, "OPEN_BloackBattleUIMask", _s_set_OPEN_BloackBattleUIMask);
		Utils.RegisterFunc(L, -1, "languageAbbrev", _s_set_languageAbbrev);
		Utils.RegisterFunc(L, -1, "log", _s_set_log);
		Utils.RegisterFunc(L, -1, "timeScale", _s_set_timeScale);
		Utils.RegisterFunc(L, -1, "drawPath", _s_set_drawPath);
		Utils.RegisterFunc(L, -1, "IsRePlay", _s_set_IsRePlay);
		Utils.RegisterFunc(L, -1, "IsRecordFrameData", _s_set_IsRecordFrameData);
		Utils.RegisterFunc(L, -1, "IsBattleSimulator", _s_set_IsBattleSimulator);
		Utils.RegisterFunc(L, -1, "IsKiboDuelSimulator", _s_set_IsKiboDuelSimulator);
		Utils.RegisterFunc(L, -1, "IsKiboRingSimulator", _s_set_IsKiboRingSimulator);
		Utils.RegisterFunc(L, -1, "IsSkipCreatePlayer", _s_set_IsSkipCreatePlayer);
		Utils.RegisterFunc(L, -1, "IsAirTravel", _s_set_IsAirTravel);
		Utils.RegisterFunc(L, -1, "IsProfilerMode", _s_set_IsProfilerMode);
		Utils.RegisterFunc(L, -1, "OpenMemoryCheck", _s_set_OpenMemoryCheck);
		Utils.RegisterFunc(L, -1, "isDebugFindPoint", _s_set_isDebugFindPoint);
		Utils.RegisterFunc(L, -1, "isDebugMode", _s_set_isDebugMode);
		Utils.RegisterFunc(L, -1, "useDebugCMD", _s_set_useDebugCMD);
		Utils.RegisterFunc(L, -1, "useNewEnterBattle", _s_set_useNewEnterBattle);
		Utils.RegisterFunc(L, -1, "isTeamBattle", _s_set_isTeamBattle);
		Utils.RegisterFunc(L, -1, "showPlayerDamageText", _s_set_showPlayerDamageText);
		Utils.RegisterFunc(L, -1, "showSoliderDamageText", _s_set_showSoliderDamageText);
		Utils.RegisterFunc(L, -1, "isFormationObjectActive", _s_set_isFormationObjectActive);
		Utils.RegisterFunc(L, -1, "AICastSkillType", _s_set_AICastSkillType);
		Utils.RegisterFunc(L, -1, "GameControlType", _s_set_GameControlType);
		Utils.RegisterFunc(L, -1, "isAutoTestBattle", _s_set_isAutoTestBattle);
		Utils.RegisterFunc(L, -1, "isCollectCount", _s_set_isCollectCount);
		Utils.RegisterFunc(L, -1, "numWorkers", _s_set_numWorkers);
		Utils.RegisterFunc(L, -1, "funcIndex", _s_set_funcIndex);
		Utils.RegisterFunc(L, -1, "funcIndex1", _s_set_funcIndex1);
		Utils.RegisterFunc(L, -1, "isMonoCecil", _s_set_isMonoCecil);
		Utils.RegisterFunc(L, -1, "useAvatarHero", _s_set_useAvatarHero);
		Utils.RegisterFunc(L, -1, "behaviorTreeDebug", _s_set_behaviorTreeDebug);
		Utils.RegisterFunc(L, -1, "displayCollisionCheckBox", _s_set_displayCollisionCheckBox);
		Utils.RegisterFunc(L, -1, "displayBulletMovePath", _s_set_displayBulletMovePath);
		Utils.RegisterFunc(L, -1, "open_bullet_debug_info", _s_set_open_bullet_debug_info);
		Utils.RegisterFunc(L, -1, "displayServerSkillTarget", _s_set_displayServerSkillTarget);
		Utils.RegisterFunc(L, -1, "gmOpenForbidFlyArea", _s_set_gmOpenForbidFlyArea);
		Utils.RegisterFunc(L, -1, "timelineBehaivorSoft", _s_set_timelineBehaivorSoft);
		Utils.RegisterFunc(L, -1, "timelineBehaivorToArray", _s_set_timelineBehaivorToArray);
		Utils.RegisterFunc(L, -1, "fxLayer", _s_set_fxLayer);
		Utils.RegisterFunc(L, -1, "timeLineLayer", _s_set_timeLineLayer);
		Utils.RegisterFunc(L, -1, "hiddenLayer", _s_set_hiddenLayer);
		Utils.RegisterFunc(L, -1, "mountFlyWaterEffect", _s_set_mountFlyWaterEffect);
		Utils.RegisterFunc(L, -1, "mountFlyWaterCamEffect", _s_set_mountFlyWaterCamEffect);
		Utils.RegisterFunc(L, -1, "PET_COMBOBREAK_THRESHOLD_FORMULA", _s_set_PET_COMBOBREAK_THRESHOLD_FORMULA);
		Utils.RegisterFunc(L, -1, "SkillEditorLoadAsset", _s_set_SkillEditorLoadAsset);
		Utils.RegisterFunc(L, -1, "SkillEditorSaveAsset", _s_set_SkillEditorSaveAsset);
		Utils.RegisterFunc(L, -1, "openRVO", _s_set_openRVO);
		Utils.RegisterFunc(L, -1, "openAIControlMove", _s_set_openAIControlMove);
		Utils.RegisterFunc(L, -1, "IgnoreMountSatiety", _s_set_IgnoreMountSatiety);
		Utils.RegisterFunc(L, -1, "OPEN_NPC_OPTIMIZATION", _s_set_OPEN_NPC_OPTIMIZATION);
		Utils.RegisterFunc(L, -1, "OPEN_KIBOLEITAI_PRELOAD_TEST", _s_set_OPEN_KIBOLEITAI_PRELOAD_TEST);
		Utils.RegisterFunc(L, -1, "OPEN_SKILL_MOVE_OPTIMIZATION", _s_set_OPEN_SKILL_MOVE_OPTIMIZATION);
		Utils.RegisterFunc(L, -1, "OPEN_BAKE_EFFECT_BONE_OFFEST", _s_set_OPEN_BAKE_EFFECT_BONE_OFFEST);
		Utils.RegisterFunc(L, -1, "LastPostRemoveEntityWithEntityId", _s_set_LastPostRemoveEntityWithEntityId);
		Utils.RegisterFunc(L, -1, "PERLOAD_BREAK_RECORD", _s_set_PERLOAD_BREAK_RECORD);
		Utils.RegisterFunc(L, -1, "OPEN_OBSTACLECROSSING", _s_set_OPEN_OBSTACLECROSSING);
		Utils.RegisterFunc(L, -1, "ENTITY_SYSTEM_FORCE_OPT", _s_set_ENTITY_SYSTEM_FORCE_OPT);
		Utils.RegisterFunc(L, -1, "EFFECT_FORCE_SIMULATE_OPTIMIZATION", _s_set_EFFECT_FORCE_SIMULATE_OPTIMIZATION);
		Utils.RegisterFunc(L, -1, "EFFECT_FORCE_SIMULATE_SKIP_FRAMES", _s_set_EFFECT_FORCE_SIMULATE_SKIP_FRAMES);
		Utils.RegisterFunc(L, -1, "OPEN_OBSTACLECROSSING_SYNC", _s_set_OPEN_OBSTACLECROSSING_SYNC);
		Utils.RegisterFunc(L, -1, "HEAD_MONO_OPT", _s_set_HEAD_MONO_OPT);
		Utils.RegisterFunc(L, -1, "HEAD_MONO_OPT_UseManualUpdateLod", _s_set_HEAD_MONO_OPT_UseManualUpdateLod);
		Utils.RegisterFunc(L, -1, "LOGIC_MAX_FRAMERATE", _s_set_LOGIC_MAX_FRAMERATE);
		Utils.RegisterFunc(L, -1, "MONSTER_SKILL_BATTLE_PRELOAD", _s_set_MONSTER_SKILL_BATTLE_PRELOAD);
		Utils.RegisterFunc(L, -1, "ENTITY_WAIT_ANIMATION_LOADED", _s_set_ENTITY_WAIT_ANIMATION_LOADED);
		Utils.RegisterFunc(L, -1, "DRAW_COLLIDER_TRIGGER", _s_set_DRAW_COLLIDER_TRIGGER);
		Utils.EndClassRegister(typeFromHandle, L, translator);
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int __CreateInstance(IntPtr L)
	{
		return Lua.luaL_error(L, "Lens.Gameplay.Modules.BigWorld.Macro does not have a constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DebugCancleEntity_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				int id = LuaRef.xlua_tointeger(L, 1);
				int minFrame = LuaRef.xlua_tointeger(L, 2);
				int maxFrame = LuaRef.xlua_tointeger(L, 3);
				Macro.DebugCancleEntity(id, minFrame, maxFrame);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				int id2 = LuaRef.xlua_tointeger(L, 1);
				int minFrame2 = LuaRef.xlua_tointeger(L, 2);
				Macro.DebugCancleEntity(id2, minFrame2);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				Macro.DebugCancleEntity(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Macro.DebugCancleEntity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DebugCancleMark_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 5 && objectTranslator.Assignable<Macro.ECacheManager>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 1, out Macro.ECacheManager v);
				long hash = LuaRef.lua_toint64(L, 2);
				int mark = LuaRef.xlua_tointeger(L, 3);
				int minFrame = LuaRef.xlua_tointeger(L, 4);
				int maxFrame = LuaRef.xlua_tointeger(L, 5);
				Macro.DebugCancleMark(v, hash, mark, minFrame, maxFrame);
				return 0;
			}
			if (num == 4 && objectTranslator.Assignable<Macro.ECacheManager>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out Macro.ECacheManager v2);
				long hash2 = LuaRef.lua_toint64(L, 2);
				int mark2 = LuaRef.xlua_tointeger(L, 3);
				int minFrame2 = LuaRef.xlua_tointeger(L, 4);
				Macro.DebugCancleMark(v2, hash2, mark2, minFrame2);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<Macro.ECacheManager>(L, 1) && (LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2) || LuaRef.lua_isint64(L, 2)) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Macro.ECacheManager v3);
				long hash3 = LuaRef.lua_toint64(L, 2);
				int mark3 = LuaRef.xlua_tointeger(L, 3);
				Macro.DebugCancleMark(v3, hash3, mark3);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.Macro.DebugCancleMark!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceSyncLoadAssetMask(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.forceSyncLoadAssetMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isForceSyncLoadAsset(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isForceSyncLoadAsset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_ENTITY_PROFILER_MARKER(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_ENTITY_PROFILER_MARKER);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_ModEntity(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.OPEN_ModEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPause(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isPause);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_SIMULATE_OPTIMIZATION(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_SIMULATE_OPTIMIZATION);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ENABLE_PLAYABLE_ANIMATOR(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.ENABLE_PLAYABLE_ANIMATOR);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MOUNT_PRELOAD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.MOUNT_PRELOAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BULLET_PRELOAD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.BULLET_PRELOAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SUMMONED_PRELOAD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.SUMMONED_PRELOAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BATTLE_FSM_MULTITHREAD_ENABLED(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.BATTLE_FSM_MULTITHREAD_ENABLED);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BATTLE_ANIMATOR_MULTITHREAD_ENABLED(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.BATTLE_ANIMATOR_MULTITHREAD_ENABLED);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BATTLE_GLOBAL_AI_ENABLED(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.BATTLE_GLOBAL_AI_ENABLED);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BATTLE_GLOBAL_PARTICLE_ENABLED(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.BATTLE_GLOBAL_PARTICLE_ENABLED);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_OLD_HEIGHT_MAP_MODE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_OLD_HEIGHT_MAP_MODE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_ENTITY_FRAMES_LOAD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_ENTITY_FRAMES_LOAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_WAIT_EFFECT_LOAD_CREATEENTITY(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_WAIT_EFFECT_LOAD_CREATEENTITY);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_CREATE_EFFECT_PRE_INSTANCE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_CREATE_EFFECT_PRE_INSTANCE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_ASYNC_INSTANTIATE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_ASYNC_INSTANTIATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_USE_NAV_MOVE_FOR_NPC(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.USE_NAV_MOVE_FOR_NPC);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FAST_GROUND_FOR_NPC(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.FAST_GROUND_FOR_NPC);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SUB_OBJ_TEST(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.SUB_OBJ_TEST);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FORBID_PLAYER_INPUT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.FORBID_PLAYER_INPUT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_ASYNC_LOAD_CLIP(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_ASYNC_LOAD_CLIP);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_LOADINGSCENE_SYNC_LOAD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_LOADINGSCENE_SYNC_LOAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLoadingSceneBlockFrames(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isLoadingSceneBlockFrames);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isLoadingSceneClearPool(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isLoadingSceneClearPool);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ASYNC_LOAD_TIMELINE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.ASYNC_LOAD_TIMELINE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ASYNC_INST_TIMELINE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.ASYNC_INST_TIMELINE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KIBO_VERSUS_AI_RUN_SERVICE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.KIBO_VERSUS_AI_RUN_SERVICE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_KIBO_RING_ASSET_ALL_LOAD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.KIBO_RING_ASSET_ALL_LOAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AdjustMonsterToGround(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.AdjustMonsterToGround);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_WaitTillGroundReady(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.WaitTillGroundReady);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_FindSuggestGround(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.FindSuggestGround);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AutoCloseAOI(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.AutoCloseAOI);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_BATTLE_ATTR_STORE_OPT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.BATTLE_ATTR_STORE_OPT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_USE_SKILL_MODE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.USE_SKILL_MODE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_USE_DYNAMIC_ITEM_RENDERER(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.USE_DYNAMIC_ITEM_RENDERER);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInitEntityAsync(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isInitEntityAsync);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_INSTANTIATEASYNC(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_INSTANTIATEASYNC);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_LOADALLCLIP(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_LOADALLCLIP);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_MODUPDATE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_MODUPDATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_WORLDITEMSILENCE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_WORLDITEMSILENCE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_DYNAMICFRAMESUPDATEBATCH(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_DYNAMICFRAMESUPDATEBATCH);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_EFFECTPRIORITYBLOCK(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_EFFECTPRIORITYBLOCK);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DEBUG_AllSkillCDMultiValue(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.DEBUG_AllSkillCDMultiValue);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_ManualCrash(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_ManualCrash);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_DETAIL_PROFILER(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_DETAIL_PROFILER);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_KIBO_SIMPLE_TERRAIN(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_KIBO_SIMPLE_TERRAIN);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DEBUG_KiboDuelOptimizationMask(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.DEBUG_KiboDuelOptimizationMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_BLOCKEFFECTGET(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_BLOCKEFFECTGET);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_BLOCKBUFFEFFECT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_BLOCKBUFFEFFECT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_BLOCKHITEFFECT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_BLOCKHITEFFECT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_BLOCKWORLDITEM(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_BLOCKWORLDITEM);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_LogicUpdateBreakByEntity(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_LogicUpdateBreakByEntity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_MAINCONTROL_BLOCKEFFECT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_MAINCONTROL_BLOCKEFFECT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_PET_BLOCKEFFECT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_PET_BLOCKEFFECT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_OPTPERCENT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, Macro.EFFECT_OPTPERCENT);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_LOW_STATE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_LOW_STATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_MID_STATE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_MID_STATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_HIGH_STATE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_HIGH_STATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_PREF_STATE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_PREF_STATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_USE_NEW_EFFECTMANAGER(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.USE_NEW_EFFECTMANAGER);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_debugCancleEntityList(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Macro.debugCancleEntityList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_debugCancleMarkList(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Macro.debugCancleMarkList);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_BloackBattleUIMask(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.OPEN_BloackBattleUIMask);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_languageAbbrev(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, Macro.languageAbbrev);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_log(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.log);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeScale(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.timeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_drawPath(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.drawPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsRePlay(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsRePlay);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsRecordFrameData(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsRecordFrameData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsBattleSimulator(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsBattleSimulator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsKiboDuelSimulator(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsKiboDuelSimulator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsKiboRingSimulator(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsKiboRingSimulator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsSkipCreatePlayer(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsSkipCreatePlayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsAirTravel(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsAirTravel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsProfilerMode(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IsProfilerMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OpenMemoryCheck(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OpenMemoryCheck);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isDebugFindPoint(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isDebugFindPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isDebugMode(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isDebugMode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useDebugCMD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.useDebugCMD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useNewEnterBattle(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.useNewEnterBattle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isTeamBattle(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isTeamBattle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_showPlayerDamageText(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.showPlayerDamageText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_showSoliderDamageText(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.showSoliderDamageText);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isFormationObjectActive(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isFormationObjectActive);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_AICastSkillType(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.AICastSkillType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_GameControlType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, Macro.GameControlType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAutoTestBattle(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isAutoTestBattle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isCollectCount(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isCollectCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_numWorkers(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.numWorkers);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_funcIndex(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushint64(L, Macro.funcIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_funcIndex1(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.funcIndex1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isMonoCecil(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.isMonoCecil);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useAvatarHero(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.useAvatarHero);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_behaviorTreeDebug(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.behaviorTreeDebug);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_displayCollisionCheckBox(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.displayCollisionCheckBox);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_displayBulletMovePath(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.displayBulletMovePath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_open_bullet_debug_info(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.open_bullet_debug_info);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_displayServerSkillTarget(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.displayServerSkillTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gmOpenForbidFlyArea(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.gmOpenForbidFlyArea);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineBehaivorSoft(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.timelineBehaivorSoft);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineBehaivorToArray(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.timelineBehaivorToArray);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fxLayer(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.fxLayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timeLineLayer(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.timeLineLayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_hiddenLayer(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.hiddenLayer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountFlyWaterEffect(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, Macro.mountFlyWaterEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountFlyWaterCamEffect(IntPtr L)
	{
		try
		{
			Lua.lua_pushstring(L, Macro.mountFlyWaterCamEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PET_COMBOBREAK_THRESHOLD_FORMULA(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, Macro.PET_COMBOBREAK_THRESHOLD_FORMULA);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SkillEditorLoadAsset(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.SkillEditorLoadAsset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_SkillEditorSaveAsset(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.SkillEditorSaveAsset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_openRVO(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.openRVO);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_openAIControlMove(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.openAIControlMove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IgnoreMountSatiety(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.IgnoreMountSatiety);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_NPC_OPTIMIZATION(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_NPC_OPTIMIZATION);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_KIBOLEITAI_PRELOAD_TEST(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_KIBOLEITAI_PRELOAD_TEST);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_SKILL_MOVE_OPTIMIZATION(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_SKILL_MOVE_OPTIMIZATION);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_BAKE_EFFECT_BONE_OFFEST(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_BAKE_EFFECT_BONE_OFFEST);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LastPostRemoveEntityWithEntityId(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.LastPostRemoveEntityWithEntityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_PERLOAD_BREAK_RECORD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.PERLOAD_BREAK_RECORD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_OBSTACLECROSSING(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_OBSTACLECROSSING);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ENTITY_SYSTEM_FORCE_OPT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, value: false);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_FORCE_SIMULATE_OPTIMIZATION(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_FORCE_SIMULATE_OPTIMIZATION);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_EFFECT_FORCE_SIMULATE_SKIP_FRAMES(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.EFFECT_FORCE_SIMULATE_SKIP_FRAMES);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OPEN_OBSTACLECROSSING_SYNC(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.OPEN_OBSTACLECROSSING_SYNC);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HEAD_MONO_OPT(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro._OPEN_MANUALUPDATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HEAD_MONO_OPT_UseManualUpdateLod(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro._OPEN_MANUALUPDATE_Lod);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_LOGIC_MAX_FRAMERATE(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, Macro.LOGIC_MAX_FRAMERATE);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_MONSTER_SKILL_BATTLE_PRELOAD(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.MONSTER_SKILL_BATTLE_PRELOAD);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ENTITY_WAIT_ANIMATION_LOADED(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.ENTITY_WAIT_ANIMATION_LOADED);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_DRAW_COLLIDER_TRIGGER(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, Macro.DRAW_COLLIDER_TRIGGER);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_forceSyncLoadAssetMask(IntPtr L)
	{
		try
		{
			Macro.forceSyncLoadAssetMask = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_ENTITY_PROFILER_MARKER(IntPtr L)
	{
		try
		{
			Macro.OPEN_ENTITY_PROFILER_MARKER = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_ModEntity(IntPtr L)
	{
		try
		{
			Macro.OPEN_ModEntity = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isPause(IntPtr L)
	{
		try
		{
			Macro.isPause = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ENABLE_PLAYABLE_ANIMATOR(IntPtr L)
	{
		try
		{
			Macro.ENABLE_PLAYABLE_ANIMATOR = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BATTLE_FSM_MULTITHREAD_ENABLED(IntPtr L)
	{
		try
		{
			Macro.BATTLE_FSM_MULTITHREAD_ENABLED = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BATTLE_ANIMATOR_MULTITHREAD_ENABLED(IntPtr L)
	{
		try
		{
			Macro.BATTLE_ANIMATOR_MULTITHREAD_ENABLED = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BATTLE_GLOBAL_AI_ENABLED(IntPtr L)
	{
		try
		{
			Macro.BATTLE_GLOBAL_AI_ENABLED = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BATTLE_GLOBAL_PARTICLE_ENABLED(IntPtr L)
	{
		try
		{
			Macro.BATTLE_GLOBAL_PARTICLE_ENABLED = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_OLD_HEIGHT_MAP_MODE(IntPtr L)
	{
		try
		{
			Macro.OPEN_OLD_HEIGHT_MAP_MODE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_ENTITY_FRAMES_LOAD(IntPtr L)
	{
		try
		{
			Macro.OPEN_ENTITY_FRAMES_LOAD = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING(IntPtr L)
	{
		try
		{
			Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE(IntPtr L)
	{
		try
		{
			Macro.MULIT_BATTLE_DISIBLE_OTHER_PLAYER_EFFECT_SETTING_MOBILE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_WAIT_EFFECT_LOAD_CREATEENTITY(IntPtr L)
	{
		try
		{
			Macro.OPEN_WAIT_EFFECT_LOAD_CREATEENTITY = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_CREATE_EFFECT_PRE_INSTANCE(IntPtr L)
	{
		try
		{
			Macro.OPEN_CREATE_EFFECT_PRE_INSTANCE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_ASYNC_INSTANTIATE(IntPtr L)
	{
		try
		{
			Macro.EFFECT_ASYNC_INSTANTIATE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_USE_NAV_MOVE_FOR_NPC(IntPtr L)
	{
		try
		{
			Macro.USE_NAV_MOVE_FOR_NPC = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_FAST_GROUND_FOR_NPC(IntPtr L)
	{
		try
		{
			Macro.FAST_GROUND_FOR_NPC = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SUB_OBJ_TEST(IntPtr L)
	{
		try
		{
			Macro.SUB_OBJ_TEST = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_FORBID_PLAYER_INPUT(IntPtr L)
	{
		try
		{
			Macro.FORBID_PLAYER_INPUT = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE(IntPtr L)
	{
		try
		{
			Macro.CLEAR_UN_MAKEUSE_EFFECT_POOL_HANDLE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_ASYNC_LOAD_CLIP(IntPtr L)
	{
		try
		{
			Macro.OPEN_ASYNC_LOAD_CLIP = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_LOADINGSCENE_SYNC_LOAD(IntPtr L)
	{
		try
		{
			Macro.OPEN_LOADINGSCENE_SYNC_LOAD = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLoadingSceneBlockFrames(IntPtr L)
	{
		try
		{
			Macro.isLoadingSceneBlockFrames = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isLoadingSceneClearPool(IntPtr L)
	{
		try
		{
			Macro.isLoadingSceneClearPool = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ASYNC_LOAD_TIMELINE(IntPtr L)
	{
		try
		{
			Macro.ASYNC_LOAD_TIMELINE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ASYNC_INST_TIMELINE(IntPtr L)
	{
		try
		{
			Macro.ASYNC_INST_TIMELINE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_KIBO_VERSUS_AI_RUN_SERVICE(IntPtr L)
	{
		try
		{
			Macro.KIBO_VERSUS_AI_RUN_SERVICE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_KIBO_RING_ASSET_ALL_LOAD(IntPtr L)
	{
		try
		{
			Macro.KIBO_RING_ASSET_ALL_LOAD = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AdjustMonsterToGround(IntPtr L)
	{
		try
		{
			Macro.AdjustMonsterToGround = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_WaitTillGroundReady(IntPtr L)
	{
		try
		{
			Macro.WaitTillGroundReady = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_FindSuggestGround(IntPtr L)
	{
		try
		{
			Macro.FindSuggestGround = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AutoCloseAOI(IntPtr L)
	{
		try
		{
			Macro.AutoCloseAOI = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_BATTLE_ATTR_STORE_OPT(IntPtr L)
	{
		try
		{
			Macro.BATTLE_ATTR_STORE_OPT = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_USE_SKILL_MODE(IntPtr L)
	{
		try
		{
			Macro.USE_SKILL_MODE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_USE_DYNAMIC_ITEM_RENDERER(IntPtr L)
	{
		try
		{
			Macro.USE_DYNAMIC_ITEM_RENDERER = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isInitEntityAsync(IntPtr L)
	{
		try
		{
			Macro.isInitEntityAsync = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_INSTANTIATEASYNC(IntPtr L)
	{
		try
		{
			Macro.OPEN_INSTANTIATEASYNC = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_LOADALLCLIP(IntPtr L)
	{
		try
		{
			Macro.OPEN_LOADALLCLIP = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_MODUPDATE(IntPtr L)
	{
		try
		{
			Macro.OPEN_MODUPDATE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_WORLDITEMSILENCE(IntPtr L)
	{
		try
		{
			Macro.OPEN_WORLDITEMSILENCE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_DYNAMICFRAMESUPDATEBATCH(IntPtr L)
	{
		try
		{
			Macro.OPEN_DYNAMICFRAMESUPDATEBATCH = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_EFFECTPRIORITYBLOCK(IntPtr L)
	{
		try
		{
			Macro.OPEN_EFFECTPRIORITYBLOCK = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DEBUG_AllSkillCDMultiValue(IntPtr L)
	{
		try
		{
			Macro.DEBUG_AllSkillCDMultiValue = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_ManualCrash(IntPtr L)
	{
		try
		{
			Macro.OPEN_ManualCrash = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_DETAIL_PROFILER(IntPtr L)
	{
		try
		{
			Macro.OPEN_DETAIL_PROFILER = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_KIBO_SIMPLE_TERRAIN(IntPtr L)
	{
		try
		{
			Macro.OPEN_KIBO_SIMPLE_TERRAIN = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DEBUG_KiboDuelOptimizationMask(IntPtr L)
	{
		try
		{
			Macro.DEBUG_KiboDuelOptimizationMask = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_BLOCKEFFECTGET(IntPtr L)
	{
		try
		{
			Macro.OPEN_BLOCKEFFECTGET = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_BLOCKBUFFEFFECT(IntPtr L)
	{
		try
		{
			Macro.OPEN_BLOCKBUFFEFFECT = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_BLOCKHITEFFECT(IntPtr L)
	{
		try
		{
			Macro.OPEN_BLOCKHITEFFECT = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_BLOCKWORLDITEM(IntPtr L)
	{
		try
		{
			Macro.OPEN_BLOCKWORLDITEM = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_LogicUpdateBreakByEntity(IntPtr L)
	{
		try
		{
			Macro.OPEN_LogicUpdateBreakByEntity = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_MAINCONTROL_BLOCKEFFECT(IntPtr L)
	{
		try
		{
			Macro.OPEN_MAINCONTROL_BLOCKEFFECT = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_PET_BLOCKEFFECT(IntPtr L)
	{
		try
		{
			Macro.OPEN_PET_BLOCKEFFECT = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_OPTPERCENT(IntPtr L)
	{
		try
		{
			Macro.EFFECT_OPTPERCENT = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_LOW_STATE(IntPtr L)
	{
		try
		{
			Macro.EFFECT_LOW_STATE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_MID_STATE(IntPtr L)
	{
		try
		{
			Macro.EFFECT_MID_STATE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_HIGH_STATE(IntPtr L)
	{
		try
		{
			Macro.EFFECT_HIGH_STATE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_PREF_STATE(IntPtr L)
	{
		try
		{
			Macro.EFFECT_PREF_STATE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_USE_NEW_EFFECTMANAGER(IntPtr L)
	{
		try
		{
			Macro.USE_NEW_EFFECTMANAGER = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_debugCancleEntityList(IntPtr L)
	{
		try
		{
			Macro.debugCancleEntityList = (List<Vector3Int>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<Vector3Int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_debugCancleMarkList(IntPtr L)
	{
		try
		{
			Macro.debugCancleMarkList = (List<Macro.CancleMarkData>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(List<Macro.CancleMarkData>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_BloackBattleUIMask(IntPtr L)
	{
		try
		{
			Macro.OPEN_BloackBattleUIMask = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_languageAbbrev(IntPtr L)
	{
		try
		{
			Macro.languageAbbrev = Lua.lua_tostring(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_log(IntPtr L)
	{
		try
		{
			Macro.log = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timeScale(IntPtr L)
	{
		try
		{
			Macro.timeScale = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_drawPath(IntPtr L)
	{
		try
		{
			Macro.drawPath = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsRePlay(IntPtr L)
	{
		try
		{
			Macro.IsRePlay = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsRecordFrameData(IntPtr L)
	{
		try
		{
			Macro.IsRecordFrameData = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsBattleSimulator(IntPtr L)
	{
		try
		{
			Macro.IsBattleSimulator = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsKiboDuelSimulator(IntPtr L)
	{
		try
		{
			Macro.IsKiboDuelSimulator = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsKiboRingSimulator(IntPtr L)
	{
		try
		{
			Macro.IsKiboRingSimulator = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsSkipCreatePlayer(IntPtr L)
	{
		try
		{
			Macro.IsSkipCreatePlayer = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsAirTravel(IntPtr L)
	{
		try
		{
			Macro.IsAirTravel = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IsProfilerMode(IntPtr L)
	{
		try
		{
			Macro.IsProfilerMode = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OpenMemoryCheck(IntPtr L)
	{
		try
		{
			Macro.OpenMemoryCheck = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isDebugFindPoint(IntPtr L)
	{
		try
		{
			Macro.isDebugFindPoint = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isDebugMode(IntPtr L)
	{
		try
		{
			Macro.isDebugMode = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useDebugCMD(IntPtr L)
	{
		try
		{
			Macro.useDebugCMD = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useNewEnterBattle(IntPtr L)
	{
		try
		{
			Macro.useNewEnterBattle = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isTeamBattle(IntPtr L)
	{
		try
		{
			Macro.isTeamBattle = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_showPlayerDamageText(IntPtr L)
	{
		try
		{
			Macro.showPlayerDamageText = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_showSoliderDamageText(IntPtr L)
	{
		try
		{
			Macro.showSoliderDamageText = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isFormationObjectActive(IntPtr L)
	{
		try
		{
			Macro.isFormationObjectActive = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_AICastSkillType(IntPtr L)
	{
		try
		{
			Macro.AICastSkillType = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_GameControlType(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out EGameControlType v);
			Macro.GameControlType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isAutoTestBattle(IntPtr L)
	{
		try
		{
			Macro.isAutoTestBattle = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isCollectCount(IntPtr L)
	{
		try
		{
			Macro.isCollectCount = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_numWorkers(IntPtr L)
	{
		try
		{
			Macro.numWorkers = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_funcIndex(IntPtr L)
	{
		try
		{
			Macro.funcIndex = LuaRef.lua_toint64(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_funcIndex1(IntPtr L)
	{
		try
		{
			Macro.funcIndex1 = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isMonoCecil(IntPtr L)
	{
		try
		{
			Macro.isMonoCecil = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useAvatarHero(IntPtr L)
	{
		try
		{
			Macro.useAvatarHero = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_behaviorTreeDebug(IntPtr L)
	{
		try
		{
			Macro.behaviorTreeDebug = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_displayCollisionCheckBox(IntPtr L)
	{
		try
		{
			Macro.displayCollisionCheckBox = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_displayBulletMovePath(IntPtr L)
	{
		try
		{
			Macro.displayBulletMovePath = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_open_bullet_debug_info(IntPtr L)
	{
		try
		{
			Macro.open_bullet_debug_info = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_displayServerSkillTarget(IntPtr L)
	{
		try
		{
			Macro.displayServerSkillTarget = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_gmOpenForbidFlyArea(IntPtr L)
	{
		try
		{
			Macro.gmOpenForbidFlyArea = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineBehaivorSoft(IntPtr L)
	{
		try
		{
			Macro.timelineBehaivorSoft = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineBehaivorToArray(IntPtr L)
	{
		try
		{
			Macro.timelineBehaivorToArray = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_fxLayer(IntPtr L)
	{
		try
		{
			Macro.fxLayer = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timeLineLayer(IntPtr L)
	{
		try
		{
			Macro.timeLineLayer = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_hiddenLayer(IntPtr L)
	{
		try
		{
			Macro.hiddenLayer = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountFlyWaterEffect(IntPtr L)
	{
		try
		{
			Macro.mountFlyWaterEffect = Lua.lua_tostring(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountFlyWaterCamEffect(IntPtr L)
	{
		try
		{
			Macro.mountFlyWaterCamEffect = Lua.lua_tostring(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_PET_COMBOBREAK_THRESHOLD_FORMULA(IntPtr L)
	{
		try
		{
			Macro.PET_COMBOBREAK_THRESHOLD_FORMULA = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SkillEditorLoadAsset(IntPtr L)
	{
		try
		{
			Macro.SkillEditorLoadAsset = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_SkillEditorSaveAsset(IntPtr L)
	{
		try
		{
			Macro.SkillEditorSaveAsset = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_openRVO(IntPtr L)
	{
		try
		{
			Macro.openRVO = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_openAIControlMove(IntPtr L)
	{
		try
		{
			Macro.openAIControlMove = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IgnoreMountSatiety(IntPtr L)
	{
		try
		{
			Macro.IgnoreMountSatiety = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_NPC_OPTIMIZATION(IntPtr L)
	{
		try
		{
			Macro.OPEN_NPC_OPTIMIZATION = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_KIBOLEITAI_PRELOAD_TEST(IntPtr L)
	{
		try
		{
			Macro.OPEN_KIBOLEITAI_PRELOAD_TEST = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_SKILL_MOVE_OPTIMIZATION(IntPtr L)
	{
		try
		{
			Macro.OPEN_SKILL_MOVE_OPTIMIZATION = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_BAKE_EFFECT_BONE_OFFEST(IntPtr L)
	{
		try
		{
			Macro.OPEN_BAKE_EFFECT_BONE_OFFEST = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LastPostRemoveEntityWithEntityId(IntPtr L)
	{
		try
		{
			Macro.LastPostRemoveEntityWithEntityId = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_PERLOAD_BREAK_RECORD(IntPtr L)
	{
		try
		{
			Macro.PERLOAD_BREAK_RECORD = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_OBSTACLECROSSING(IntPtr L)
	{
		try
		{
			Macro.OPEN_OBSTACLECROSSING = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ENTITY_SYSTEM_FORCE_OPT(IntPtr L)
	{
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_FORCE_SIMULATE_OPTIMIZATION(IntPtr L)
	{
		try
		{
			Macro.EFFECT_FORCE_SIMULATE_OPTIMIZATION = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_EFFECT_FORCE_SIMULATE_SKIP_FRAMES(IntPtr L)
	{
		try
		{
			Macro.EFFECT_FORCE_SIMULATE_SKIP_FRAMES = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OPEN_OBSTACLECROSSING_SYNC(IntPtr L)
	{
		try
		{
			Macro.OPEN_OBSTACLECROSSING_SYNC = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HEAD_MONO_OPT(IntPtr L)
	{
		try
		{
			Macro._OPEN_MANUALUPDATE = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_HEAD_MONO_OPT_UseManualUpdateLod(IntPtr L)
	{
		try
		{
			Macro._OPEN_MANUALUPDATE_Lod = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_LOGIC_MAX_FRAMERATE(IntPtr L)
	{
		try
		{
			Macro.LOGIC_MAX_FRAMERATE = (float)LuaRef.lua_tonumber(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_MONSTER_SKILL_BATTLE_PRELOAD(IntPtr L)
	{
		try
		{
			Macro.MONSTER_SKILL_BATTLE_PRELOAD = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ENTITY_WAIT_ANIMATION_LOADED(IntPtr L)
	{
		try
		{
			Macro.ENTITY_WAIT_ANIMATION_LOADED = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_DRAW_COLLIDER_TRIGGER(IntPtr L)
	{
		try
		{
			Macro.DRAW_COLLIDER_TRIGGER = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
