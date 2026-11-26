using System;
using System.Collections.Generic;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldBaseDataWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(BaseData);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 67, 97, 35);
		Utils.RegisterFunc(L, -3, "GetPosition", _m_GetPosition);
		Utils.RegisterFunc(L, -3, "GetRotation", _m_GetRotation);
		Utils.RegisterFunc(L, -3, "SetActive", _m_SetActive);
		Utils.RegisterFunc(L, -3, "SetControllerHash", _m_SetControllerHash);
		Utils.RegisterFunc(L, -3, "OnEnableUpdateFrame", _m_OnEnableUpdateFrame);
		Utils.RegisterFunc(L, -3, "OnDisableUpdateFrame", _m_OnDisableUpdateFrame);
		Utils.RegisterFunc(L, -3, "Init", _m_Init);
		Utils.RegisterFunc(L, -3, "SetEnable", _m_SetEnable);
		Utils.RegisterFunc(L, -3, "SetPaused", _m_SetPaused);
		Utils.RegisterFunc(L, -3, "SetTransform", _m_SetTransform);
		Utils.RegisterFunc(L, -3, "SetRvoId", _m_SetRvoId);
		Utils.RegisterFunc(L, -3, "SetIsOpenORCA", _m_SetIsOpenORCA);
		Utils.RegisterFunc(L, -3, "SetEntityCategoryType", _m_SetEntityCategoryType);
		Utils.RegisterFunc(L, -3, "SetLevel", _m_SetLevel);
		Utils.RegisterFunc(L, -3, "SetConfigModelId", _m_SetConfigModelId);
		Utils.RegisterFunc(L, -3, "SetCurrentModelId", _m_SetCurrentModelId);
		Utils.RegisterFunc(L, -3, "SetCanBeCollisionChecked", _m_SetCanBeCollisionChecked);
		Utils.RegisterFunc(L, -3, "SetPosition", _m_SetPosition);
		Utils.RegisterFunc(L, -3, "SetBornPos", _m_SetBornPos);
		Utils.RegisterFunc(L, -3, "SetBornRot", _m_SetBornRot);
		Utils.RegisterFunc(L, -3, "SetBattlefieldBornPosition", _m_SetBattlefieldBornPosition);
		Utils.RegisterFunc(L, -3, "SetBattlefieldBornForward", _m_SetBattlefieldBornForward);
		Utils.RegisterFunc(L, -3, "SetLocalPosition", _m_SetLocalPosition);
		Utils.RegisterFunc(L, -3, "SetRotation", _m_SetRotation);
		Utils.RegisterFunc(L, -3, "SetLocalScale", _m_SetLocalScale);
		Utils.RegisterFunc(L, -3, "SetAnimator", _m_SetAnimator);
		Utils.RegisterFunc(L, -3, "SetAnimatorSpeed", _m_SetAnimatorSpeed);
		Utils.RegisterFunc(L, -3, "SetBehaviorTreeID", _m_SetBehaviorTreeID);
		Utils.RegisterFunc(L, -3, "SetIsAlertLockTarget", _m_SetIsAlertLockTarget);
		Utils.RegisterFunc(L, -3, "SetLockTargetResetTime", _m_SetLockTargetResetTime);
		Utils.RegisterFunc(L, -3, "SetCorpseTime", _m_SetCorpseTime);
		Utils.RegisterFunc(L, -3, "SetFinalKilled", _m_SetFinalKilled);
		Utils.RegisterFunc(L, -3, "SetConfigId", _m_SetConfigId);
		Utils.RegisterFunc(L, -3, "SetConfigName", _m_SetConfigName);
		Utils.RegisterFunc(L, -3, "SetEntityType", _m_SetEntityType);
		Utils.RegisterFunc(L, -3, "SetEntityId", _m_SetEntityId);
		Utils.RegisterFunc(L, -3, "SetCampType", _m_SetCampType);
		Utils.RegisterFunc(L, -3, "SetInWitchTimeArea", _m_SetInWitchTimeArea);
		Utils.RegisterFunc(L, -3, "SetWitchTimeAreaFrom", _m_SetWitchTimeAreaFrom);
		Utils.RegisterFunc(L, -3, "RemoveWitchTimeAreaFrom", _m_RemoveWitchTimeAreaFrom);
		Utils.RegisterFunc(L, -3, "GetWitchTimeAreaFrom", _m_GetWitchTimeAreaFrom);
		Utils.RegisterFunc(L, -3, "SetWitchTimeLeftTime", _m_SetWitchTimeLeftTime);
		Utils.RegisterFunc(L, -3, "SetPierce", _m_SetPierce);
		Utils.RegisterFunc(L, -3, "SetCollisionType", _m_SetCollisionType);
		Utils.RegisterFunc(L, -3, "CheckMask", _m_CheckMask);
		Utils.RegisterFunc(L, -3, "SetLockTarget", _m_SetLockTarget);
		Utils.RegisterFunc(L, -3, "SetPlayerId", _m_SetPlayerId);
		Utils.RegisterFunc(L, -3, "SetTauntTarget", _m_SetTauntTarget);
		Utils.RegisterFunc(L, -3, "SetLockPosition", _m_SetLockPosition);
		Utils.RegisterFunc(L, -3, "SetJointStrikeSkillLockPosition", _m_SetJointStrikeSkillLockPosition);
		Utils.RegisterFunc(L, -3, "StoreEffect", _m_StoreEffect);
		Utils.RegisterFunc(L, -3, "SetStateType", _m_SetStateType);
		Utils.RegisterFunc(L, -3, "SetAnimationTime", _m_SetAnimationTime);
		Utils.RegisterFunc(L, -3, "SetFreezeFrameCount", _m_SetFreezeFrameCount);
		Utils.RegisterFunc(L, -3, "SetAiPath", _m_SetAiPath);
		Utils.RegisterFunc(L, -3, "SetForceAiPath", _m_SetForceAiPath);
		Utils.RegisterFunc(L, -3, "SetBattleId", _m_SetBattleId);
		Utils.RegisterFunc(L, -3, "GetBattle", _m_GetBattle);
		Utils.RegisterFunc(L, -3, "SetCrossFadeName", _m_SetCrossFadeName);
		Utils.RegisterFunc(L, -3, "SetVelocity", _m_SetVelocity);
		Utils.RegisterFunc(L, -3, "SetSelfTimeScale", _m_SetSelfTimeScale);
		Utils.RegisterFunc(L, -3, "SetIgnoreSelfTimeScale", _m_SetIgnoreSelfTimeScale);
		Utils.RegisterFunc(L, -3, "GetRangeEntitys", _m_GetRangeEntitys);
		Utils.RegisterFunc(L, -3, "GetRangeEntityIdsCustom", _m_GetRangeEntityIdsCustom);
		Utils.RegisterFunc(L, -3, "GetRangeEntitySpawnerIdsCustom", _m_GetRangeEntitySpawnerIdsCustom);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "OnReborn", _m_OnReborn);
		Utils.RegisterFunc(L, -2, "transform", _g_get_transform);
		Utils.RegisterFunc(L, -2, "isWaitDelete", _g_get_isWaitDelete);
		Utils.RegisterFunc(L, -2, "lockTarget", _g_get_lockTarget);
		Utils.RegisterFunc(L, -2, "tauntTarget", _g_get_tauntTarget);
		Utils.RegisterFunc(L, -2, "lookAtLockTarget", _g_get_lookAtLockTarget);
		Utils.RegisterFunc(L, -2, "isAlertLockTarget", _g_get_isAlertLockTarget);
		Utils.RegisterFunc(L, -2, "rvoId", _g_get_rvoId);
		Utils.RegisterFunc(L, -2, "IsOpenORCA", _g_get_IsOpenORCA);
		Utils.RegisterFunc(L, -2, "bornPos", _g_get_bornPos);
		Utils.RegisterFunc(L, -2, "bornRot", _g_get_bornRot);
		Utils.RegisterFunc(L, -2, "battlefieldBornPosition", _g_get_battlefieldBornPosition);
		Utils.RegisterFunc(L, -2, "battlefieldBornForward", _g_get_battlefieldBornForward);
		Utils.RegisterFunc(L, -2, "CanBeCollisionChecked", _g_get_CanBeCollisionChecked);
		Utils.RegisterFunc(L, -2, "entityCategoryType", _g_get_entityCategoryType);
		Utils.RegisterFunc(L, -2, "lockTargetResetTime", _g_get_lockTargetResetTime);
		Utils.RegisterFunc(L, -2, "lockPosition", _g_get_lockPosition);
		Utils.RegisterFunc(L, -2, "jointStrikeSkillLockPosition", _g_get_jointStrikeSkillLockPosition);
		Utils.RegisterFunc(L, -2, "battleId", _g_get_battleId);
		Utils.RegisterFunc(L, -2, "playerId", _g_get_playerId);
		Utils.RegisterFunc(L, -2, "entityId", _g_get_entityId);
		Utils.RegisterFunc(L, -2, "campType", _g_get_campType);
		Utils.RegisterFunc(L, -2, "pierceCounter", _g_get_pierceCounter);
		Utils.RegisterFunc(L, -2, "collisionType", _g_get_collisionType);
		Utils.RegisterFunc(L, -2, "entityType", _g_get_entityType);
		Utils.RegisterFunc(L, -2, "dataType", _g_get_dataType);
		Utils.RegisterFunc(L, -2, "configId", _g_get_configId);
		Utils.RegisterFunc(L, -2, "configName", _g_get_configName);
		Utils.RegisterFunc(L, -2, "freezeFrame", _g_get_freezeFrame);
		Utils.RegisterFunc(L, -2, "freezeWithStopEffect", _g_get_freezeWithStopEffect);
		Utils.RegisterFunc(L, -2, "freezeWithStopHitEffect", _g_get_freezeWithStopHitEffect);
		Utils.RegisterFunc(L, -2, "freeHitRotateType", _g_get_freeHitRotateType);
		Utils.RegisterFunc(L, -2, "currentFreezeFrameCount", _g_get_currentFreezeFrameCount);
		Utils.RegisterFunc(L, -2, "frameInterpolateCount", _g_get_frameInterpolateCount);
		Utils.RegisterFunc(L, -2, "currentAnimationType", _g_get_currentAnimationType);
		Utils.RegisterFunc(L, -2, "IsInWitchTimeArea", _g_get_IsInWitchTimeArea);
		Utils.RegisterFunc(L, -2, "InWitchTime", _g_get_InWitchTime);
		Utils.RegisterFunc(L, -2, "witchTimeLeftTime", _g_get_witchTimeLeftTime);
		Utils.RegisterFunc(L, -2, "animationRedirection", _g_get_animationRedirection);
		Utils.RegisterFunc(L, -2, "collisionProperty", _g_get_collisionProperty);
		Utils.RegisterFunc(L, -2, "m_stateMachineType", _g_get_m_stateMachineType);
		Utils.RegisterFunc(L, -2, "behaviorTreeID", _g_get_behaviorTreeID);
		Utils.RegisterFunc(L, -2, "aiPath", _g_get_aiPath);
		Utils.RegisterFunc(L, -2, "forceAiPath", _g_get_forceAiPath);
		Utils.RegisterFunc(L, -2, "corpseTime", _g_get_corpseTime);
		Utils.RegisterFunc(L, -2, "finalKilled", _g_get_finalKilled);
		Utils.RegisterFunc(L, -2, "animator", _g_get_animator);
		Utils.RegisterFunc(L, -2, "controllerHash", _g_get_controllerHash);
		Utils.RegisterFunc(L, -2, "isAvatarController", _g_get_isAvatarController);
		Utils.RegisterFunc(L, -2, "gameplayTagContainer", _g_get_gameplayTagContainer);
		Utils.RegisterFunc(L, -2, "configModelId", _g_get_configModelId);
		Utils.RegisterFunc(L, -2, "currentModelId", _g_get_currentModelId);
		Utils.RegisterFunc(L, -2, "active", _g_get_active);
		Utils.RegisterFunc(L, -2, "level", _g_get_level);
		Utils.RegisterFunc(L, -2, "isPaused", _g_get_isPaused);
		Utils.RegisterFunc(L, -2, "selfTimeScale", _g_get_selfTimeScale);
		Utils.RegisterFunc(L, -2, "lastUpdateFrameFrameCount_begin", _g_get_lastUpdateFrameFrameCount_begin);
		Utils.RegisterFunc(L, -2, "lastUpdateFrameFrameCount_end", _g_get_lastUpdateFrameFrameCount_end);
		Utils.RegisterFunc(L, -2, "lastUpdateFrameGlobalTime", _g_get_lastUpdateFrameGlobalTime);
		Utils.RegisterFunc(L, -2, "lastLastUpdateFrameGlobalTime", _g_get_lastLastUpdateFrameGlobalTime);
		Utils.RegisterFunc(L, -2, "aveUpdateFrameDeltaTime", _g_get_aveUpdateFrameDeltaTime);
		Utils.RegisterFunc(L, -2, "globalTime", _g_get_globalTime);
		Utils.RegisterFunc(L, -2, "deltaGlobalTimeFrame", _g_get_deltaGlobalTimeFrame);
		Utils.RegisterFunc(L, -2, "timeScale", _g_get_timeScale);
		Utils.RegisterFunc(L, -2, "deltaTimeFrame", _g_get_deltaTimeFrame);
		Utils.RegisterFunc(L, -2, "flashTimeFrame", _g_get_flashTimeFrame);
		Utils.RegisterFunc(L, -2, "deltaTimeOneFrame", _g_get_deltaTimeOneFrame);
		Utils.RegisterFunc(L, -2, "deltaTime", _g_get_deltaTime);
		Utils.RegisterFunc(L, -2, "isIgnoreGlobalTimeScale", _g_get_isIgnoreGlobalTimeScale);
		Utils.RegisterFunc(L, -2, "isIgnoreSelfTimeScale", _g_get_isIgnoreSelfTimeScale);
		Utils.RegisterFunc(L, -2, "enable", _g_get_enable);
		Utils.RegisterFunc(L, -2, "relatedWorldNode", _g_get_relatedWorldNode);
		Utils.RegisterFunc(L, -2, "objIndex", _g_get_objIndex);
		Utils.RegisterFunc(L, -2, "version", _g_get_version);
		Utils.RegisterFunc(L, -2, "freezeFrameCountChangeHandler", _g_get_freezeFrameCountChangeHandler);
		Utils.RegisterFunc(L, -2, "freezeFrameStateChangeHandler", _g_get_freezeFrameStateChangeHandler);
		Utils.RegisterFunc(L, -2, "effectStoreHandler", _g_get_effectStoreHandler);
		Utils.RegisterFunc(L, -2, "moveHandler", _g_get_moveHandler);
		Utils.RegisterFunc(L, -2, "rotateHandler", _g_get_rotateHandler);
		Utils.RegisterFunc(L, -2, "calculateMoveHandler", _g_get_calculateMoveHandler);
		Utils.RegisterFunc(L, -2, "calculateRotateHandler", _g_get_calculateRotateHandler);
		Utils.RegisterFunc(L, -2, "crossFadeHandler", _g_get_crossFadeHandler);
		Utils.RegisterFunc(L, -2, "setBlendTreeHandle", _g_get_setBlendTreeHandle);
		Utils.RegisterFunc(L, -2, "setVelocityHandle", _g_get_setVelocityHandle);
		Utils.RegisterFunc(L, -2, "setLockTargetHandle", _g_get_setLockTargetHandle);
		Utils.RegisterFunc(L, -2, "setAnimationTimeHandle", _g_get_setAnimationTimeHandle);
		Utils.RegisterFunc(L, -2, "setRadialBlurHandle", _g_get_setRadialBlurHandle);
		Utils.RegisterFunc(L, -2, "onAddElement", _g_get_onAddElement);
		Utils.RegisterFunc(L, -2, "onRemoveElement", _g_get_onRemoveElement);
		Utils.RegisterFunc(L, -2, "onTriggerStackElement", _g_get_onTriggerStackElement);
		Utils.RegisterFunc(L, -2, "OnTimeScaleChanged", _g_get_OnTimeScaleChanged);
		Utils.RegisterFunc(L, -2, "modelShakeHandle", _g_get_modelShakeHandle);
		Utils.RegisterFunc(L, -2, "rangeEntitysData", _g_get_rangeEntitysData);
		Utils.RegisterFunc(L, -1, "isWaitDelete", _s_set_isWaitDelete);
		Utils.RegisterFunc(L, -1, "lookAtLockTarget", _s_set_lookAtLockTarget);
		Utils.RegisterFunc(L, -1, "rvoId", _s_set_rvoId);
		Utils.RegisterFunc(L, -1, "controllerHash", _s_set_controllerHash);
		Utils.RegisterFunc(L, -1, "isAvatarController", _s_set_isAvatarController);
		Utils.RegisterFunc(L, -1, "lastUpdateFrameFrameCount_begin", _s_set_lastUpdateFrameFrameCount_begin);
		Utils.RegisterFunc(L, -1, "lastUpdateFrameFrameCount_end", _s_set_lastUpdateFrameFrameCount_end);
		Utils.RegisterFunc(L, -1, "lastUpdateFrameGlobalTime", _s_set_lastUpdateFrameGlobalTime);
		Utils.RegisterFunc(L, -1, "lastLastUpdateFrameGlobalTime", _s_set_lastLastUpdateFrameGlobalTime);
		Utils.RegisterFunc(L, -1, "aveUpdateFrameDeltaTime", _s_set_aveUpdateFrameDeltaTime);
		Utils.RegisterFunc(L, -1, "relatedWorldNode", _s_set_relatedWorldNode);
		Utils.RegisterFunc(L, -1, "objIndex", _s_set_objIndex);
		Utils.RegisterFunc(L, -1, "version", _s_set_version);
		Utils.RegisterFunc(L, -1, "freezeFrameCountChangeHandler", _s_set_freezeFrameCountChangeHandler);
		Utils.RegisterFunc(L, -1, "freezeFrameStateChangeHandler", _s_set_freezeFrameStateChangeHandler);
		Utils.RegisterFunc(L, -1, "effectStoreHandler", _s_set_effectStoreHandler);
		Utils.RegisterFunc(L, -1, "moveHandler", _s_set_moveHandler);
		Utils.RegisterFunc(L, -1, "rotateHandler", _s_set_rotateHandler);
		Utils.RegisterFunc(L, -1, "calculateMoveHandler", _s_set_calculateMoveHandler);
		Utils.RegisterFunc(L, -1, "calculateRotateHandler", _s_set_calculateRotateHandler);
		Utils.RegisterFunc(L, -1, "crossFadeHandler", _s_set_crossFadeHandler);
		Utils.RegisterFunc(L, -1, "setBlendTreeHandle", _s_set_setBlendTreeHandle);
		Utils.RegisterFunc(L, -1, "setVelocityHandle", _s_set_setVelocityHandle);
		Utils.RegisterFunc(L, -1, "setLockTargetHandle", _s_set_setLockTargetHandle);
		Utils.RegisterFunc(L, -1, "setAnimationTimeHandle", _s_set_setAnimationTimeHandle);
		Utils.RegisterFunc(L, -1, "setRadialBlurHandle", _s_set_setRadialBlurHandle);
		Utils.RegisterFunc(L, -1, "onAddElement", _s_set_onAddElement);
		Utils.RegisterFunc(L, -1, "onRemoveElement", _s_set_onRemoveElement);
		Utils.RegisterFunc(L, -1, "onTriggerStackElement", _s_set_onTriggerStackElement);
		Utils.RegisterFunc(L, -1, "OnTimeScaleChanged", _s_set_OnTimeScaleChanged);
		Utils.RegisterFunc(L, -1, "modelShakeHandle", _s_set_modelShakeHandle);
		Utils.RegisterFunc(L, -1, "rangeEntitysData", _s_set_rangeEntitysData);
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
				BaseData o = new BaseData();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BaseData constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 position = ((BaseData)objectTranslator.FastGetCSObj(L, 1)).GetPosition();
			objectTranslator.PushUnityEngineVector3(L, position);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Quaternion rotation = ((BaseData)objectTranslator.FastGetCSObj(L, 1)).GetRotation();
			objectTranslator.PushUnityEngineQuaternion(L, rotation);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetActive(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool active = LuaRef.lua_toboolean(L, 2);
			baseData.SetActive(active);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControllerHash(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long controllerHash = LuaRef.lua_toint64(L, 2);
			baseData.SetControllerHash(controllerHash);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnEnableUpdateFrame(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnEnableUpdateFrame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnDisableUpdateFrame(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnDisableUpdateFrame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Init(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			baseData.Init(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEnable(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			baseData.SetEnable(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPaused(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool paused = LuaRef.lua_toboolean(L, 2);
			baseData.SetPaused(paused);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTransform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			RelativeTransform transform = (RelativeTransform)objectTranslator.GetObject(L, 2, typeof(RelativeTransform));
			baseData.SetTransform(transform);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRvoId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int rvoId = LuaRef.xlua_tointeger(L, 2);
			baseData.SetRvoId(rvoId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsOpenORCA(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isOpenORCA = LuaRef.lua_toboolean(L, 2);
			baseData.SetIsOpenORCA(isOpenORCA);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityCategoryType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EEntityCategoryType v);
			baseData.SetEntityCategoryType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLevel(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int level = LuaRef.xlua_tointeger(L, 2);
			baseData.SetLevel(level);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetConfigModelId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long configModelId = LuaRef.lua_toint64(L, 2);
			baseData.SetConfigModelId(configModelId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurrentModelId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long currentModelId = LuaRef.lua_toint64(L, 2);
			baseData.SetCurrentModelId(currentModelId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCanBeCollisionChecked(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool canBeCollisionChecked = LuaRef.lua_toboolean(L, 2);
			baseData.SetCanBeCollisionChecked(canBeCollisionChecked);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			baseData.SetPosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBornPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			baseData.SetBornPos(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBornRot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			baseData.SetBornRot(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBattlefieldBornPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			baseData.SetBattlefieldBornPosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBattlefieldBornForward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			baseData.SetBattlefieldBornForward(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLocalPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			baseData.SetLocalPosition(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRotation(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Quaternion val);
			baseData.SetRotation(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLocalScale(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			baseData.SetLocalScale(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			PlayableAnimator animator = (PlayableAnimator)objectTranslator.GetObject(L, 2, typeof(PlayableAnimator));
			baseData.SetAnimator(animator);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimatorSpeed(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float animatorSpeed = (float)LuaRef.lua_tonumber(L, 2);
			baseData.SetAnimatorSpeed(animatorSpeed);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBehaviorTreeID(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int behaviorTreeID = LuaRef.xlua_tointeger(L, 2);
			baseData.SetBehaviorTreeID(behaviorTreeID);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsAlertLockTarget(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isAlertLockTarget = LuaRef.lua_toboolean(L, 2);
			baseData.SetIsAlertLockTarget(isAlertLockTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLockTargetResetTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			baseData.SetLockTargetResetTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCorpseTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			baseData.SetCorpseTime(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFinalKilled(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool finalKilled = LuaRef.lua_toboolean(L, 2);
			baseData.SetFinalKilled(finalKilled);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetConfigId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int configId = LuaRef.xlua_tointeger(L, 2);
			baseData.SetConfigId(configId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetConfigName(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string configName = Lua.lua_tostring(L, 2);
			baseData.SetConfigName(configName);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EEntityType v);
			baseData.SetEntityType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetEntityId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			baseData.SetEntityId(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCampType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out ECampType v);
			baseData.SetCampType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetInWitchTimeArea(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool inWitchTimeArea = LuaRef.lua_toboolean(L, 2);
			baseData.SetInWitchTimeArea(inWitchTimeArea);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWitchTimeAreaFrom(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int witchTimeAreaFrom = LuaRef.xlua_tointeger(L, 2);
			baseData.SetWitchTimeAreaFrom(witchTimeAreaFrom);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveWitchTimeAreaFrom(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int entityId = LuaRef.xlua_tointeger(L, 2);
			baseData.RemoveWitchTimeAreaFrom(entityId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetWitchTimeAreaFrom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			EntityHandle witchTimeAreaFrom = ((BaseData)objectTranslator.FastGetCSObj(L, 1)).GetWitchTimeAreaFrom();
			objectTranslator.Push(L, witchTimeAreaFrom);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWitchTimeLeftTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float witchTimeLeftTime = (float)LuaRef.lua_tonumber(L, 2);
			baseData.SetWitchTimeLeftTime(witchTimeLeftTime);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPierce(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool pierce = LuaRef.lua_toboolean(L, 2);
			baseData.SetPierce(pierce);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCollisionType(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int collisionType = LuaRef.xlua_tointeger(L, 2);
			baseData.SetCollisionType(collisionType);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckMask(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			CollisionDefinitionData collisionData = (CollisionDefinitionData)objectTranslator.GetObject(L, 2, typeof(CollisionDefinitionData));
			objectTranslator.Get(L, 3, out ECollisionDefinitionType v);
			int passiveType = LuaRef.xlua_tointeger(L, 4);
			bool value = baseData.CheckMask(collisionData, v, passiveType);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLockTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle lockTarget = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			baseData.SetLockTarget(lockTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetPlayerId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int playerId = LuaRef.xlua_tointeger(L, 2);
			baseData.SetPlayerId(playerId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetTauntTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle tauntTarget = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			baseData.SetTauntTarget(tauntTarget);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLockPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyVector3 v);
			baseData.SetLockPosition(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetJointStrikeSkillLockPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyVector3 v);
			baseData.SetJointStrikeSkillLockPosition(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_StoreEffect(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long id = LuaRef.lua_toint64(L, 2);
			string path = Lua.lua_tostring(L, 3);
			baseData.StoreEffect(id, path);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetStateType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EAliveUnitStateMachineType v);
			baseData.SetStateType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAnimationTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out EAnimationType val);
			objectTranslator.Get(L, 3, out MyFloat v);
			baseData.SetAnimationTime(val, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFreezeFrameCount(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int freezeFrameCount = LuaRef.xlua_tointeger(L, 2);
			baseData.SetFreezeFrameCount(freezeFrameCount);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetAiPath(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string aiPath = Lua.lua_tostring(L, 2);
			baseData.SetAiPath(aiPath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForceAiPath(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string forceAiPath = Lua.lua_tostring(L, 2);
			baseData.SetForceAiPath(forceAiPath);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBattleId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int battleId = LuaRef.xlua_tointeger(L, 2);
			baseData.SetBattleId(battleId);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetBattle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			int battleId = LuaRef.xlua_tointeger(L, 2);
			EntityHandle battle = baseData.GetBattle(battleId);
			objectTranslator.Push(L, battle);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCrossFadeName(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				string animationName = Lua.lua_tostring(L, 2);
				int fadeTime = LuaRef.xlua_tointeger(L, 3);
				baseData.SetCrossFadeName(animationName, fadeTime);
				return 0;
			}
			if (num == 2 && (Lua.lua_isnil(L, 2) || LuaRef.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
			{
				string animationName2 = Lua.lua_tostring(L, 2);
				baseData.SetCrossFadeName(animationName2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.BaseData.SetCrossFadeName!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out MyFloat v);
			baseData.SetVelocity(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSelfTimeScale(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float selfTimeScale = (float)LuaRef.lua_tonumber(L, 2);
			baseData.SetSelfTimeScale(selfTimeScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIgnoreSelfTimeScale(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool ignoreSelfTimeScale = LuaRef.lua_toboolean(L, 2);
			baseData.SetIgnoreSelfTimeScale(ignoreSelfTimeScale);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRangeEntitys(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out RangeEntitysSystem.ERangeType v);
			IReadOnlyList<int> rangeEntitys = baseData.GetRangeEntitys(v);
			objectTranslator.PushAny(L, rangeEntitys);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRangeEntityIdsCustom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			float range = (float)LuaRef.lua_tonumber(L, 2);
			List<int> entityIds = (List<int>)objectTranslator.GetObject(L, 3, typeof(List<int>));
			baseData.GetRangeEntityIdsCustom(range, ref entityIds);
			objectTranslator.Push(L, entityIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetRangeEntitySpawnerIdsCustom(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			float range = (float)LuaRef.lua_tonumber(L, 2);
			List<int> entityIds = (List<int>)objectTranslator.GetObject(L, 3, typeof(List<int>));
			baseData.GetRangeEntitySpawnerIdsCustom(range, ref entityIds);
			objectTranslator.Push(L, entityIds);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReset(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnReborn(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReborn();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_transform(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.transform);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isWaitDelete(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.isWaitDelete);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.lockTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_tauntTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.tauntTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtLockTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.lookAtLockTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAlertLockTarget(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.isAlertLockTarget);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rvoId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.rvoId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsOpenORCA(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.IsOpenORCA);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bornPos(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, baseData.bornPos);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bornRot(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineQuaternion(L, baseData.bornRot);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battlefieldBornPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, baseData.battlefieldBornPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battlefieldBornForward(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, baseData.battlefieldBornForward);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_CanBeCollisionChecked(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.CanBeCollisionChecked);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityCategoryType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.entityCategoryType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockTargetResetTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.lockTargetResetTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lockPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, baseData.lockPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_jointStrikeSkillLockPosition(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, baseData.jointStrikeSkillLockPosition);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_battleId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.battleId);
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
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.playerId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.entityId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_campType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.campType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pierceCounter(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.pierceCounter);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collisionType(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.collisionType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_entityType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.entityType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_dataType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.dataType);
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
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.configId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_configName(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, baseData.configName);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freezeFrame(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.freezeFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freezeWithStopEffect(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.freezeWithStopEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freezeWithStopHitEffect(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.freezeWithStopHitEffect);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freeHitRotateType(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.freeHitRotateType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentFreezeFrameCount(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.currentFreezeFrameCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_frameInterpolateCount(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.frameInterpolateCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentAnimationType(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, baseData.currentAnimationType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsInWitchTimeArea(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.IsInWitchTimeArea);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_InWitchTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.InWitchTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_witchTimeLeftTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.witchTimeLeftTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animationRedirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.animationRedirection);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_collisionProperty(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.collisionProperty);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_m_stateMachineType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.m_stateMachineType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_behaviorTreeID(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.behaviorTreeID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aiPath(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, baseData.aiPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_forceAiPath(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, baseData.forceAiPath);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_corpseTime(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.corpseTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_finalKilled(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.finalKilled);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.animator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_controllerHash(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, baseData.controllerHash);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isAvatarController(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.isAvatarController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gameplayTagContainer(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.gameplayTagContainer);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_configModelId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, baseData.configModelId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_currentModelId(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushint64(L, baseData.currentModelId);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_active(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.active);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_level(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.level);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPaused(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.isPaused);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_selfTimeScale(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.selfTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastUpdateFrameFrameCount_begin(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.lastUpdateFrameFrameCount_begin);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastUpdateFrameFrameCount_end(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.lastUpdateFrameFrameCount_end);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastUpdateFrameGlobalTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.lastUpdateFrameGlobalTimeAsDouble);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lastLastUpdateFrameGlobalTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.lastLastUpdateFrameGlobalTimeAsDouble);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_aveUpdateFrameDeltaTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.aveUpdateFrameDeltaTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.globalTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaGlobalTimeFrame(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.deltaGlobalTimeFrame);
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
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.timeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaTimeFrame(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.deltaTimeFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flashTimeFrame(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.flashTimeFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaTimeOneFrame(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.deltaTimeOneFrame);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_deltaTime(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, baseData.deltaTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isIgnoreGlobalTimeScale(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.isIgnoreGlobalTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isIgnoreSelfTimeScale(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.isIgnoreSelfTimeScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enable(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, baseData.enable);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_relatedWorldNode(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, baseData.relatedWorldNode);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_objIndex(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushuint(L, baseData.objIndex);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_version(IntPtr L)
	{
		try
		{
			BaseData baseData = (BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.xlua_pushinteger(L, baseData.version);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freezeFrameCountChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.freezeFrameCountChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_freezeFrameStateChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.freezeFrameStateChangeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_effectStoreHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.effectStoreHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.moveHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.rotateHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_calculateMoveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.calculateMoveHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_calculateRotateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.calculateRotateHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_crossFadeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.crossFadeHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setBlendTreeHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.setBlendTreeHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setVelocityHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.setVelocityHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setLockTargetHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.setLockTargetHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setAnimationTimeHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.setAnimationTimeHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_setRadialBlurHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.setRadialBlurHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onAddElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.onAddElement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onRemoveElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.onRemoveElement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_onTriggerStackElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.onTriggerStackElement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OnTimeScaleChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.OnTimeScaleChanged);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_modelShakeHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.modelShakeHandle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rangeEntitysData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, baseData.rangeEntitysData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isWaitDelete(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isWaitDelete = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookAtLockTarget(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).lookAtLockTarget = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rvoId(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).rvoId = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_controllerHash(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).controllerHash = LuaRef.lua_toint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isAvatarController(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isAvatarController = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastUpdateFrameFrameCount_begin(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastUpdateFrameFrameCount_begin = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastUpdateFrameFrameCount_end(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastUpdateFrameFrameCount_end = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastUpdateFrameGlobalTime(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastUpdateFrameGlobalTimeAsDouble = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lastLastUpdateFrameGlobalTime(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lastLastUpdateFrameGlobalTimeAsDouble = LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_aveUpdateFrameDeltaTime(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).aveUpdateFrameDeltaTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_relatedWorldNode(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).relatedWorldNode = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_objIndex(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).objIndex = LuaRef.xlua_touint(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_version(IntPtr L)
	{
		try
		{
			((BaseData)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).version = LuaRef.xlua_tointeger(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_freezeFrameCountChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).freezeFrameCountChangeHandler = objectTranslator.GetDelegate<Action>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_freezeFrameStateChangeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).freezeFrameStateChangeHandler = (EventListHandler<bool, bool>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<bool, bool>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_effectStoreHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).effectStoreHandler = objectTranslator.GetDelegate<Action<long, string>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_moveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).moveHandler = (EventListHandler<MyVector3>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<MyVector3>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).rotateHandler = (EventListHandler<MyQuaternion, bool>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<MyQuaternion, bool>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_calculateMoveHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).calculateMoveHandler = (EventListHandler<MyVector3>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<MyVector3>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_calculateRotateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).calculateRotateHandler = (EventListHandler<MyQuaternion>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<MyQuaternion>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_crossFadeHandler(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).crossFadeHandler = (EventListHandler<EAnimationType, MyFloat>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EAnimationType, MyFloat>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setBlendTreeHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).setBlendTreeHandle = (EventListHandler<EAnimationType, MyFloat>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<EAnimationType, MyFloat>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setVelocityHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).setVelocityHandle = (EventListHandler<MyFloat>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<MyFloat>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setLockTargetHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).setLockTargetHandle = (EventListHandler<int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setAnimationTimeHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).setAnimationTimeHandle = objectTranslator.GetDelegate<Action<EAnimationType, MyFloat>>(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_setRadialBlurHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).setRadialBlurHandle = (EventListHandler<RadialBlurInfo>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<RadialBlurInfo>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onAddElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).onAddElement = (EventListHandler<BaseElement>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<BaseElement>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onRemoveElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).onRemoveElement = (EventListHandler<BaseElement>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<BaseElement>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_onTriggerStackElement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).onTriggerStackElement = (EventListHandler<int, int>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<int, int>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OnTimeScaleChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).OnTimeScaleChanged = (EventListHandler)objectTranslator.GetObject(L, 2, typeof(EventListHandler));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_modelShakeHandle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((BaseData)objectTranslator.FastGetCSObj(L, 1)).modelShakeHandle = (EventListHandler<MyVector3, List<MyVector3>>)objectTranslator.GetObject(L, 2, typeof(EventListHandler<MyVector3, List<MyVector3>>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rangeEntitysData(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BaseData baseData = (BaseData)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out RangeEntitysSystem.RangeEntitysData v);
			baseData.rangeEntitysData = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
