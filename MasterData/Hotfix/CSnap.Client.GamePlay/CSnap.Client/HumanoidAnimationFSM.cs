using System;
using System.Collections.Generic;
using Animancer;
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class HumanoidAnimationFSM
{
	[Header("角色状态机参数")]
	public HumanoidFsmParameter Parameter = new HumanoidFsmParameter();

	[Header("BoneLeanController")]
	public BoneLeanController BoneLeanController;

	[Header("注册的Layer状态机列表")]
	private Dictionary<EAnimationLayerFSMType, IAnimationLayerFSM> LayerFSMs = new Dictionary<EAnimationLayerFSMType, IAnimationLayerFSM>(4);

	private EAnimDataUpdateType AnimDataUpdateType;

	private const float waitTime = 0.2f;

	public EAnimDataUpdateType mAnimDataUpdateType => AnimDataUpdateType;

	public void SetStateSyncMachineList(Dictionary<EAnimationLayerFSMType, IAnimationLayerFSM> _LayerFSMs)
	{
		LayerFSMs = _LayerFSMs;
	}

	public void AddStateSyncMachine(EAnimationLayerFSMType layerFsmType, IAnimationLayerFSM _LayerFSM)
	{
		LayerFSMs.Add(layerFsmType, _LayerFSM);
	}

	public IAnimationLayerFSM GetStateSyncMachine(EAnimationLayerFSMType layerFsmType)
	{
		LayerFSMs.TryGetValue(layerFsmType, out var value);
		return value;
	}

	public void Start(EAnimDataUpdateType animDataUpdateType, EAnimURO eAnimURO = EAnimURO.LOD0_AlwaysUpdate)
	{
		AnimDataUpdateType = animDataUpdateType;
		ResetAnimationEventData();
		UpdateAnimationData(animDataUpdateType, eAnimURO, isFirstTime: true);
		MonoUpdateAnimationData(0f, isFirstTime: true);
		foreach (IAnimationLayerFSM value in LayerFSMs.Values)
		{
			value.Start();
		}
	}

	public void Update(float deltaTime)
	{
		if (Parameter.AnimancerComponent != null)
		{
			foreach (AnimancerLayer layer in Parameter.AnimancerComponent.Layers)
			{
				layer.PawnMoveSpeedRate = Parameter.MoveSpeedAnimRate;
			}
		}
		foreach (IAnimationLayerFSM value in LayerFSMs.Values)
		{
			value.OnUpdate(deltaTime);
		}
		ResetAnimationEventData();
	}

	public void MonoUpdateAnimationJob(float deltaTime, EAnimDataUpdateType animDataUpdateType, EAnimURO eAnimURO = EAnimURO.LOD0_AlwaysUpdate)
	{
		UpdateAnimationData(animDataUpdateType, eAnimURO);
		MonoUpdateAnimationData(deltaTime);
	}

	public void OnStop()
	{
	}

	public void OnPause()
	{
	}

	public float CalculateYawDifference(float yaw1, float yaw2)
	{
		float num = yaw2 - yaw1;
		if (num > 180f)
		{
			num -= 360f;
		}
		else if (num < -180f)
		{
			num += 360f;
		}
		return num;
	}

	private void CheckCharacterRotateType(float deltaTime)
	{
		if (Mathf.Abs(Parameter.YawDelta) > 1f)
		{
			Parameter.rotateInfoStruct.RotateSpeed = Mathf.Clamp(Mathf.Abs(Parameter.YawDelta / Parameter.RotateAnimSpeedFactor), 0f, Parameter.MaxRotateSpeed);
			Parameter.rotateInfoStruct.RotateFadeDuration = Mathf.Clamp(Mathf.Abs(Parameter.RotateAnimDurationFactor / Parameter.YawDelta), 0f, 0.3f);
			Parameter.rotateInfoStruct.StopRotateTimer = 0f;
			if (Parameter.YawDelta < 0f)
			{
				Parameter.rotateInfoStruct.CharacterRotateType = ECharacterRotateType.AC;
			}
			else if (Parameter.YawDelta > 0f)
			{
				Parameter.rotateInfoStruct.CharacterRotateType = ECharacterRotateType.C;
			}
		}
		else
		{
			Parameter.rotateInfoStruct.StopRotateTimer += deltaTime;
			if (Parameter.rotateInfoStruct.StopRotateTimer > 0.2f)
			{
				Parameter.rotateInfoStruct.CharacterRotateType = ECharacterRotateType.None;
			}
		}
	}

	public void MonoUpdateAnimationData(float deltaTime, bool isFirstTime = false)
	{
		if (Parameter.PlayerForwardVector != Vector3.zero)
		{
			Parameter.LastFrameModelRotation = Parameter.ModelRotation;
			Quaternion quaternion2 = Quaternion.LookRotation(Parameter.PlayerForwardVector);
			Parameter.ModelRotation = quaternion2.eulerAngles;
			if (isFirstTime)
			{
				Parameter.LastFrameModelRotation = Parameter.ModelRotation;
			}
			if (Parameter.RotationMode == ERotationMode.NoRotation)
			{
				Parameter.YawDelta = 0f;
			}
			else
			{
				Parameter.YawDelta = CalculateYawDifference(Parameter.LastPlayerControllerRotation.y, Parameter.PlayerControllerRotation.y);
			}
			Parameter.YawDeltaPerSec = ((deltaTime > 0f) ? (Parameter.YawDelta / deltaTime) : Parameter.YawDelta);
			CheckCharacterRotateType(deltaTime);
		}
		else
		{
			Parameter.ModelRotation = Parameter.LastFrameModelRotation;
			Parameter.YawDelta = 0f;
			Parameter.YawDeltaPerSec = 0f;
		}
		UpdateRotateAngle(deltaTime);
	}

	public void UpdateAnimationData(EAnimDataUpdateType animDataUpdateType, EAnimURO eAnimURO = EAnimURO.LOD0_AlwaysUpdate, bool isFirstTime = false)
	{
		if (Parameter.AnimDataInterface == null)
		{
			return;
		}
		UpdateAnimationData_Common(eAnimURO);
		if (animDataUpdateType == EAnimDataUpdateType.UpdateAll || animDataUpdateType == EAnimDataUpdateType.UpdateRole)
		{
			UpdateAnimationData_RoleOnly(eAnimURO);
		}
		Parameter.bIsOrientToMove = Parameter.AnimDataInterface.GetIsOrientToMove();
		Parameter.bIsDead = Parameter.AnimDataInterface.GetIsDieState();
		UpdateDeathAnimInfo();
		UpdateMoveState(isFirstTime);
		UpdateAbnormalState();
		Parameter.StunDuration = Parameter.AnimDataInterface.GetStunDuration();
		Parameter.bIsLocalPlayer = Parameter.AnimDataInterface.GetIsLocalPlayer();
		Parameter.bIsCameraOwner = Parameter.AnimDataInterface.GetIsCameraOwner();
		Parameter.bIsPlayer = Parameter.AnimDataInterface.GetIsPlayer();
		Parameter.cameraSide = Parameter.AnimDataInterface.GetCameraSide();
		Parameter.bIsFlying = Parameter.AnimDataInterface.GetIsFlying();
		Parameter.bIsLanding = Parameter.AnimDataInterface.GetIsLanding();
		EAnimCombatState combatState = Parameter.CombatState;
		Parameter.CombatState = Parameter.AnimDataInterface.GetAnimCombatState();
		if (combatState != Parameter.CombatState)
		{
			if (Parameter.IdleCombatTransitionState == Parameter.CombatState)
			{
				Parameter.bNeedIdleCombatTransition = false;
			}
			else
			{
				Parameter.bNeedIdleCombatTransition = true;
			}
			Parameter.IdleCombatTransitionState = Parameter.CombatState;
		}
		Parameter.AimState = Parameter.AnimDataInterface.GetAnimAimState();
		Parameter.RotationMode = Parameter.AnimDataInterface.GetRotationMode();
		Parameter.PlayerAdjustAimRotation = Parameter.AnimDataInterface.GetAdjustAimRotation();
		Parameter.LastPlayerControllerRotation = Parameter.PlayerControllerRotation;
		Parameter.PlayerControllerRotation = Parameter.AnimDataInterface.GetControlRotationEulerAngles();
		if (isFirstTime)
		{
			Parameter.LastPlayerControllerRotation = Parameter.PlayerControllerRotation;
		}
		UpdateMoveSpeedRate();
		if (Parameter.openRecoilPose)
		{
			UpdateFireCount();
			UpdateRecoilValue();
		}
	}

	private void UpdateAnimationData_Common(EAnimURO animURO)
	{
		VectorStruct vectorStruct = Parameter.AnimDataInterface.GetVectorStruct();
		Parameter.PlayerForwardVector = vectorStruct.ForwardVector;
		Parameter.PlayerRightVector = vectorStruct.RightVector;
		Parameter.PlayerVelocity = Parameter.AnimDataInterface.GetVelocity();
		Parameter.DesiredVelocity = Parameter.AnimDataInterface.GetDesiredVelocity();
		Parameter.PlayerTheoryAcceleration = Parameter.AnimDataInterface.GetTheoryAcceleration();
	}

	private void UpdateAnimationData_RoleOnly(EAnimURO animURO)
	{
		Parameter.DesiredMaxSpeed = Parameter.AnimDataInterface.GetDesiredMaxSpeed();
		Parameter.Time = Parameter.AnimDataInterface.GetGameTime();
		Parameter.CurAnimURO = Parameter.AnimDataInterface.GetCurAnimURO();
		Parameter.PlayerInput = Parameter.AnimDataInterface.GetInput();
		Parameter.bIsGeneralAimOrAdsState = Parameter.AnimDataInterface.GetIsGeneralAimOrAdsState();
		Parameter.bIsFireState = Parameter.AnimDataInterface.GetIsFireState();
		Parameter.bIsFireOrEnterADSState = Parameter.bIsFireState || Parameter.AnimDataInterface.GetIsEnterAdsState();
		Parameter.bIsReloadState = Parameter.AnimDataInterface.GetIsReloadState();
		Parameter.ReloadSpeed = Parameter.AnimDataInterface.GetReloadSpeed();
		Parameter.bIsEmptyReloadState = Parameter.AnimDataInterface.GetIsEmptyReloadState();
		Parameter.bIsShotGunReload = Parameter.AnimDataInterface.GetIsShotGunReload();
		Parameter.bIsSniperGunReload = Parameter.AnimDataInterface.GetIsSniperGunReload();
		Parameter.ShotGunReloadState = Parameter.AnimDataInterface.GetShotGunReloadState();
		Parameter.SniperReloadState = Parameter.AnimDataInterface.GetSniperReloadState();
		Parameter.BattleState = Parameter.AnimDataInterface.GetBattleState();
		Parameter.bIsRaisingGun = Parameter.AnimDataInterface.GetIsRaisingGun() || Parameter.BattleState == EWeaponBattleState.GunRaise;
		Parameter.bIsHipFire = Parameter.bIsRaisingGun && !Parameter.bIsGeneralAimOrAdsState;
	}

	private void UpdateFireCount()
	{
		if (Parameter.fireCountReduceTime == 0f)
		{
			Parameter.outputFireCount = 0f;
			return;
		}
		float num = 1f;
		float num2 = Parameter.CurrentFireTime - Parameter.LastFireTime - Parameter.fireCountReduceDelayTime;
		if (num2 > 0f)
		{
			num = (Parameter.fireCountReduceTime - num2) / Parameter.fireCountReduceTime;
		}
		if (num >= 0f)
		{
			Parameter.outputFireCount = Parameter.rawFireCount * num;
		}
		else
		{
			Parameter.outputFireCount = 0f;
		}
	}

	private void UpdateRecoilValue()
	{
		if (Parameter.maxRecoilFireCount != 0)
		{
			Parameter.stackedRecoilValue = Parameter.outputFireCount / (float)Parameter.maxRecoilFireCount;
		}
		else
		{
			Parameter.stackedRecoilValue = 0f;
		}
	}

	private void ResetAnimationEventData()
	{
		Parameter.CurrentFrameShotType = ECurrentFrameShotType.None;
		Parameter.bIsJumpCurrentFrame = false;
	}

	private void UpdateDeathAnimInfo()
	{
		if (Parameter.bIsPlayer)
		{
			Parameter.deathAnimInfo = Parameter.AnimDataInterface.GetDeathAnimInfo();
		}
	}

	private void UpdateMoveState(bool isFirstTime = false)
	{
		Parameter.MoveState = Parameter.AnimDataInterface.GetMoveState();
		Parameter.SubMoveState = Parameter.AnimDataInterface.GetSubMoveState();
		Parameter.LastLandHeight = Parameter.AnimDataInterface.GetLandHeight();
		Parameter.LastAirState = Parameter.AirState;
		Parameter.AirState = Parameter.AnimDataInterface.GetAirState();
		Parameter.bShouldMove = Parameter.AnimDataInterface.GetShouldMove();
		if (isFirstTime)
		{
			Parameter.LastAirState = Parameter.AirState;
		}
		Parameter.bIsDash = GetIsDashState(Parameter.MoveState);
		Parameter.bAirStateIsLanding = GetAirStateIsLanding(Parameter.AirState);
		Parameter.bIsFallingState = GetIsInFalling(Parameter.AirState);
		Parameter.bIsSprintState = GetIsSprintState(Parameter.MoveState, Parameter.SubMoveState);
		Parameter.bIsRepelState = GetIsRepelState(Parameter.MoveState, Parameter.SubMoveState);
		Parameter.bIsGallopState = GetIsGallopState(Parameter.SubMoveState);
		_ = Parameter.LocomotionTarget;
		Parameter.LocomotionTarget = GetLocomotionTarget();
		_ = Parameter.LocomotionTarget;
	}

	private void UpdateAbnormalState()
	{
		Parameter.bIsStun = Parameter.AnimDataInterface.GetIsStunState();
	}

	public bool GetIsGallopState(ESubMoveState subMoveState)
	{
		return subMoveState == ESubMoveState.Walk_Gallop;
	}

	public void OnWeaponFire(ECurrentFrameShotType weaponFireType)
	{
		Parameter.CurrentFrameShotType = weaponFireType;
		Parameter.bIsReloadState = Parameter.AnimDataInterface.GetIsReloadState(fromFsm: true);
		Parameter.Time = Parameter.AnimDataInterface.GetGameTime();
		Parameter.LastFireTime = Parameter.CurrentFireTime;
		Parameter.CurrentFireTime = Parameter.Time;
		Parameter.LastShotType = Parameter.CurrentFrameShotType;
		StackFireCount();
	}

	public void OnRespawn()
	{
		Start(EAnimDataUpdateType.UpdateRole);
	}

	public void OnEnterJump()
	{
		Parameter.bIsJumpCurrentFrame = true;
		Parameter.bIsFallingState = GetIsInFalling(Parameter.AirState);
	}

	private void StackFireCount()
	{
		Parameter.rawFireCount = Parameter.outputFireCount;
		Parameter.rawFireCount = math.min(Parameter.rawFireCount + 1f, Parameter.maxRecoilFireCount);
	}

	private ELocomotionTarget GetLocomotionTarget()
	{
		ELocomotionTarget result = ELocomotionTarget.Idle;
		if (Parameter.bShouldMove)
		{
			result = (Parameter.bIsRaisingGun ? ELocomotionTarget.Walk : (Parameter.bIsGallopState ? ELocomotionTarget.Gallop : ELocomotionTarget.Sprint));
		}
		return result;
	}

	public bool GetIsDashState(EMoveState moveState)
	{
		return moveState == EMoveState.DashMove;
	}

	public bool GetAirStateIsLanding(EAirState airState)
	{
		if (airState != EAirState.Landing_Base)
		{
			return airState == EAirState.Landing_High;
		}
		return true;
	}

	public bool GetIsRepelState(EMoveState moveState, ESubMoveState subMoveState)
	{
		bool num = moveState == EMoveState.CustomVelocity && subMoveState == ESubMoveState.CustomVelocity_Repel;
		bool flag = moveState == EMoveState.CommonProceduralMove && subMoveState == ESubMoveState.Procedural_Repel;
		return num | flag;
	}

	public bool GetIsSprintState(EMoveState moveState, ESubMoveState subMoveState)
	{
		if (moveState == EMoveState.Walk)
		{
			return subMoveState == ESubMoveState.Walk_Sprint;
		}
		return false;
	}

	public bool GetIsInFalling(EAirState airState)
	{
		if (!Parameter.bIsJumpCurrentFrame && airState != EAirState.Falling && airState != EAirState.Rising && airState != EAirState.Jumping)
		{
			if (airState != EAirState.Grounded && !Parameter.bAirStateIsLanding)
			{
				return airState != EAirState.Suspend;
			}
			return false;
		}
		return true;
	}

	public EMontageType GetMontageType(ERoleAnimLayer currentAnimTargetLayer)
	{
		if ((int)currentAnimTargetLayer >= 6 && (int)currentAnimTargetLayer <= 12)
		{
			return EMontageType.UpperBodyMontage;
		}
		if (((int)currentAnimTargetLayer >= 2 && (int)currentAnimTargetLayer <= 4) || ((int)currentAnimTargetLayer >= 13 && (int)currentAnimTargetLayer <= 18))
		{
			return EMontageType.FullBodyMontage;
		}
		if (currentAnimTargetLayer == ERoleAnimLayer.BaseLayer || currentAnimTargetLayer == ERoleAnimLayer.BaseLayerAdditive)
		{
			return EMontageType.BaseLayerMontage;
		}
		return EMontageType.None;
	}

	public byte PlayMontage(string montageName, ERoleAnimLayer overrideAnimLayer, float speed = 1f, int abilityID = 0)
	{
		bool flag = false;
		ERoleAnimLayer eRoleAnimLayer = overrideAnimLayer;
		EMontageType montageType = GetMontageType(eRoleAnimLayer);
		if (Parameter.AbilityAnimData != null && !string.IsNullOrEmpty(montageName))
		{
			flag = Parameter.AbilityAnimData.TryGetAbilityAnim(montageName, out var montageAnim);
			if (flag)
			{
				if (overrideAnimLayer == ERoleAnimLayer.None)
				{
					eRoleAnimLayer = montageAnim.TargetLayer;
					montageType = GetMontageType(eRoleAnimLayer);
				}
				Parameter.currentMontageAnimInfo[(int)montageType].TargetLayer = eRoleAnimLayer;
				Parameter.currentMontageAnimInfo[(int)montageType].AbilityAnimClip = montageAnim.AbilityAnimClip;
				Parameter.currentMontageAnimInfo[(int)montageType].Speed = speed;
				Parameter.currentMontageAnimInfo[(int)montageType].MontageName = montageName;
			}
		}
		else
		{
			Parameter.currentMontageAnimInfo[(int)montageType].TargetLayer = eRoleAnimLayer;
			Parameter.currentMontageAnimInfo[(int)montageType].AbilityAnimClip = null;
			Parameter.currentMontageAnimInfo[(int)montageType].MontageName = string.Empty;
		}
		switch (montageType)
		{
		case EMontageType.None:
			if (!flag)
			{
			}
			break;
		case EMontageType.UpperBodyMontage:
			if (LayerFSMs.get_Item(EAnimationLayerFSMType.UpperBody) is HumanoidUpperBodyLayerFSM humanoidUpperBodyLayerFSM)
			{
				humanoidUpperBodyLayerFSM.TransitionState(flag ? EHumanoidUpperBodyLayerState.Montage : EHumanoidUpperBodyLayerState.None);
			}
			break;
		case EMontageType.BaseLayerMontage:
			if (LayerFSMs.get_Item(EAnimationLayerFSMType.Base) is HumanoidBaseLayerFSM humanoidBaseLayerFSM)
			{
				humanoidBaseLayerFSM.TransitionState(flag ? EHumanoidBaseLayerState.Montage : EHumanoidBaseLayerState.BaseIdle);
			}
			break;
		case EMontageType.FullBodyMontage:
			if (LayerFSMs.get_Item(EAnimationLayerFSMType.FullBody) is HumanoidFullBodyMontageLayerFSM humanoidFullBodyMontageLayerFSM)
			{
				humanoidFullBodyMontageLayerFSM.TransitionState(flag ? EHumanoidFullBodyMontageLayerState.Montage : EHumanoidFullBodyMontageLayerState.None);
			}
			break;
		}
		return (byte)eRoleAnimLayer;
	}

	public string GetCurrentMontageNameByLayer(ERoleAnimLayer overrideAnimLayer)
	{
		EMontageType montageType = GetMontageType(overrideAnimLayer);
		if (string.IsNullOrEmpty(Parameter.currentMontageAnimInfo[(int)montageType].MontageName))
		{
			return string.Empty;
		}
		return Parameter.currentMontageAnimInfo[(int)montageType].MontageName;
	}

	private void UpdateRotateAngle(float deltaTime)
	{
		using (new AutoProfiler("HumanoidAnimationFSM.UpdateRotateAngle"))
		{
			if (Parameter.RawVelocity.magnitude < Parameter.turnThreshold || !Parameter.bIsPlayer || Parameter.bIsRaisingGun || (Parameter.AirState != EAirState.Grounded && !Parameter.bAirStateIsLanding))
			{
				Parameter.rotateAnglePerSec = 0f;
				return;
			}
			float num = ((Parameter.DesiredMaxSpeed != 0f && Parameter.BDMoveSpeedRate != 0f) ? (Parameter.PlayerVelocity.magnitude / (Parameter.DesiredMaxSpeed * Parameter.BDMoveSpeedRate)) : 1f);
			Vector2 normalized = new Vector2(Parameter.PlayerTheoryAcceleration.x, Parameter.PlayerTheoryAcceleration.z).normalized;
			float num2 = Vector2.SignedAngle(new Vector2(Parameter.DesiredVelocity.x, Parameter.DesiredVelocity.z).normalized, normalized);
			Parameter.rotateAnglePerSec = num2 * num;
		}
	}

	private void UpdateMoveSpeedRate()
	{
		if (Parameter.AnimDataInterface != null)
		{
			Parameter.CharacterScale = Parameter.AnimDataInterface.GetPawnScale();
			if (Parameter.AnimDataInterface.GetIsMonster())
			{
				float num = 1f;
				num = ((Parameter.CharacterScale.z <= 0f) ? num : Parameter.CharacterScale.z);
				float magnitude = Parameter.PlayerVelocity.magnitude;
				Parameter.MoveSpeedAnimRate = magnitude / num;
			}
			else
			{
				Parameter.BDMoveSpeedRate = Parameter.AnimDataInterface.GetMoveSpeedRate();
				float actualSpeedRate = GetActualSpeedRate();
				float num2 = ((Parameter.CharacterScale.y == 0f) ? 1f : Parameter.CharacterScale.y);
				float num3 = 1f;
				num3 = ((!(Mathf.Abs(actualSpeedRate - 1f) < 0.005f)) ? actualSpeedRate : GetMaxSpeedAnimRate());
				Parameter.MoveSpeedAnimRate = Parameter.BDMoveSpeedRate / num2 * num3;
			}
		}
	}

	private float GetActualSpeedRate()
	{
		float result = 1f;
		float magnitude = Parameter.DesiredVelocity.magnitude;
		if (magnitude > 0f)
		{
			float magnitude2 = Parameter.PlayerVelocity.magnitude;
			result = Remap(magnitude2, 0f, magnitude, Parameter.VelocityRemapRange.x, Parameter.VelocityRemapRange.y);
		}
		return result;
	}

	public float GetMaxSpeedAnimRate()
	{
		float num = 1f;
		if (!Parameter.bIsPlayer)
		{
			return num;
		}
		if (Parameter.MoveState != EMoveState.Walk || Parameter.AirState != EAirState.Grounded)
		{
			return num;
		}
		float desiredMaxSpeed = Parameter.DesiredMaxSpeed;
		switch (Parameter.SubMoveState)
		{
		case ESubMoveState.Walk_Aim:
		case ESubMoveState.Walk_HipFire:
			num = desiredMaxSpeed / Parameter.PlayerBaseWalkSpeed;
			break;
		case ESubMoveState.Walk_Normal:
		case ESubMoveState.Walk_Sprint:
			num = desiredMaxSpeed / Parameter.PlayerBaseSprintSpeed;
			break;
		case ESubMoveState.Walk_Gallop:
			num = 1f;
			break;
		}
		return Mathf.Clamp(num, Parameter.AnimRateClampRange.x, Parameter.AnimRateClampRange.y);
	}

	private float Remap(float value, float from1, float to1, float from2, float to2)
	{
		return (value - from1) / (to1 - from1) * (to2 - from2) + from2;
	}

	public void SetCurrentBaseLayerState(EHumanoidBaseLayerState baseLayerState)
	{
	}

	public void SetCurrentUpperBodyLayerState(EHumanoidUpperBodyLayerState upperBodyLayerState)
	{
	}

	public void SetCurrentAdditiveUpperBodyMontageLayerState(EHumanoidAdditiveUpperBodyLayerState upperBodyLayerState)
	{
	}

	public void SetCurrentFullBodyMontageLayerState(EHumanoidFullBodyMontageLayerState fullBodyMontageLayerState)
	{
	}

	public void SetCurrentGPUAnimLayerState(EHumanoidFullBodyLayerState state)
	{
	}

	public void ClearLayerState()
	{
		Parameter.currentMontageAnimInfo = new MontageAnim[4];
		foreach (IAnimationLayerFSM value in LayerFSMs.Values)
		{
			value.ClearState();
		}
	}

	public void ShutDown()
	{
		Parameter.Clear();
		foreach (IAnimationLayerFSM value in LayerFSMs.Values)
		{
			value.ShutDown();
			IResetable obj = value as IResetable;
			if (obj != null)
			{
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
		LayerFSMs.Clear();
	}

	public void ClearLayerStateExcludeBaseLayer()
	{
		foreach (IAnimationLayerFSM value in LayerFSMs.Values)
		{
			if (!(value.GetType() == typeof(HumanoidBaseLayerFSM)))
			{
				value.ClearState();
			}
		}
	}
}
