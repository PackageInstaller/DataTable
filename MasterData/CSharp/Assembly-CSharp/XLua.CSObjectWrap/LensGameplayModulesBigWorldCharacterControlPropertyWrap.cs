using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Lens.Gameplay.Utility.LookAt.FinalIK;
using UnityEngine;
using XLua.LuaDLL;

namespace XLua.CSObjectWrap;

public class LensGameplayModulesBigWorldCharacterControlPropertyWrap
{
	public static void __Register(IntPtr L)
	{
		ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
		Type typeFromHandle = typeof(CharacterControlProperty);
		Utils.BeginObjectRegister(typeFromHandle, L, translator, 0, 55, 106, 34);
		Utils.RegisterFunc(L, -3, "SetRotationRate", _m_SetRotationRate);
		Utils.RegisterFunc(L, -3, "SetLowSpeedRotationRate", _m_SetLowSpeedRotationRate);
		Utils.RegisterFunc(L, -3, "SetMass", _m_SetMass);
		Utils.RegisterFunc(L, -3, "SetGravity", _m_SetGravity);
		Utils.RegisterFunc(L, -3, "SetImpartPlatformMovement", _m_SetImpartPlatformMovement);
		Utils.RegisterFunc(L, -3, "SetImpartPlatformRotation", _m_SetImpartPlatformRotation);
		Utils.RegisterFunc(L, -3, "SetImpartPlatformVelocity", _m_SetImpartPlatformVelocity);
		Utils.RegisterFunc(L, -3, "GetMovementDirection", _m_GetMovementDirection);
		Utils.RegisterFunc(L, -3, "SetMovementDirection", _m_SetMovementDirection);
		Utils.RegisterFunc(L, -3, "IsGrounded", _m_IsGrounded);
		Utils.RegisterFunc(L, -3, "IsRealGrounded", _m_IsRealGrounded);
		Utils.RegisterFunc(L, -3, "IsOnGround", _m_IsOnGround);
		Utils.RegisterFunc(L, -3, "AddYawInput", _m_AddYawInput);
		Utils.RegisterFunc(L, -3, "AddPitchInput", _m_AddPitchInput);
		Utils.RegisterFunc(L, -3, "AddRollInput", _m_AddRollInput);
		Utils.RegisterFunc(L, -3, "GetGravityDirection", _m_GetGravityDirection);
		Utils.RegisterFunc(L, -3, "EnableGravity", _m_EnableGravity);
		Utils.RegisterFunc(L, -3, "EnableMovement", _m_EnableMovement);
		Utils.RegisterFunc(L, -3, "PreRemoteEnableMovement", _m_PreRemoteEnableMovement);
		Utils.RegisterFunc(L, -3, "GetGravityVector", _m_GetGravityVector);
		Utils.RegisterFunc(L, -3, "IsInWater", _m_IsInWater);
		Utils.RegisterFunc(L, -3, "PreCheckSwimming", _m_PreCheckSwimming);
		Utils.RegisterFunc(L, -3, "MinSwimmingDepth", _m_MinSwimmingDepth);
		Utils.RegisterFunc(L, -3, "CanSwimming", _m_CanSwimming);
		Utils.RegisterFunc(L, -3, "ImmersionDepth", _m_ImmersionDepth);
		Utils.RegisterFunc(L, -3, "CheckPositionHeight", _m_CheckPositionHeight);
		Utils.RegisterFunc(L, -3, "SetFlyWaterCheck", _m_SetFlyWaterCheck);
		Utils.RegisterFunc(L, -3, "RideFlyVelocity", _m_RideFlyVelocity);
		Utils.RegisterFunc(L, -3, "SetMoveAxis", _m_SetMoveAxis);
		Utils.RegisterFunc(L, -3, "C2LGetOffMount", _m_C2LGetOffMount);
		Utils.RegisterFunc(L, -3, "C2LGetOffMountReset", _m_C2LGetOffMountReset);
		Utils.RegisterFunc(L, -3, "OnReset", _m_OnReset);
		Utils.RegisterFunc(L, -3, "IKPropertyInit", _m_IKPropertyInit);
		Utils.RegisterFunc(L, -3, "SetLookAtIkAngle", _m_SetLookAtIkAngle);
		Utils.RegisterFunc(L, -3, "SetLookAtIkPoint", _m_SetLookAtIkPoint);
		Utils.RegisterFunc(L, -3, "SetRemoteLookAtUuid", _m_SetRemoteLookAtUuid);
		Utils.RegisterFunc(L, -3, "SetRemoteLookAtPoint", _m_SetRemoteLookAtPoint);
		Utils.RegisterFunc(L, -3, "ResetLookAtIkPoint", _m_ResetLookAtIkPoint);
		Utils.RegisterFunc(L, -3, "SetIsLookAtMainCamera", _m_SetIsLookAtMainCamera);
		Utils.RegisterFunc(L, -3, "SetForwardIKPoint", _m_SetForwardIKPoint);
		Utils.RegisterFunc(L, -3, "SetLookAtControllerEnable", _m_SetLookAtControllerEnable);
		Utils.RegisterFunc(L, -3, "GetLookAtControllerEnable", _m_GetLookAtControllerEnable);
		Utils.RegisterFunc(L, -3, "RideStateLookAtIK", _m_RideStateLookAtIK);
		Utils.RegisterFunc(L, -3, "SetBodyWeight", _m_SetBodyWeight);
		Utils.RegisterFunc(L, -3, "SetHeadWeight", _m_SetHeadWeight);
		Utils.RegisterFunc(L, -3, "GetForwardIKPoint", _m_GetForwardIKPoint);
		Utils.RegisterFunc(L, -3, "ResetForwardIKPoint", _m_ResetForwardIKPoint);
		Utils.RegisterFunc(L, -3, "DestroyForwardIKPoint", _m_DestroyForwardIKPoint);
		Utils.RegisterFunc(L, -3, "AddPostUpdate", _m_AddPostUpdate);
		Utils.RegisterFunc(L, -3, "RemovePostUpdate", _m_RemovePostUpdate);
		Utils.RegisterFunc(L, -3, "EnableIK", _m_EnableIK);
		Utils.RegisterFunc(L, -3, "DisableIK", _m_DisableIK);
		Utils.RegisterFunc(L, -3, "TryEnableIK", _m_TryEnableIK);
		Utils.RegisterFunc(L, -3, "PhysicsVolumeChanged", _e_PhysicsVolumeChanged);
		Utils.RegisterFunc(L, -2, "bakeAnimationConfig", _g_get_bakeAnimationConfig);
		Utils.RegisterFunc(L, -2, "rotationRate", _g_get_rotationRate);
		Utils.RegisterFunc(L, -2, "lowSpeedRotationRate", _g_get_lowSpeedRotationRate);
		Utils.RegisterFunc(L, -2, "mass", _g_get_mass);
		Utils.RegisterFunc(L, -2, "gravity", _g_get_gravity);
		Utils.RegisterFunc(L, -2, "rotationResetRate", _g_get_rotationResetRate);
		Utils.RegisterFunc(L, -2, "fastRunTurnBackRotationRate", _g_get_fastRunTurnBackRotationRate);
		Utils.RegisterFunc(L, -2, "fastRunTurnBackLockRotateTime", _g_get_fastRunTurnBackLockRotateTime);
		Utils.RegisterFunc(L, -2, "evadeBackTurnFastRunRotateTime", _g_get_evadeBackTurnFastRunRotateTime);
		Utils.RegisterFunc(L, -2, "animRotationAngleRate", _g_get_animRotationAngleRate);
		Utils.RegisterFunc(L, -2, "fastRunSwitchTime", _g_get_fastRunSwitchTime);
		Utils.RegisterFunc(L, -2, "evadeKeyPressTime", _g_get_evadeKeyPressTime);
		Utils.RegisterFunc(L, -2, "slopeLimit", _g_get_slopeLimit);
		Utils.RegisterFunc(L, -2, "stepOffset", _g_get_stepOffset);
		Utils.RegisterFunc(L, -2, "perchOffset", _g_get_perchOffset);
		Utils.RegisterFunc(L, -2, "slideMaxDisplacementWithUnit", _g_get_slideMaxDisplacementWithUnit);
		Utils.RegisterFunc(L, -2, "slideMaxDisplacementWithWall", _g_get_slideMaxDisplacementWithWall);
		Utils.RegisterFunc(L, -2, "remoteEvadeFastRun", _g_get_remoteEvadeFastRun);
		Utils.RegisterFunc(L, -2, "kiboBreakHitCurve", _g_get_kiboBreakHitCurve);
		Utils.RegisterFunc(L, -2, "breakHitCurveAffectUnits", _g_get_breakHitCurveAffectUnits);
		Utils.RegisterFunc(L, -2, "runningSpeedDelta", _g_get_runningSpeedDelta);
		Utils.RegisterFunc(L, -2, "slopRotationAngle", _g_get_slopRotationAngle);
		Utils.RegisterFunc(L, -2, "animRotationLimitAngle", _g_get_animRotationLimitAngle);
		Utils.RegisterFunc(L, -2, "minAnalogWalkSpeed", _g_get_minAnalogWalkSpeed);
		Utils.RegisterFunc(L, -2, "maxAcceleration", _g_get_maxAcceleration);
		Utils.RegisterFunc(L, -2, "brakingDecelerationWalking", _g_get_brakingDecelerationWalking);
		Utils.RegisterFunc(L, -2, "maxFallSpeed", _g_get_maxFallSpeed);
		Utils.RegisterFunc(L, -2, "brakingDecelerationFalling", _g_get_brakingDecelerationFalling);
		Utils.RegisterFunc(L, -2, "fallingLateralFriction", _g_get_fallingLateralFriction);
		Utils.RegisterFunc(L, -2, "airControl", _g_get_airControl);
		Utils.RegisterFunc(L, -2, "turnAngle", _g_get_turnAngle);
		Utils.RegisterFunc(L, -2, "obstacleCrossMaxInputAngle", _g_get_obstacleCrossMaxInputAngle);
		Utils.RegisterFunc(L, -2, "minObstacleHeight", _g_get_minObstacleHeight);
		Utils.RegisterFunc(L, -2, "maxObstacleHeight", _g_get_maxObstacleHeight);
		Utils.RegisterFunc(L, -2, "maxSurfaceHeightDifference", _g_get_maxSurfaceHeightDifference);
		Utils.RegisterFunc(L, -2, "baseObstacleHeight", _g_get_baseObstacleHeight);
		Utils.RegisterFunc(L, -2, "obstacleCrossingMinScale", _g_get_obstacleCrossingMinScale);
		Utils.RegisterFunc(L, -2, "obstacleCrossingMaxScale", _g_get_obstacleCrossingMaxScale);
		Utils.RegisterFunc(L, -2, "obstacleCheckForwardDistance", _g_get_obstacleCheckForwardDistance);
		Utils.RegisterFunc(L, -2, "obstacleCheckInJumpDelayTime", _g_get_obstacleCheckInJumpDelayTime);
		Utils.RegisterFunc(L, -2, "obstacleCheckInDoubleJumpDelayTime", _g_get_obstacleCheckInDoubleJumpDelayTime);
		Utils.RegisterFunc(L, -2, "obstacleCanDoubleJumpDelayTime", _g_get_obstacleCanDoubleJumpDelayTime);
		Utils.RegisterFunc(L, -2, "maxStepCurve", _g_get_maxStepCurve);
		Utils.RegisterFunc(L, -2, "footSpeedCurve", _g_get_footSpeedCurve);
		Utils.RegisterFunc(L, -2, "pelvisWeightCurve", _g_get_pelvisWeightCurve);
		Utils.RegisterFunc(L, -2, "pelvisSpeedCureve", _g_get_pelvisSpeedCureve);
		Utils.RegisterFunc(L, -2, "runVelocityCurve", _g_get_runVelocityCurve);
		Utils.RegisterFunc(L, -2, "rotateVelocityCurve", _g_get_rotateVelocityCurve);
		Utils.RegisterFunc(L, -2, "impartPlatformMovement", _g_get_impartPlatformMovement);
		Utils.RegisterFunc(L, -2, "impartPlatformRotation", _g_get_impartPlatformRotation);
		Utils.RegisterFunc(L, -2, "impartPlatformVelocity", _g_get_impartPlatformVelocity);
		Utils.RegisterFunc(L, -2, "brakingDecelerationFlying", _g_get_brakingDecelerationFlying);
		Utils.RegisterFunc(L, -2, "flyRotationRate", _g_get_flyRotationRate);
		Utils.RegisterFunc(L, -2, "leaveSwimmingDepthRatio", _g_get_leaveSwimmingDepthRatio);
		Utils.RegisterFunc(L, -2, "brakingDecelerationSwimming", _g_get_brakingDecelerationSwimming);
		Utils.RegisterFunc(L, -2, "swimmingMaxAcceleration", _g_get_swimmingMaxAcceleration);
		Utils.RegisterFunc(L, -2, "buoyancy", _g_get_buoyancy);
		Utils.RegisterFunc(L, -2, "underWaterRatio", _g_get_underWaterRatio);
		Utils.RegisterFunc(L, -2, "swimmingDepthRatio", _g_get_swimmingDepthRatio);
		Utils.RegisterFunc(L, -2, "shallowWaterDepthRatio", _g_get_shallowWaterDepthRatio);
		Utils.RegisterFunc(L, -2, "swimTurnAngle", _g_get_swimTurnAngle);
		Utils.RegisterFunc(L, -2, "uphillMaxStep", _g_get_uphillMaxStep);
		Utils.RegisterFunc(L, -2, "downhillMaxStep", _g_get_downhillMaxStep);
		Utils.RegisterFunc(L, -2, "uphillPelvisWeight", _g_get_uphillPelvisWeight);
		Utils.RegisterFunc(L, -2, "downhillPelvisWeight", _g_get_downhillPelvisWeight);
		Utils.RegisterFunc(L, -2, "moveAxis", _g_get_moveAxis);
		Utils.RegisterFunc(L, -2, "flyWaterCheck", _g_get_flyWaterCheck);
		Utils.RegisterFunc(L, -2, "waterLevel", _g_get_waterLevel);
		Utils.RegisterFunc(L, -2, "waterNormal", _g_get_waterNormal);
		Utils.RegisterFunc(L, -2, "groundLevel", _g_get_groundLevel);
		Utils.RegisterFunc(L, -2, "waterDepth", _g_get_waterDepth);
		Utils.RegisterFunc(L, -2, "restrictMoveType", _g_get_restrictMoveType);
		Utils.RegisterFunc(L, -2, "mountSprintVelocityCurve", _g_get_mountSprintVelocityCurve);
		Utils.RegisterFunc(L, -2, "mountFlySprintVelocityCurve", _g_get_mountFlySprintVelocityCurve);
		Utils.RegisterFunc(L, -2, "mountRotateVelocityCurve", _g_get_mountRotateVelocityCurve);
		Utils.RegisterFunc(L, -2, "mountFlyRotateVelocityCurve", _g_get_mountFlyRotateVelocityCurve);
		Utils.RegisterFunc(L, -2, "maxWalkSpeed", _g_get_maxWalkSpeed);
		Utils.RegisterFunc(L, -2, "useRootMotion", _g_get_useRootMotion);
		Utils.RegisterFunc(L, -2, "applyGravity", _g_get_applyGravity);
		Utils.RegisterFunc(L, -2, "enableMovement", _g_get_enableMovement);
		Utils.RegisterFunc(L, -2, "preRemoteEnableMovement", _g_get_preRemoteEnableMovement);
		Utils.RegisterFunc(L, -2, "swim", _g_get_swim);
		Utils.RegisterFunc(L, -2, "speedRate", _g_get_speedRate);
		Utils.RegisterFunc(L, -2, "rotationInput", _g_get_rotationInput);
		Utils.RegisterFunc(L, -2, "mountSprintTransientTime", _g_get_mountSprintTransientTime);
		Utils.RegisterFunc(L, -2, "translateVelocity", _g_get_translateVelocity);
		Utils.RegisterFunc(L, -2, "obstacleCrossingHeightScale", _g_get_obstacleCrossingHeightScale);
		Utils.RegisterFunc(L, -2, "navmeshAgent", _g_get_navmeshAgent);
		Utils.RegisterFunc(L, -2, "jumpLateralSpeed", _g_get_jumpLateralSpeed);
		Utils.RegisterFunc(L, -2, "isInCollisionArea", _g_get_isInCollisionArea);
		Utils.RegisterFunc(L, -2, "fallingTime", _g_get_fallingTime);
		Utils.RegisterFunc(L, -2, "maxFlySpeed", _g_get_maxFlySpeed);
		Utils.RegisterFunc(L, -2, "flyingFriction", _g_get_flyingFriction);
		Utils.RegisterFunc(L, -2, "swimmingFriction", _g_get_swimmingFriction);
		Utils.RegisterFunc(L, -2, "IgnoreRootCollider", _g_get_IgnoreRootCollider);
		Utils.RegisterFunc(L, -2, "groundIk", _g_get_groundIk);
		Utils.RegisterFunc(L, -2, "groundQuadrupedIk", _g_get_groundQuadrupedIk);
		Utils.RegisterFunc(L, -2, "lookAtController", _g_get_lookAtController);
		Utils.RegisterFunc(L, -2, "lookAtIK", _g_get_lookAtIK);
		Utils.RegisterFunc(L, -2, "headTran", _g_get_headTran);
		Utils.RegisterFunc(L, -2, "characterMovement", _g_get_characterMovement);
		Utils.RegisterFunc(L, -2, "obstacleCrossingHighGround", _g_get_obstacleCrossingHighGround);
		Utils.RegisterFunc(L, -2, "walkSpeedScaler", _g_get_walkSpeedScaler);
		Utils.RegisterFunc(L, -2, "navigator", _g_get_navigator);
		Utils.RegisterFunc(L, -2, "lookAtEntityUUID", _g_get_lookAtEntityUUID);
		Utils.RegisterFunc(L, -2, "lookAtPoint", _g_get_lookAtPoint);
		Utils.RegisterFunc(L, -1, "bakeAnimationConfig", _s_set_bakeAnimationConfig);
		Utils.RegisterFunc(L, -1, "characterControlSo", _s_set_characterControlSo);
		Utils.RegisterFunc(L, -1, "remoteEvadeFastRun", _s_set_remoteEvadeFastRun);
		Utils.RegisterFunc(L, -1, "buoyancy", _s_set_buoyancy);
		Utils.RegisterFunc(L, -1, "waterLevel", _s_set_waterLevel);
		Utils.RegisterFunc(L, -1, "groundLevel", _s_set_groundLevel);
		Utils.RegisterFunc(L, -1, "waterDepth", _s_set_waterDepth);
		Utils.RegisterFunc(L, -1, "restrictMoveType", _s_set_restrictMoveType);
		Utils.RegisterFunc(L, -1, "mountSprintVelocityCurve", _s_set_mountSprintVelocityCurve);
		Utils.RegisterFunc(L, -1, "mountFlySprintVelocityCurve", _s_set_mountFlySprintVelocityCurve);
		Utils.RegisterFunc(L, -1, "mountRotateVelocityCurve", _s_set_mountRotateVelocityCurve);
		Utils.RegisterFunc(L, -1, "mountFlyRotateVelocityCurve", _s_set_mountFlyRotateVelocityCurve);
		Utils.RegisterFunc(L, -1, "maxWalkSpeed", _s_set_maxWalkSpeed);
		Utils.RegisterFunc(L, -1, "useRootMotion", _s_set_useRootMotion);
		Utils.RegisterFunc(L, -1, "applyGravity", _s_set_applyGravity);
		Utils.RegisterFunc(L, -1, "swim", _s_set_swim);
		Utils.RegisterFunc(L, -1, "speedRate", _s_set_speedRate);
		Utils.RegisterFunc(L, -1, "rotationInput", _s_set_rotationInput);
		Utils.RegisterFunc(L, -1, "mountSprintTransientTime", _s_set_mountSprintTransientTime);
		Utils.RegisterFunc(L, -1, "translateVelocity", _s_set_translateVelocity);
		Utils.RegisterFunc(L, -1, "obstacleCrossingHeightScale", _s_set_obstacleCrossingHeightScale);
		Utils.RegisterFunc(L, -1, "navmeshAgent", _s_set_navmeshAgent);
		Utils.RegisterFunc(L, -1, "isGroundedFromServer", _s_set_isGroundedFromServer);
		Utils.RegisterFunc(L, -1, "isRealGroundedFromServer", _s_set_isRealGroundedFromServer);
		Utils.RegisterFunc(L, -1, "jumpLateralSpeed", _s_set_jumpLateralSpeed);
		Utils.RegisterFunc(L, -1, "isInCollisionArea", _s_set_isInCollisionArea);
		Utils.RegisterFunc(L, -1, "IgnoreRootCollider", _s_set_IgnoreRootCollider);
		Utils.RegisterFunc(L, -1, "headTran", _s_set_headTran);
		Utils.RegisterFunc(L, -1, "characterMovement", _s_set_characterMovement);
		Utils.RegisterFunc(L, -1, "obstacleCrossingHighGround", _s_set_obstacleCrossingHighGround);
		Utils.RegisterFunc(L, -1, "walkSpeedScaler", _s_set_walkSpeedScaler);
		Utils.RegisterFunc(L, -1, "navigator", _s_set_navigator);
		Utils.RegisterFunc(L, -1, "lookAtEntityUUID", _s_set_lookAtEntityUUID);
		Utils.RegisterFunc(L, -1, "lookAtPoint", _s_set_lookAtPoint);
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
				CharacterControlProperty o = new CharacterControlProperty();
				objectTranslator.Push(L, o);
				return 1;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty constructor!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRotationRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool enable = LuaRef.lua_toboolean(L, 2);
				float value = (float)LuaRef.lua_tonumber(L, 3);
				characterControlProperty.SetRotationRate(enable, value);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool enable2 = LuaRef.lua_toboolean(L, 2);
				characterControlProperty.SetRotationRate(enable2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.SetRotationRate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLowSpeedRotationRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool enable = LuaRef.lua_toboolean(L, 2);
				float value = (float)LuaRef.lua_tonumber(L, 3);
				characterControlProperty.SetLowSpeedRotationRate(enable, value);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool enable2 = LuaRef.lua_toboolean(L, 2);
				characterControlProperty.SetLowSpeedRotationRate(enable2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.SetLowSpeedRotationRate!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMass(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == LuaRef.lua_type(L, 3))
			{
				bool enable = LuaRef.lua_toboolean(L, 2);
				float value = (float)LuaRef.lua_tonumber(L, 3);
				characterControlProperty.SetMass(enable, value);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool enable2 = LuaRef.lua_toboolean(L, 2);
				characterControlProperty.SetMass(enable2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.SetMass!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetGravity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			objectTranslator.Get(L, 3, out Vector3 val);
			characterControlProperty.SetGravity(enable, val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetImpartPlatformMovement(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				bool enable = LuaRef.lua_toboolean(L, 2);
				bool value = LuaRef.lua_toboolean(L, 3);
				characterControlProperty.SetImpartPlatformMovement(enable, value);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool enable2 = LuaRef.lua_toboolean(L, 2);
				characterControlProperty.SetImpartPlatformMovement(enable2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.SetImpartPlatformMovement!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetImpartPlatformRotation(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				bool enable = LuaRef.lua_toboolean(L, 2);
				bool value = LuaRef.lua_toboolean(L, 3);
				characterControlProperty.SetImpartPlatformRotation(enable, value);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool enable2 = LuaRef.lua_toboolean(L, 2);
				characterControlProperty.SetImpartPlatformRotation(enable2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.SetImpartPlatformRotation!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetImpartPlatformVelocity(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 3 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 3))
			{
				bool enable = LuaRef.lua_toboolean(L, 2);
				bool value = LuaRef.lua_toboolean(L, 3);
				characterControlProperty.SetImpartPlatformVelocity(enable, value);
				return 0;
			}
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool enable2 = LuaRef.lua_toboolean(L, 2);
				characterControlProperty.SetImpartPlatformVelocity(enable2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.SetImpartPlatformVelocity!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetMovementDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 movementDirection = ((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).GetMovementDirection();
			objectTranslator.PushUnityEngineVector3(L, movementDirection);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMovementDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			characterControlProperty.SetMovementDirection(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsGrounded(IntPtr L)
	{
		try
		{
			bool value = ((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsGrounded();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsRealGrounded(IntPtr L)
	{
		try
		{
			bool value = ((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsRealGrounded();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsOnGround(IntPtr L)
	{
		try
		{
			bool value = ((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsOnGround();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddYawInput(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			characterControlProperty.AddYawInput(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPitchInput(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			characterControlProperty.AddPitchInput(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddRollInput(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float value = (float)LuaRef.lua_tonumber(L, 2);
			characterControlProperty.AddRollInput(value);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGravityDirection(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 gravityDirection = ((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).GetGravityDirection();
			objectTranslator.PushUnityEngineVector3(L, gravityDirection);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableGravity(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			characterControlProperty.EnableGravity(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableMovement(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			characterControlProperty.EnableMovement(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreRemoteEnableMovement(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool enable = LuaRef.lua_toboolean(L, 2);
			characterControlProperty.PreRemoteEnableMovement(enable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetGravityVector(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			Vector3 gravityVector = ((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).GetGravityVector();
			objectTranslator.PushUnityEngineVector3(L, gravityVector);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IsInWater(IntPtr L)
	{
		try
		{
			bool value = ((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IsInWater();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_PreCheckSwimming(IntPtr L)
	{
		try
		{
			bool value = ((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).PreCheckSwimming();
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_MinSwimmingDepth(IntPtr L)
	{
		try
		{
			float num = ((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).MinSwimmingDepth();
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CanSwimming(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			bool value = characterControlProperty.CanSwimming(val);
			LuaRef.lua_pushboolean(L, value);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ImmersionDepth(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			float num = characterControlProperty.ImmersionDepth(val);
			LuaRef.lua_pushnumber(L, num);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_CheckPositionHeight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out Vector3 val);
				bool force = LuaRef.lua_toboolean(L, 4);
				characterControlProperty.CheckPositionHeight(entity, val, force);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && objectTranslator.Assignable<Vector3>(L, 3))
			{
				EntityHandle entity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				objectTranslator.Get(L, 3, out Vector3 val2);
				characterControlProperty.CheckPositionHeight(entity2, val2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.CheckPositionHeight!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetFlyWaterCheck(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool flyWaterCheck = LuaRef.lua_toboolean(L, 2);
			characterControlProperty.SetFlyWaterCheck(flyWaterCheck);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RideFlyVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle handle = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			objectTranslator.Get(L, 3, out Vector3 val);
			Vector3 val2 = characterControlProperty.RideFlyVelocity(landOn: LuaRef.lua_toboolean(L, 4), handle: handle, submitVelocity: val);
			objectTranslator.PushUnityEngineVector3(L, val2);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetMoveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector2 val);
			characterControlProperty.SetMoveAxis(val);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_C2LGetOffMount(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).C2LGetOffMount();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_C2LGetOffMountReset(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).C2LGetOffMountReset();
			return 0;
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
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnReset();
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_IKPropertyInit(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle aliveEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			characterControlProperty.IKPropertyInit(aliveEntity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLookAtIkAngle(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			List<float> lookAtIkAngle = (List<float>)objectTranslator.GetObject(L, 2, typeof(List<float>));
			characterControlProperty.SetLookAtIkAngle(lookAtIkAngle);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLookAtIkPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 4 && objectTranslator.Assignable<EntityHandle>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING) && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 4))
			{
				EntityHandle lookAtEntity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				string lookAtPoint = Lua.lua_tostring(L, 3);
				bool remoteSync = LuaRef.lua_toboolean(L, 4);
				characterControlProperty.SetLookAtIkPoint(lookAtEntity, lookAtPoint, remoteSync);
				return 0;
			}
			if (num == 3 && objectTranslator.Assignable<EntityHandle>(L, 2) && (Lua.lua_isnil(L, 3) || LuaRef.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
			{
				EntityHandle lookAtEntity2 = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
				string lookAtPoint2 = Lua.lua_tostring(L, 3);
				characterControlProperty.SetLookAtIkPoint(lookAtEntity2, lookAtPoint2);
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.SetLookAtIkPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRemoteLookAtUuid(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			long remoteLookAtUuid = LuaRef.lua_toint64(L, 2);
			characterControlProperty.SetRemoteLookAtUuid(remoteLookAtUuid);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetRemoteLookAtPoint(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			string remoteLookAtPoint = Lua.lua_tostring(L, 2);
			characterControlProperty.SetRemoteLookAtPoint(remoteLookAtPoint);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetLookAtIkPoint(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			int num = LuaRef.lua_gettop(L);
			if (num == 2 && LuaTypes.LUA_TBOOLEAN == LuaRef.lua_type(L, 2))
			{
				bool remoteSync = LuaRef.lua_toboolean(L, 2);
				characterControlProperty.ResetLookAtIkPoint(remoteSync);
				return 0;
			}
			if (num == 1)
			{
				characterControlProperty.ResetLookAtIkPoint();
				return 0;
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.ResetLookAtIkPoint!");
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetIsLookAtMainCamera(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isLookAtMainCamera = LuaRef.lua_toboolean(L, 2);
			characterControlProperty.SetIsLookAtMainCamera(isLookAtMainCamera);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetForwardIKPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			Transform forwardIKPoint = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
			characterControlProperty.SetForwardIKPoint(forwardIKPoint);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetLookAtControllerEnable(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool lookAtControllerEnable = LuaRef.lua_toboolean(L, 2);
			characterControlProperty.SetLookAtControllerEnable(lookAtControllerEnable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetLookAtControllerEnable(IntPtr L)
	{
		try
		{
			bool lookAtControllerEnable = ((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetLookAtControllerEnable();
			LuaRef.lua_pushboolean(L, lookAtControllerEnable);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RideStateLookAtIK(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			bool isEnable = LuaRef.lua_toboolean(L, 2);
			characterControlProperty.RideStateLookAtIK(isEnable);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetBodyWeight(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float bodyWeight = (float)LuaRef.lua_tonumber(L, 2);
			characterControlProperty.SetBodyWeight(bodyWeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_SetHeadWeight(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			float headWeight = (float)LuaRef.lua_tonumber(L, 2);
			characterControlProperty.SetHeadWeight(headWeight);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_GetForwardIKPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			Transform forwardIKPoint = characterControlProperty.GetForwardIKPoint(entity);
			objectTranslator.Push(L, forwardIKPoint);
			return 1;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_ResetForwardIKPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			characterControlProperty.ResetForwardIKPoint(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DestroyForwardIKPoint(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			characterControlProperty.DestroyForwardIKPoint(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_AddPostUpdate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			IKSolver.UpdateDelegate action = objectTranslator.GetDelegate<IKSolver.UpdateDelegate>(L, 3);
			characterControlProperty.AddPostUpdate(entity, action);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_RemovePostUpdate(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			characterControlProperty.RemovePostUpdate(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_EnableIK(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			Transform lookTran = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
			characterControlProperty.EnableIK(entity, lookTran);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_DisableIK(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			characterControlProperty.DisableIK(entity);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _m_TryEnableIK(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			EntityHandle entity = (EntityHandle)objectTranslator.GetObject(L, 2, typeof(EntityHandle));
			Transform lookTran = (Transform)objectTranslator.GetObject(L, 3, typeof(Transform));
			characterControlProperty.TryEnableIK(entity, lookTran);
			return 0;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_bakeAnimationConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.bakeAnimationConfig);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotationRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.rotationRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lowSpeedRotationRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.lowSpeedRotationRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mass(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.mass);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_gravity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, characterControlProperty.gravity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotationResetRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.rotationResetRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fastRunTurnBackRotationRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.fastRunTurnBackRotationRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fastRunTurnBackLockRotateTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.fastRunTurnBackLockRotateTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_evadeBackTurnFastRunRotateTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.evadeBackTurnFastRunRotateTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animRotationAngleRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.animRotationAngleRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fastRunSwitchTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.fastRunSwitchTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_evadeKeyPressTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.evadeKeyPressTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slopeLimit(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.slopeLimit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_stepOffset(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.stepOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_perchOffset(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.perchOffset);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slideMaxDisplacementWithUnit(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.slideMaxDisplacementWithUnit);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slideMaxDisplacementWithWall(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.slideMaxDisplacementWithWall);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_remoteEvadeFastRun(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.remoteEvadeFastRun);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_kiboBreakHitCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.kiboBreakHitCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_breakHitCurveAffectUnits(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.breakHitCurveAffectUnits);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runningSpeedDelta(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.runningSpeedDelta);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_slopRotationAngle(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.slopRotationAngle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_animRotationLimitAngle(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.animRotationLimitAngle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_minAnalogWalkSpeed(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.minAnalogWalkSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxAcceleration(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.maxAcceleration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_brakingDecelerationWalking(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.brakingDecelerationWalking);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxFallSpeed(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.maxFallSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_brakingDecelerationFalling(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.brakingDecelerationFalling);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallingLateralFriction(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.fallingLateralFriction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_airControl(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.airControl);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_turnAngle(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.turnAngle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCrossMaxInputAngle(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCrossMaxInputAngle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_minObstacleHeight(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.minObstacleHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxObstacleHeight(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.maxObstacleHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxSurfaceHeightDifference(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.maxSurfaceHeightDifference);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_baseObstacleHeight(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.baseObstacleHeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCrossingMinScale(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCrossingMinScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCrossingMaxScale(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCrossingMaxScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCheckForwardDistance(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCheckForwardDistance);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCheckInJumpDelayTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCheckInJumpDelayTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCheckInDoubleJumpDelayTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCheckInDoubleJumpDelayTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCanDoubleJumpDelayTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCanDoubleJumpDelayTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxStepCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.maxStepCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_footSpeedCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.footSpeedCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pelvisWeightCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.pelvisWeightCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_pelvisSpeedCureve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.pelvisSpeedCureve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_runVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.runVelocityCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotateVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.rotateVelocityCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_impartPlatformMovement(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.impartPlatformMovement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_impartPlatformRotation(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.impartPlatformRotation);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_impartPlatformVelocity(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.impartPlatformVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_brakingDecelerationFlying(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.brakingDecelerationFlying);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flyRotationRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.flyRotationRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_leaveSwimmingDepthRatio(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.leaveSwimmingDepthRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_brakingDecelerationSwimming(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.brakingDecelerationSwimming);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_swimmingMaxAcceleration(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.swimmingMaxAcceleration);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_buoyancy(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.buoyancy);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_underWaterRatio(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.underWaterRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_swimmingDepthRatio(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.swimmingDepthRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_shallowWaterDepthRatio(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.shallowWaterDepthRatio);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_swimTurnAngle(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.swimTurnAngle);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uphillMaxStep(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.uphillMaxStep);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_downhillMaxStep(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.downhillMaxStep);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_uphillPelvisWeight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.uphillPelvisWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_downhillPelvisWeight(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.downhillPelvisWeight);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_moveAxis(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.moveAxis);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flyWaterCheck(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.flyWaterCheck);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterLevel(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.waterLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterNormal(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, characterControlProperty.waterNormal);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groundLevel(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.groundLevel);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_waterDepth(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.waterDepth);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_restrictMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.restrictMoveType);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountSprintVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.mountSprintVelocityCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountFlySprintVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.mountFlySprintVelocityCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountRotateVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.mountRotateVelocityCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountFlyRotateVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.mountFlyRotateVelocityCurve);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxWalkSpeed(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.maxWalkSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_useRootMotion(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.useRootMotion);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_applyGravity(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.applyGravity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_enableMovement(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.enableMovement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_preRemoteEnableMovement(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.preRemoteEnableMovement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_swim(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.swim);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_speedRate(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.speedRate);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_rotationInput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, characterControlProperty.rotationInput);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_mountSprintTransientTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.mountSprintTransientTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_translateVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushUnityEngineVector3(L, characterControlProperty.translateVelocity);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCrossingHeightScale(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.obstacleCrossingHeightScale);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_navmeshAgent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.navmeshAgent);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_jumpLateralSpeed(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.jumpLateralSpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_isInCollisionArea(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.isInCollisionArea);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_fallingTime(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.fallingTime);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_maxFlySpeed(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.maxFlySpeed);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_flyingFriction(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.flyingFriction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_swimmingFriction(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.swimmingFriction);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_IgnoreRootCollider(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.IgnoreRootCollider);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groundIk(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.groundIk);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_groundQuadrupedIk(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.groundQuadrupedIk);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtController(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.lookAtController);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtIK(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.lookAtIK);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_headTran(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.headTran);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_characterMovement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Push(L, characterControlProperty.characterMovement);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_obstacleCrossingHighGround(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushboolean(L, characterControlProperty.obstacleCrossingHighGround);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_walkSpeedScaler(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushnumber(L, characterControlProperty.walkSpeedScaler);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_navigator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.PushAny(L, characterControlProperty.navigator);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtEntityUUID(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			LuaRef.lua_pushuint64(L, characterControlProperty.lookAtEntityUUID);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _g_get_lookAtPoint(IntPtr L)
	{
		try
		{
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
			Lua.lua_pushstring(L, characterControlProperty.lookAtPoint);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 1;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_bakeAnimationConfig(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).bakeAnimationConfig = (StateBakeAnimationConfig)objectTranslator.GetObject(L, 2, typeof(StateBakeAnimationConfig));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_characterControlSo(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).characterControlSo = (CharacterControlSO)objectTranslator.GetObject(L, 2, typeof(CharacterControlSO));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_remoteEvadeFastRun(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).remoteEvadeFastRun = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_buoyancy(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).buoyancy = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waterLevel(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waterLevel = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_groundLevel(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).groundLevel = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_waterDepth(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).waterDepth = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_restrictMoveType(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out CharacterControlProperty.RestrictMoveType v);
			characterControlProperty.restrictMoveType = v;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountSprintVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).mountSprintVelocityCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountFlySprintVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).mountFlySprintVelocityCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountRotateVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).mountRotateVelocityCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountFlyRotateVelocityCurve(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).mountFlyRotateVelocityCurve = (AnimationCurve)objectTranslator.GetObject(L, 2, typeof(AnimationCurve));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_maxWalkSpeed(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).maxWalkSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_useRootMotion(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).useRootMotion = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_applyGravity(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).applyGravity = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_swim(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).swim = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_speedRate(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).speedRate = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_rotationInput(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			characterControlProperty.rotationInput = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_mountSprintTransientTime(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).mountSprintTransientTime = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_translateVelocity(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			objectTranslator.Get(L, 2, out Vector3 val);
			characterControlProperty.translateVelocity = val;
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_obstacleCrossingHeightScale(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).obstacleCrossingHeightScale = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_navmeshAgent(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).navmeshAgent = (NavMeshAgent)objectTranslator.GetObject(L, 2, typeof(NavMeshAgent));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isGroundedFromServer(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isGroundedFromServer = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isRealGroundedFromServer(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isRealGroundedFromServer = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_jumpLateralSpeed(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).jumpLateralSpeed = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_isInCollisionArea(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).isInCollisionArea = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_IgnoreRootCollider(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).IgnoreRootCollider = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_headTran(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).headTran = (Transform)objectTranslator.GetObject(L, 2, typeof(Transform));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_characterMovement(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).characterMovement = (CharacterMovement)objectTranslator.GetObject(L, 2, typeof(CharacterMovement));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_obstacleCrossingHighGround(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).obstacleCrossingHighGround = LuaRef.lua_toboolean(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_walkSpeedScaler(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).walkSpeedScaler = (float)LuaRef.lua_tonumber(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_navigator(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			((CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1)).navigator = (INavigator)objectTranslator.GetObject(L, 2, typeof(INavigator));
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookAtEntityUUID(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lookAtEntityUUID = LuaRef.lua_touint64(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _s_set_lookAtPoint(IntPtr L)
	{
		try
		{
			((CharacterControlProperty)ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).lookAtPoint = Lua.lua_tostring(L, 2);
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		return 0;
	}

	[MonoPInvokeCallback(typeof(lua_CSFunction))]
	private static int _e_PhysicsVolumeChanged(IntPtr L)
	{
		try
		{
			ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
			int num = LuaRef.lua_gettop(L);
			CharacterControlProperty characterControlProperty = (CharacterControlProperty)objectTranslator.FastGetCSObj(L, 1);
			CharacterControlProperty.PhysicsVolumeChangedEventHandler physicsVolumeChangedEventHandler = objectTranslator.GetDelegate<CharacterControlProperty.PhysicsVolumeChangedEventHandler>(L, 3);
			if (physicsVolumeChangedEventHandler == null)
			{
				return Lua.luaL_error(L, "#3 need Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.PhysicsVolumeChangedEventHandler!");
			}
			if (num == 3)
			{
				if (Lua.xlua_is_eq_str(L, 2, "+"))
				{
					characterControlProperty.PhysicsVolumeChanged += physicsVolumeChangedEventHandler;
					return 0;
				}
				if (Lua.xlua_is_eq_str(L, 2, "-"))
				{
					characterControlProperty.PhysicsVolumeChanged -= physicsVolumeChangedEventHandler;
					return 0;
				}
			}
		}
		catch (Exception ex)
		{
			return Lua.luaL_error(L, "c# exception:" + ex);
		}
		Lua.luaL_error(L, "invalid arguments to Lens.Gameplay.Modules.BigWorld.CharacterControlProperty.PhysicsVolumeChanged!");
		return 0;
	}
}
