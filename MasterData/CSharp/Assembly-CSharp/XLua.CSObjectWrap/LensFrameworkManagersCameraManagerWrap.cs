using System;
using System.Collections.Generic;
using Cinemachine;
using CriWare;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Lens.Gameplay.World;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensFrameworkManagersCameraManagerWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CameraManager);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 12, 1, 0);
		Utils.RegisterFunc(L, -3, "Initialize", _m_Initialize);
		Utils.RegisterFunc(L, -3, "InitCameraConfig", _m_InitCameraConfig);
		Utils.RegisterFunc(L, -3, "EnterGame", _m_EnterGame);
		Utils.RegisterFunc(L, -3, "ExitGame", _m_ExitGame);
		Utils.RegisterFunc(L, -3, "ToUpdate", _m_ToUpdate);
		Utils.RegisterFunc(L, -3, "ToLateUpdate", _m_ToLateUpdate);
		Utils.RegisterFunc(L, -3, "AccelerateCurrentBlend", _m_AccelerateCurrentBlend);
		Utils.RegisterFunc(L, -3, "OnCameraAxisInput", _m_OnCameraAxisInput);
		Utils.RegisterFunc(L, -3, "OnCharacterMoveChanged", _m_OnCharacterMoveChanged);
		Utils.RegisterFunc(L, -3, "AddOverMoveCamera", _m_AddOverMoveCamera);
		Utils.RegisterFunc(L, -3, "HasOverMoveCamera", _m_HasOverMoveCamera);
		Utils.RegisterFunc(L, -3, "ClearOverMoveCamera", _m_ClearOverMoveCamera);
		Utils.EndObjectRegister(typeFromHandle, L, translator, null, null, null, null, null);
		Utils.BeginClassRegister(typeFromHandle, L, __CreateInstance, 99, 47, 22);
		Utils.RegisterFunc(L, -4, "AppendActivityMessage", _m_AppendActivityMessage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GenerateRandomCameraTacticsId", _m_GenerateRandomCameraTacticsId_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatePetBreakTactics", _m_CreatePetBreakTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateTimelineOverCameraTactics", _m_CreateTimelineOverCameraTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateStoryTactics", _m_CreateStoryTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateMenuTactics", _m_CreateMenuTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateHomeTactics", _m_CreateHomeTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateCommonTactics", _m_CreateCommonTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateDungeonTactics", _m_CreateDungeonTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateHomeBuildTactics", _m_CreateHomeBuildTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateNpcKiBoDuelTactics", _m_CreateNpcKiBoDuelTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateNpcShopTactics", _m_CreateNpcShopTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateNpcAreaLevelTactics", _m_CreateNpcAreaLevelTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateCustomizeTactics", _m_CreateCustomizeTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatePhotoTactics", _m_CreatePhotoTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatePlayableTactics", _m_CreatePlayableTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateBattleCommonTactics", _m_CreateBattleCommonTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateWorldCommonTactics", _m_CreateWorldCommonTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateWorldCameraAnimTactics", _m_CreateWorldCameraAnimTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatPetCommonTactics", _m_CreatPetCommonTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreatPetCatchTactics", _m_CreatPetCatchTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateTaskWorldCameraGazeTactics", _m_CreateTaskWorldCameraGazeTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateLookAtTactics", _m_CreateLookAtTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateRiderTactics", _m_CreateRiderTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateBirdViewTactics", _m_CreateBirdViewTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "CreateBirdViewRotateTactics", _m_CreateBirdViewRotateTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveTacticsWithType", _m_RemoveTacticsWithType_xlua_st_);
		Utils.RegisterFunc(L, -4, "RemoveTactics", _m_RemoveTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTactics", _m_GetTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLastTactics", _m_GetLastTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTacticsType", _m_GetTacticsType_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTacticsByCamera", _m_GetTacticsByCamera_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCurrentCamera", _m_GetCurrentCamera_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCameraBusy", _m_IsCameraBusy_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsBattleCamera", _m_IsBattleCamera_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCurrentCamera", _m_IsCurrentCamera_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBrainBlendStyle", _m_SetBrainBlendStyle_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBrainBlendTime", _m_SetBrainBlendTime_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetBrainBlendCurve", _m_SetBrainBlendCurve_xlua_st_);
		Utils.RegisterFunc(L, -4, "CopyCameraParam", _m_CopyCameraParam_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetFollowTarget", _m_SetFollowTarget_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCustomFollowPosition", _m_SetCustomFollowPosition_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetLookAtFollowLerpSpeed", _m_SetLookAtFollowLerpSpeed_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetSoftZoneHeight", _m_SetSoftZoneHeight_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetHaveCameraEffect", _m_SetHaveCameraEffect_xlua_st_);
		Utils.RegisterFunc(L, -4, "BirdViewRotateEaseToInitial", _m_BirdViewRotateEaseToInitial_xlua_st_);
		Utils.RegisterFunc(L, -4, "BirdViewRotateEaseToBest", _m_BirdViewRotateEaseToBest_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCameraForbidInput", _m_SetCameraForbidInput_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetControlCameraWithMouse", _m_SetControlCameraWithMouse_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUpdateIntervalFrame", _m_SetUpdateIntervalFrame_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCollisionIntervalFrame", _m_SetCollisionIntervalFrame_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCursor", _m_SetCursor_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetVirtualCursor", _m_SetVirtualCursor_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCurSorState", _m_SetCurSorState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetMainCameraClearFlags", _m_SetMainCameraClearFlags_xlua_st_);
		Utils.RegisterFunc(L, -4, "TrySetMainCameraState", _m_TrySetMainCameraState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetMainCameraState", _m_SetMainCameraState_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetMainCameraRenderState", _m_SetMainCameraRenderState_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMainCameraState", _m_GetMainCameraState_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeCameraCullingMask", _m_ChangeCameraCullingMask_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetUIVisibleByCameraCulling", _m_SetUIVisibleByCameraCulling_xlua_st_);
		Utils.RegisterFunc(L, -4, "ChangeUICameraProjection", _m_ChangeUICameraProjection_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCameraFitForNarrowScreen", _m_SetCameraFitForNarrowScreen_xlua_st_);
		Utils.RegisterFunc(L, -4, "IsCameraTypeDampingOverridden", _m_IsCameraTypeDampingOverridden_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetDampingOverride", _m_SetDampingOverride_xlua_st_);
		Utils.RegisterFunc(L, -4, "CancelDampingOverride", _m_CancelDampingOverride_xlua_st_);
		Utils.RegisterFunc(L, -4, "ApplyCameraCollider", _m_ApplyCameraCollider_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCameraColliderIsInFace", _m_SetCameraColliderIsInFace_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCameraColliderEnableStatus", _m_GetCameraColliderEnableStatus_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetCameraColliderEnableStatus", _m_SetCameraColliderEnableStatus_xlua_st_);
		Utils.RegisterFunc(L, -4, "SetWorldCameraColliderEnable", _m_SetWorldCameraColliderEnable_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCameraNode", _m_GetCameraNode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetLookAtNode", _m_GetLookAtNode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFollowNode", _m_GetFollowNode_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFollowTransform", _m_GetFollowTransform_xlua_st_);
		Utils.RegisterFunc(L, -4, "EnterBattle", _m_EnterBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "ExitBattle", _m_ExitBattle_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetMainCameraBrain", _m_GetMainCameraBrain_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetCriAtomListener", _m_GetCriAtomListener_xlua_st_);
		Utils.RegisterFunc(L, -4, "ClearActivityMessage", _m_ClearActivityMessage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetTacticsList", _m_GetTacticsList_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetActivityMessage", _m_GetActivityMessage_xlua_st_);
		Utils.RegisterFunc(L, -4, "GetFixedFollow", _m_GetFixedFollow_xlua_st_);
		Utils.RegisterFunc(L, -4, "ActivateTactics", _m_ActivateTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "DeactivateTactics", _m_DeactivateTactics_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayCreateVirtualPoint", _m_PlayCreateVirtualPoint_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayBindTarget", _m_PlayBindTarget_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayUpdateCameraStateImmediately", _m_PlayUpdateCameraStateImmediately_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlaySetBlend", _m_PlaySetBlend_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayChangeCamDistance", _m_PlayChangeCamDistance_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayChangeCamDistanceWithSensitivity", _m_PlayChangeCamDistanceWithSensitivity_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayCopyCameraParam", _m_PlayCopyCameraParam_xlua_st_);
		Utils.RegisterFunc(L, -4, "PlayLoadCameraSpeed", _m_PlayLoadCameraSpeed_xlua_st_);
		Utils.RegisterObject(L, translator, -4, "DampingOverrideTargetTypes", CameraManager.DampingOverrideTargetTypes);
		Utils.RegisterFunc(L, -2, "mainCamera", _g_get_mainCamera);
		Utils.RegisterFunc(L, -2, "mainCameraData", _g_get_mainCameraData);
		Utils.RegisterFunc(L, -2, "uiCamera", _g_get_uiCamera);
		Utils.RegisterFunc(L, -2, "lightCullingCamera", _g_get_lightCullingCamera);
		Utils.RegisterFunc(L, -2, "uiCameraData", _g_get_uiCameraData);
		Utils.RegisterFunc(L, -2, "syncEditorView", _g_get_syncEditorView);
		Utils.RegisterFunc(L, -2, "openDebugLog", _g_get_openDebugLog);
		Utils.RegisterFunc(L, -2, "isControlWithMouse", _g_get_isControlWithMouse);
		Utils.RegisterFunc(L, -2, "showCursor", _g_get_showCursor);
		Utils.RegisterFunc(L, -2, "isPassiveSwitchExit", _g_get_isPassiveSwitchExit);
		Utils.RegisterFunc(L, -2, "ignoreCameraShake", _g_get_ignoreCameraShake);
		Utils.RegisterFunc(L, -2, "OpenCameraDirectionAssist", _g_get_OpenCameraDirectionAssist);
		Utils.RegisterFunc(L, -2, "IsBlending", _g_get_IsBlending);
		Utils.RegisterFunc(L, -2, "canScaleView", _g_get_canScaleView);
		Utils.RegisterFunc(L, -2, "lookAtLerpSpeed", _g_get_lookAtLerpSpeed);
		Utils.RegisterFunc(L, -2, "haveCameraEffectCount", _g_get_haveCameraEffectCount);
		Utils.RegisterFunc(L, -2, "globalConfig", _g_get_globalConfig);
		Utils.RegisterFunc(L, -2, "huizhengFinalIgnore", _g_get_huizhengFinalIgnore);
		Utils.RegisterFunc(L, -2, "timelineFinalIgnore", _g_get_timelineFinalIgnore);
		Utils.RegisterFunc(L, -2, "herotimelineFinalIgnore", _g_get_herotimelineFinalIgnore);
		Utils.RegisterFunc(L, -2, "pettimelineFinalIgnore", _g_get_pettimelineFinalIgnore);
		Utils.RegisterFunc(L, -2, "switchFovTimelineFinalIgnore", _g_get_switchFovTimelineFinalIgnore);
		Utils.RegisterFunc(L, -2, "petZhihuiFinalIgnore", _g_get_petZhihuiFinalIgnore);
		Utils.RegisterFunc(L, -2, "breakFinalIgnore", _g_get_breakFinalIgnore);
		Utils.RegisterFunc(L, -2, "resetFinalIgnore", _g_get_resetFinalIgnore);
		Utils.RegisterFunc(L, -2, "petTogetherSkillFinalIgnore", _g_get_petTogetherSkillFinalIgnore);
		Utils.RegisterFunc(L, -2, "bossParametersFinalIgnore", _g_get_bossParametersFinalIgnore);
		Utils.RegisterFunc(L, -2, "IsDampingOverridden", _g_get_IsDampingOverridden);
		Utils.RegisterFunc(L, -2, "HasActivityMessage", _g_get_HasActivityMessage);
		Utils.RegisterFunc(L, -2, "ignoreCameraShakeCount", _g_get_ignoreCameraShakeCount);
		Utils.RegisterFunc(L, -2, "cameraSwicthStateHandler", _g_get_cameraSwicthStateHandler);
		Utils.RegisterFunc(L, -2, "isNeedShowFace", _g_get_isNeedShowFace);
		Utils.RegisterFunc(L, -2, "uiCanScaleView", _g_get_uiCanScaleView);
		Utils.RegisterFunc(L, -2, "worldCanScaleView", _g_get_worldCanScaleView);
		Utils.RegisterFunc(L, -2, "debugIgnoreBirdViewMove", _g_get_debugIgnoreBirdViewMove);
		Utils.RegisterFunc(L, -2, "lookAtCameraIgnore", _g_get_lookAtCameraIgnore);
		Utils.RegisterFunc(L, -2, "huizhengIgnore", _g_get_huizhengIgnore);
		Utils.RegisterFunc(L, -2, "timelineIgnore", _g_get_timelineIgnore);
		Utils.RegisterFunc(L, -2, "herotimelineIgnore", _g_get_herotimelineIgnore);
		Utils.RegisterFunc(L, -2, "pettimelineIgnore", _g_get_pettimelineIgnore);
		Utils.RegisterFunc(L, -2, "petTogetherSkillIgnore", _g_get_petTogetherSkillIgnore);
		Utils.RegisterFunc(L, -2, "switchFovTimelineIgnore", _g_get_switchFovTimelineIgnore);
		Utils.RegisterFunc(L, -2, "petZhihuiIgnore", _g_get_petZhihuiIgnore);
		Utils.RegisterFunc(L, -2, "breakIgnore", _g_get_breakIgnore);
		Utils.RegisterFunc(L, -2, "resetIgnore", _g_get_resetIgnore);
		Utils.RegisterFunc(L, -2, "bossParametersIgnore", _g_get_bossParametersIgnore);
		Utils.RegisterFunc(L, -1, "syncEditorView", _s_set_syncEditorView);
		Utils.RegisterFunc(L, -1, "openDebugLog", _s_set_openDebugLog);
		Utils.RegisterFunc(L, -1, "ignoreCameraShake", _s_set_ignoreCameraShake);
		Utils.RegisterFunc(L, -1, "OpenCameraDirectionAssist", _s_set_OpenCameraDirectionAssist);
		Utils.RegisterFunc(L, -1, "ignoreCameraShakeCount", _s_set_ignoreCameraShakeCount);
		Utils.RegisterFunc(L, -1, "cameraSwicthStateHandler", _s_set_cameraSwicthStateHandler);
		Utils.RegisterFunc(L, -1, "isNeedShowFace", _s_set_isNeedShowFace);
		Utils.RegisterFunc(L, -1, "uiCanScaleView", _s_set_uiCanScaleView);
		Utils.RegisterFunc(L, -1, "worldCanScaleView", _s_set_worldCanScaleView);
		Utils.RegisterFunc(L, -1, "debugIgnoreBirdViewMove", _s_set_debugIgnoreBirdViewMove);
		Utils.RegisterFunc(L, -1, "lookAtCameraIgnore", _s_set_lookAtCameraIgnore);
		Utils.RegisterFunc(L, -1, "huizhengIgnore", _s_set_huizhengIgnore);
		Utils.RegisterFunc(L, -1, "timelineIgnore", _s_set_timelineIgnore);
		Utils.RegisterFunc(L, -1, "herotimelineIgnore", _s_set_herotimelineIgnore);
		Utils.RegisterFunc(L, -1, "pettimelineIgnore", _s_set_pettimelineIgnore);
		Utils.RegisterFunc(L, -1, "petTogetherSkillIgnore", _s_set_petTogetherSkillIgnore);
		Utils.RegisterFunc(L, -1, "switchFovTimelineIgnore", _s_set_switchFovTimelineIgnore);
		Utils.RegisterFunc(L, -1, "petZhihuiIgnore", _s_set_petZhihuiIgnore);
		Utils.RegisterFunc(L, -1, "breakIgnore", _s_set_breakIgnore);
		Utils.RegisterFunc(L, -1, "resetIgnore", _s_set_resetIgnore);
		Utils.RegisterFunc(L, -1, "bossParametersIgnore", _s_set_bossParametersIgnore);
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
				CameraManager o = new CameraManager();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_Initialize(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraManager cameraManager = (CameraManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<SingletonMono<CameraManager>.Options>(L, 2))
			{
				SingletonMono<CameraManager>.Options options = (SingletonMono<CameraManager>.Options)objectTranslator.GetObject(L, 2, typeof(SingletonMono<CameraManager>.Options));
				cameraManager.Initialize(options);
				return 0;
			}
			if (num == 1)
			{
				cameraManager.Initialize();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.Initialize!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_InitCameraConfig(IntPtr L)
	{
		try
		{
			((CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InitCameraConfig();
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
			((CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnterGame();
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
			((CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ExitGame();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToUpdate(IntPtr L)
	{
		try
		{
			((CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ToLateUpdate(IntPtr L)
	{
		try
		{
			((CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToLateUpdate();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AppendActivityMessage_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.AppendActivityMessage(Lua.lua_tostring(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GenerateRandomCameraTacticsId_xlua_st_(IntPtr L)
	{
		try
		{
			int value = CameraManager.GenerateRandomCameraTacticsId();
			LuaRef.xlua_pushinteger(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePetBreakTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetBreakSkillCameraTacticsManager o = CameraManager.CreatePetBreakTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateTimelineOverCameraTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TimelineOverCameraTacticsManager o = CameraManager.CreateTimelineOverCameraTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateStoryTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			StoryCameraTacticsManager o = CameraManager.CreateStoryTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateMenuTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			MenuCameraTacticsManager o = CameraManager.CreateMenuTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateHomeTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeCollectCameraTacticsManager o = CameraManager.CreateHomeTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateCommonTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				GameObject cinemachineCameraPrefab = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				bool enable = LuaRef.lua_toboolean(L, 2);
				bool highPriority = LuaRef.lua_toboolean(L, 3);
				NewCameraTacticsBase o = CameraManager.CreateCommonTactics(cinemachineCameraPrefab, enable, highPriority);
				objectTranslator.Push(L, o);
				return 1;
			}
			if (num == 2 && objectTranslator.Assignable<GameObject>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				GameObject cinemachineCameraPrefab2 = (GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject));
				bool enable2 = LuaRef.lua_toboolean(L, 2);
				NewCameraTacticsBase o2 = CameraManager.CreateCommonTactics(cinemachineCameraPrefab2, enable2);
				objectTranslator.Push(L, o2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.CreateCommonTactics!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateDungeonTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			DungeonCameraTacticsManager o = CameraManager.CreateDungeonTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateHomeBuildTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			HomeBuildCameraTacticsManager o = CameraManager.CreateHomeBuildTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateNpcKiBoDuelTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcKiBoDuelCameraTacticsManager o = CameraManager.CreateNpcKiBoDuelTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateNpcShopTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcShopCameraTacticsManager o = CameraManager.CreateNpcShopTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateNpcAreaLevelTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NpcAreaLevelCameraTacticsManager o = CameraManager.CreateNpcAreaLevelTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateCustomizeTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CustomizeCameraTacticsManager o = CameraManager.CreateCustomizeTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePhotoTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PhotoCameraTacticsManager o = CameraManager.CreatePhotoTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatePlayableTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PlayableCameraTacticsManager o = CameraManager.CreatePlayableTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBattleCommonTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BattleCommonTacticsManager o = CameraManager.CreateBattleCommonTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateWorldCommonTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldCommonCameraTacticsManager o = CameraManager.CreateWorldCommonTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateWorldCameraAnimTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			WorldCameraAnimTacticsManager o = CameraManager.CreateWorldCameraAnimTactics((GameObject)objectTranslator.GetObject(L, 1, typeof(GameObject)));
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatPetCommonTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetUltimateSkillCommonTacticsManager o = CameraManager.CreatPetCommonTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreatPetCatchTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			PetCatchTacticsManager o = CameraManager.CreatPetCatchTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateTaskWorldCameraGazeTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			TaskWorldCameraGazeTacticsManager o = CameraManager.CreateTaskWorldCameraGazeTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateLookAtTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			LookAtCameraTacticsManager o = CameraManager.CreateLookAtTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateRiderTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			RiderCameraTacticsManager o = CameraManager.CreateRiderTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBirdViewTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BirdViewCameraTacticsManager o = CameraManager.CreateBirdViewTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CreateBirdViewRotateTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			BirdViewRotateCameraTacticsManager o = CameraManager.CreateBirdViewRotateTactics();
			objectTranslator.Push(L, o);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTacticsWithType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECameraType v);
			CameraManager.RemoveTacticsWithType(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemoveTactics_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.RemoveTactics((NewCameraTacticsBase)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(NewCameraTacticsBase)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			switch (num)
			{
			case 0:
			{
				NewCameraTacticsBase tactics2 = CameraManager.GetTactics();
				objectTranslator.Push(L, tactics2);
				return 1;
			}
			case 1:
				if (objectTranslator.Assignable<ECameraType>(L, 1))
				{
					objectTranslator.Get(L, 1, out ECameraType v);
					NewCameraTacticsBase tactics = CameraManager.GetTactics(v);
					objectTranslator.Push(L, tactics);
					return 1;
				}
				break;
			}
			if (num == 1 && objectTranslator.Assignable<CinemachineVirtualCamera>(L, 1))
			{
				NewCameraTacticsBase tactics3 = CameraManager.GetTactics((CinemachineVirtualCamera)objectTranslator.GetObject(L, 1, typeof(CinemachineVirtualCamera)));
				objectTranslator.Push(L, tactics3);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.GetTactics!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLastTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			NewCameraTacticsBase lastTactics = CameraManager.GetLastTactics();
			objectTranslator.Push(L, lastTactics);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTacticsType_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			ECameraType tacticsType = CameraManager.GetTacticsType();
			objectTranslator.Push(L, tacticsType);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTacticsByCamera_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<ICinemachineCamera>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				ICinemachineCamera cinemachine = (ICinemachineCamera)objectTranslator.GetObject(L, 1, typeof(ICinemachineCamera));
				bool isForce = LuaRef.lua_toboolean(L, 2);
				NewCameraTacticsBase tacticsByCamera = CameraManager.GetTacticsByCamera(cinemachine, isForce);
				objectTranslator.Push(L, tacticsByCamera);
				return 1;
			}
			if (num == 1 && objectTranslator.Assignable<ICinemachineCamera>(L, 1))
			{
				NewCameraTacticsBase tacticsByCamera2 = CameraManager.GetTacticsByCamera((ICinemachineCamera)objectTranslator.GetObject(L, 1, typeof(ICinemachineCamera)));
				objectTranslator.Push(L, tacticsByCamera2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.GetTacticsByCamera!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCurrentCamera_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineVirtualCameraBase currentCamera = CameraManager.GetCurrentCamera();
			objectTranslator.Push(L, currentCamera);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCameraBusy_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = CameraManager.IsCameraBusy();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsBattleCamera_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECameraType v);
			bool value = CameraManager.IsBattleCamera(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCurrentCamera_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECameraType v);
			bool value = CameraManager.IsCurrentCamera(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBrainBlendStyle_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				CameraManager.SetBrainBlendStyle(LuaRef.xlua_tointeger(L, 1));
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<CinemachineBlendDefinition.Style>(L, 1))
			{
				objectTranslator.Get(L, 1, out CinemachineBlendDefinition.Style v);
				CameraManager.SetBrainBlendStyle(v);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.SetBrainBlendStyle!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBrainBlendTime_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetBrainBlendTime((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBrainBlendCurve_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetBrainBlendCurve((AnimationCurve)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(AnimationCurve)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AccelerateCurrentBlend(IntPtr L)
	{
		try
		{
			CameraManager cameraManager = (CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float fastForwardSeconds = (float)LuaRef.lua_tonumber(L, 2);
			cameraManager.AccelerateCurrentBlend(fastForwardSeconds);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CopyCameraParam_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 6 && objectTranslator.Assignable<ECameraType>(L, 1) && objectTranslator.Assignable<ECameraType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 6))
			{
				objectTranslator.Get(L, 1, out ECameraType v);
				objectTranslator.Get(L, 2, out ECameraType v2);
				bool onlyPov = LuaRef.lua_toboolean(L, 3);
				bool copyDefaultParam = LuaRef.lua_toboolean(L, 4);
				bool copyPosition = LuaRef.lua_toboolean(L, 5);
				bool useDefaultParamFov = LuaRef.lua_toboolean(L, 6);
				bool value = CameraManager.CopyCameraParam(v, v2, onlyPov, copyDefaultParam, copyPosition, useDefaultParamFov);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 5 && objectTranslator.Assignable<ECameraType>(L, 1) && objectTranslator.Assignable<ECameraType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 5))
			{
				objectTranslator.Get(L, 1, out ECameraType v3);
				objectTranslator.Get(L, 2, out ECameraType v4);
				bool onlyPov2 = LuaRef.lua_toboolean(L, 3);
				bool copyDefaultParam2 = LuaRef.lua_toboolean(L, 4);
				bool copyPosition2 = LuaRef.lua_toboolean(L, 5);
				bool value2 = CameraManager.CopyCameraParam(v3, v4, onlyPov2, copyDefaultParam2, copyPosition2);
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
			if (num == 4 && objectTranslator.Assignable<ECameraType>(L, 1) && objectTranslator.Assignable<ECameraType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				objectTranslator.Get(L, 1, out ECameraType v5);
				objectTranslator.Get(L, 2, out ECameraType v6);
				bool onlyPov3 = LuaRef.lua_toboolean(L, 3);
				bool copyDefaultParam3 = LuaRef.lua_toboolean(L, 4);
				bool value3 = CameraManager.CopyCameraParam(v5, v6, onlyPov3, copyDefaultParam3);
				LuaRef.lua_pushboolean(L, value3);
				return 1;
			}
			if (num == 3 && objectTranslator.Assignable<ECameraType>(L, 1) && objectTranslator.Assignable<ECameraType>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out ECameraType v7);
				objectTranslator.Get(L, 2, out ECameraType v8);
				bool onlyPov4 = LuaRef.lua_toboolean(L, 3);
				bool value4 = CameraManager.CopyCameraParam(v7, v8, onlyPov4);
				LuaRef.lua_pushboolean(L, value4);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.CopyCameraParam!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFollowTarget_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetFollowTarget((Transform)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(Transform)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCustomFollowPosition_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			objectTranslator.Get(L, 1, out Vector3 val);
			objectTranslator.Get(L, 2, out Quaternion val2);
			CameraManager.SetCustomFollowPosition(val, val2);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLookAtFollowLerpSpeed_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetLookAtFollowLerpSpeed((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetSoftZoneHeight_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				float height = (float)LuaRef.lua_tonumber(L, 1);
				bool reset = LuaRef.lua_toboolean(L, 2);
				CameraManager.SetSoftZoneHeight(height, reset);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 1))
			{
				CameraManager.SetSoftZoneHeight((float)LuaRef.lua_tonumber(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.SetSoftZoneHeight!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHaveCameraEffect_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetHaveCameraEffect(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BirdViewRotateEaseToInitial_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.BirdViewRotateEaseToInitial();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_BirdViewRotateEaseToBest_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.BirdViewRotateEaseToBest();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraForbidInput_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			bool forbid = LuaRef.lua_toboolean(L, 1);
			objectTranslator.Get(L, 2, out CameraForbidInputReason v);
			CameraManager.SetCameraForbidInput(forbid, v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetControlCameraWithMouse_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && objectTranslator.Assignable<CameraForbidInputReason>(L, 2))
			{
				bool value = LuaRef.lua_toboolean(L, 1);
				objectTranslator.Get(L, 2, out CameraForbidInputReason v);
				CameraManager.SetControlCameraWithMouse(value, v);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				CameraManager.SetControlCameraWithMouse(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.SetControlCameraWithMouse!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUpdateIntervalFrame_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetUpdateIntervalFrame((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCollisionIntervalFrame_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetCollisionIntervalFrame((float)LuaRef.lua_tonumber(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCameraAxisInput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraManager cameraManager = (CameraManager)objectTranslator.FastGetCSObj(L, 1);
			ICinemachineCamera vcam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
			int axis = LuaRef.xlua_tointeger(L, 3);
			float axisValue = (float)LuaRef.lua_tonumber(L, 4);
			cameraManager.OnCameraAxisInput(vcam, axis, axisValue);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_OnCharacterMoveChanged(IntPtr L)
	{
		try
		{
			CameraManager cameraManager = (CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isMoving = LuaRef.lua_toboolean(L, 2);
			cameraManager.OnCharacterMoveChanged(isMoving);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddOverMoveCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraManager cameraManager = (CameraManager)objectTranslator.FastGetCSObj(L, 1);
			ICinemachineCamera vcam = (ICinemachineCamera)objectTranslator.GetObject(L, 2, typeof(ICinemachineCamera));
			cameraManager.AddOverMoveCamera(vcam);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_HasOverMoveCamera(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraManager cameraManager = (CameraManager)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<CinemachineBlend>(L, 2))
			{
				CinemachineBlend blend = (CinemachineBlend)objectTranslator.GetObject(L, 2, typeof(CinemachineBlend));
				bool value = cameraManager.HasOverMoveCamera(blend);
				LuaRef.lua_pushboolean(L, value);
				return 1;
			}
			if (num == 1)
			{
				bool value2 = cameraManager.HasOverMoveCamera();
				LuaRef.lua_pushboolean(L, value2);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.HasOverMoveCamera!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearOverMoveCamera(IntPtr L)
	{
		try
		{
			((CameraManager)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearOverMoveCamera();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCursor_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetCursor(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetVirtualCursor_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetVirtualCursor(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCurSorState_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out CursorLockMode v);
			CameraManager.SetCurSorState(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMainCameraClearFlags_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out CameraClearFlags val);
			CameraManager.SetMainCameraClearFlags(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TrySetMainCameraState_xlua_st_(IntPtr L)
	{
		try
		{
			bool value = CameraManager.TrySetMainCameraState(LuaRef.lua_toboolean(L, 1));
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMainCameraState_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetMainCameraState(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMainCameraRenderState_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetMainCameraRenderState(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainCameraState_xlua_st_(IntPtr L)
	{
		try
		{
			bool mainCameraState = CameraManager.GetMainCameraState();
			LuaRef.lua_pushboolean(L, mainCameraState);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeCameraCullingMask_xlua_st_(IntPtr L)
	{
		try
		{
			int layer = LuaRef.xlua_tointeger(L, 1);
			bool resume = LuaRef.lua_toboolean(L, 2);
			CameraManager.ChangeCameraCullingMask(layer, resume);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetUIVisibleByCameraCulling_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetUIVisibleByCameraCulling(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ChangeUICameraProjection_xlua_st_(IntPtr L)
	{
		try
		{
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				bool orthographic = LuaRef.lua_toboolean(L, 1);
				int fov = LuaRef.xlua_tointeger(L, 2);
				CameraManager.ChangeUICameraProjection(orthographic, fov);
				return 0;
			}
			if (num == 1 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 1))
			{
				CameraManager.ChangeUICameraProjection(LuaRef.lua_toboolean(L, 1));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.ChangeUICameraProjection!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraFitForNarrowScreen_xlua_st_(IntPtr L)
	{
		try
		{
			float aspect = (float)LuaRef.lua_tonumber(L, 1);
			float shift = (float)LuaRef.lua_tonumber(L, 2);
			CameraManager.SetCameraFitForNarrowScreen(aspect, shift);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsCameraTypeDampingOverridden_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECameraType v);
			bool value = CameraManager.IsCameraTypeDampingOverridden(v);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetDampingOverride_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			CameraManager.SetDampingOverride(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CancelDampingOverride_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.CancelDampingOverride();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ApplyCameraCollider_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.ApplyCameraCollider((WorldCinemachineCollider)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(WorldCinemachineCollider)));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraColliderIsInFace_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetCameraColliderIsInFace(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraColliderEnableStatus_xlua_st_(IntPtr L)
	{
		try
		{
			bool cameraColliderEnableStatus = CameraManager.GetCameraColliderEnableStatus();
			LuaRef.lua_pushboolean(L, cameraColliderEnableStatus);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetCameraColliderEnableStatus_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetCameraColliderEnableStatus(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetWorldCameraColliderEnable_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.SetWorldCameraColliderEnable(LuaRef.lua_toboolean(L, 1));
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCameraNode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject cameraNode = CameraManager.GetCameraNode();
			objectTranslator.Push(L, cameraNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLookAtNode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject lookAtNode = CameraManager.GetLookAtNode();
			objectTranslator.Push(L, lookAtNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFollowNode_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			GameObject followNode = CameraManager.GetFollowNode();
			objectTranslator.Push(L, followNode);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFollowTransform_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Transform followTransform = CameraManager.GetFollowTransform();
			objectTranslator.Push(L, followTransform);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnterBattle_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.EnterBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ExitBattle_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.ExitBattle();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMainCameraBrain_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
			objectTranslator.Push(L, mainCameraBrain);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetCriAtomListener_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CriAtomListener criAtomListener = CameraManager.GetCriAtomListener();
			objectTranslator.Push(L, criAtomListener);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ClearActivityMessage_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.ClearActivityMessage();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetTacticsList_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			List<NewCameraTacticsBase> tacticsList = CameraManager.GetTacticsList();
			objectTranslator.Push(L, tacticsList);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetActivityMessage_xlua_st_(IntPtr L)
	{
		try
		{
			string activityMessage = CameraManager.GetActivityMessage();
			Lua.lua_pushstring(L, activityMessage);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetFixedFollow_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CameraFixedFollow fixedFollow = CameraManager.GetFixedFollow();
			objectTranslator.Push(L, fixedFollow);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ActivateTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<ECameraType>(L, 1) && objectTranslator.Assignable<CinemachineBlendDefinition.Style>(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out ECameraType v);
				objectTranslator.Get(L, 2, out CinemachineBlendDefinition.Style v2);
				int blendDurationMs = LuaRef.xlua_tointeger(L, 3);
				CameraManager.ActivateTactics(v, v2, blendDurationMs);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<ECameraType>(L, 1) && objectTranslator.Assignable<CinemachineBlendDefinition.Style>(L, 2))
			{
				objectTranslator.Get(L, 1, out ECameraType v3);
				objectTranslator.Get(L, 2, out CinemachineBlendDefinition.Style v4);
				CameraManager.ActivateTactics(v3, v4);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<ECameraType>(L, 1))
			{
				objectTranslator.Get(L, 1, out ECameraType v5);
				CameraManager.ActivateTactics(v5);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.ActivateTactics!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DeactivateTactics_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECameraType v);
			CameraManager.DeactivateTactics(v);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayCreateVirtualPoint_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				objectTranslator.Get(L, 1, out Vector3 val);
				objectTranslator.Get(L, 2, out Vector3 val2);
				bool immediate = LuaRef.lua_toboolean(L, 3);
				CameraManager.PlayCreateVirtualPoint(val, val2, immediate);
				return 0;
			}
			if (num == 2 && objectTranslator.Assignable<Vector3>(L, 1) && objectTranslator.Assignable<Vector3>(L, 2))
			{
				objectTranslator.Get(L, 1, out Vector3 val3);
				objectTranslator.Get(L, 2, out Vector3 val4);
				CameraManager.PlayCreateVirtualPoint(val3, val4);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Vector3>(L, 1))
			{
				objectTranslator.Get(L, 1, out Vector3 val5);
				CameraManager.PlayCreateVirtualPoint(val5);
				return 0;
			}
			if (num == 0)
			{
				CameraManager.PlayCreateVirtualPoint();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.PlayCreateVirtualPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayBindTarget_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<Transform>(L, 1) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				Transform target = (Transform)objectTranslator.GetObject(L, 1, typeof(Transform));
				bool immediate = LuaRef.lua_toboolean(L, 2);
				CameraManager.PlayBindTarget(target, immediate);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<Transform>(L, 1))
			{
				CameraManager.PlayBindTarget((Transform)objectTranslator.GetObject(L, 1, typeof(Transform)));
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.PlayBindTarget!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayUpdateCameraStateImmediately_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.PlayUpdateCameraStateImmediately();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlaySetBlend_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && objectTranslator.Assignable<CinemachineBlendDefinition.Style>(L, 1) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 2))
			{
				objectTranslator.Get(L, 1, out CinemachineBlendDefinition.Style v);
				int duration = LuaRef.xlua_tointeger(L, 2);
				CameraManager.PlaySetBlend(v, duration);
				return 0;
			}
			if (num == 1 && objectTranslator.Assignable<CinemachineBlendDefinition.Style>(L, 1))
			{
				objectTranslator.Get(L, 1, out CinemachineBlendDefinition.Style v2);
				CameraManager.PlaySetBlend(v2);
				return 0;
			}
			if (num == 0)
			{
				CameraManager.PlaySetBlend();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Framework.Managers.CameraManager.PlaySetBlend!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayChangeCamDistance_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			CameraManager.PlayChangeCamDistance(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayChangeCamDistanceWithSensitivity_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out Vector3 val);
			CameraManager.PlayChangeCamDistanceWithSensitivity(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayCopyCameraParam_xlua_st_(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Get(L, 1, out ECameraType v);
			bool onlyPOV = LuaRef.lua_toboolean(L, 2);
			bool copyDefaultParam = LuaRef.lua_toboolean(L, 3);
			bool copyPosition = LuaRef.lua_toboolean(L, 4);
			CameraManager.PlayCopyCameraParam(v, onlyPOV, copyDefaultParam, copyPosition);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PlayLoadCameraSpeed_xlua_st_(IntPtr L)
	{
		try
		{
			CameraManager.PlayLoadCameraSpeed();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainCamera(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CameraManager.mainCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mainCameraData(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CameraManager.mainCameraData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiCamera(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CameraManager.uiCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lightCullingCamera(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CameraManager.lightCullingCamera);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiCameraData(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CameraManager.uiCameraData);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_syncEditorView(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.syncEditorView);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_openDebugLog(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.openDebugLog);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isControlWithMouse(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.isControlWithMouse);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_showCursor(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.showCursor);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isPassiveSwitchExit(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.isPassiveSwitchExit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreCameraShake(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.ignoreCameraShake);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_OpenCameraDirectionAssist(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.OpenCameraDirectionAssist);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsBlending(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.IsBlending);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_canScaleView(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.canScaleView);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtLerpSpeed(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushnumber(L, CameraManager.lookAtLerpSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_haveCameraEffectCount(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.haveCameraEffectCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_globalConfig(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CameraManager.globalConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_huizhengFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.huizhengFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.timelineFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_herotimelineFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.herotimelineFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pettimelineFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.pettimelineFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchFovTimelineFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.switchFovTimelineFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petZhihuiFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.petZhihuiFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_breakFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.breakFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_resetFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.resetFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petTogetherSkillFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.petTogetherSkillFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bossParametersFinalIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.bossParametersFinalIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IsDampingOverridden(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.IsDampingOverridden);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_HasActivityMessage(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.HasActivityMessage);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_ignoreCameraShakeCount(IntPtr L)
	{
		try
		{
			LuaRef.xlua_pushinteger(L, CameraManager.ignoreCameraShakeCount);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_cameraSwicthStateHandler(IntPtr L)
	{
		try
		{
			ObjectTranslatorPool.Instance.Find(L).Push(L, CameraManager.cameraSwicthStateHandler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isNeedShowFace(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.isNeedShowFace);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uiCanScaleView(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.uiCanScaleView);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_worldCanScaleView(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.worldCanScaleView);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_debugIgnoreBirdViewMove(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.debugIgnoreBirdViewMove);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtCameraIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.lookAtCameraIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_huizhengIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.huizhengIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_timelineIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.timelineIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_herotimelineIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.herotimelineIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pettimelineIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.pettimelineIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petTogetherSkillIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.petTogetherSkillIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_switchFovTimelineIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.switchFovTimelineIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_petZhihuiIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.petZhihuiIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_breakIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.breakIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_resetIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.resetIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bossParametersIgnore(IntPtr L)
	{
		try
		{
			LuaRef.lua_pushboolean(L, CameraManager.bossParametersIgnore);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_syncEditorView(IntPtr L)
	{
		try
		{
			CameraManager.syncEditorView = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_openDebugLog(IntPtr L)
	{
		try
		{
			CameraManager.openDebugLog = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreCameraShake(IntPtr L)
	{
		try
		{
			CameraManager.ignoreCameraShake = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_OpenCameraDirectionAssist(IntPtr L)
	{
		try
		{
			CameraManager.OpenCameraDirectionAssist = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_ignoreCameraShakeCount(IntPtr L)
	{
		try
		{
			CameraManager.ignoreCameraShakeCount = LuaRef.xlua_tointeger(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_cameraSwicthStateHandler(IntPtr L)
	{
		try
		{
			CameraManager.cameraSwicthStateHandler = (EventListHandler<NewCameraTacticsBase, ECameraSwitchState>)ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, typeof(EventListHandler<NewCameraTacticsBase, ECameraSwitchState>));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isNeedShowFace(IntPtr L)
	{
		try
		{
			CameraManager.isNeedShowFace = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_uiCanScaleView(IntPtr L)
	{
		try
		{
			CameraManager.uiCanScaleView = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_worldCanScaleView(IntPtr L)
	{
		try
		{
			CameraManager.worldCanScaleView = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_debugIgnoreBirdViewMove(IntPtr L)
	{
		try
		{
			CameraManager.debugIgnoreBirdViewMove = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookAtCameraIgnore(IntPtr L)
	{
		try
		{
			CameraManager.lookAtCameraIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_huizhengIgnore(IntPtr L)
	{
		try
		{
			CameraManager.huizhengIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_timelineIgnore(IntPtr L)
	{
		try
		{
			CameraManager.timelineIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_herotimelineIgnore(IntPtr L)
	{
		try
		{
			CameraManager.herotimelineIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_pettimelineIgnore(IntPtr L)
	{
		try
		{
			CameraManager.pettimelineIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petTogetherSkillIgnore(IntPtr L)
	{
		try
		{
			CameraManager.petTogetherSkillIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_switchFovTimelineIgnore(IntPtr L)
	{
		try
		{
			CameraManager.switchFovTimelineIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_petZhihuiIgnore(IntPtr L)
	{
		try
		{
			CameraManager.petZhihuiIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_breakIgnore(IntPtr L)
	{
		try
		{
			CameraManager.breakIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_resetIgnore(IntPtr L)
	{
		try
		{
			CameraManager.resetIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bossParametersIgnore(IntPtr L)
	{
		try
		{
			CameraManager.bossParametersIgnore = LuaRef.lua_toboolean(L, 1);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}
}
