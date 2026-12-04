using CSnap.Core;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ClientPlayerAutoAimSystem : MonoUpdateSystemBase<Game>, IInitializeSystem, ISystem
{
	private Entity _localRoleEntity;

	private PlayerAutoAimDataComponent _autoAimDataComp;

	private AimHelperDataComponent _aimHelperDataComp;

	private float3 _rotationDeltaEulerInDeg = float3.zero;

	private float _lastAutoAimStartTime;

	private bool _lastIsAutoAiming;

	private uint _lastTargetEntityID;

	public ClientPlayerAutoAimSystem()
		: base((IMatcher)Matcher.AllOfTags(1002))
	{
	}

	public void Initialize()
	{
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		if (world == null || !world.IsRunning())
		{
			return;
		}
		if (!CheckSystemAvailable())
		{
			_lastIsAutoAiming = false;
			return;
		}
		if (_localRoleEntity != null)
		{
			_localRoleEntity.GetComponent<PlayerAimViewComponent, Game>().KeepAimAt = false;
		}
		if (!_aimHelperDataComp.GetAutoAimActiveFinal())
		{
			_lastIsAutoAiming = false;
			return;
		}
		if (_aimHelperDataComp.TargetEntityList == null || _aimHelperDataComp.TargetEntityList.Count == 0)
		{
			_autoAimDataComp.bIsActive = false;
			_lastIsAutoAiming = false;
			return;
		}
		if (_localRoleEntity != null)
		{
			PawnUtil.GetCurrentWeaponEntity(_localRoleEntity, world);
		}
		if (!CheckCanAutoAimCondition(_aimHelperDataComp))
		{
			_autoAimDataComp.bIsActive = false;
			_lastIsAutoAiming = false;
			return;
		}
		_rotationDeltaEulerInDeg = float3.zero;
		Entity lockTargetEntity = GetLockTargetEntity(_aimHelperDataComp);
		if (lockTargetEntity != null)
		{
			TickCalcDeltaRotation(_aimHelperDataComp, deltaTime, lockTargetEntity);
		}
		_rotationDeltaEulerInDeg = FinalFixRotationDelta(_rotationDeltaEulerInDeg);
		float2 float5 = new float2(_rotationDeltaEulerInDeg.y, 0f - _rotationDeltaEulerInDeg.x);
		_localRoleEntity.GetComponent<RotationTempInputComponent, Game>().AutoRotationInput = float5;
		_localRoleEntity.GetComponent<RotationTempInputComponent, Game>().AutoRotationTotalInput += float5;
	}

	private bool CheckSystemAvailable()
	{
		World world = GetWorld();
		_localRoleEntity = PawnUtil.LocalRoleEntity(world);
		if (_localRoleEntity == null)
		{
			return false;
		}
		_autoAimDataComp = _localRoleEntity.GetComponent<PlayerAutoAimDataComponent, Game>();
		if (_autoAimDataComp == null)
		{
			return false;
		}
		if (!CameraUtil.IsCameraOwnerEntity(world, _localRoleEntity.ID))
		{
			_autoAimDataComp.bIsActive = false;
			return false;
		}
		_autoAimDataComp.bIsActive = false;
		_aimHelperDataComp = world.GetSingletonComponent<AimHelperDataComponent>();
		if (_aimHelperDataComp == null)
		{
			return false;
		}
		return true;
	}

	private bool GetIsFiringInput()
	{
		if (_aimHelperDataComp != null && _aimHelperDataComp.AutoAimSaveTime > 0f)
		{
			return true;
		}
		return (GetWorld()?.GetService<IInputService>(EServiceType.Input))?.GetFiringWithoutAimManagerLogic() ?? false;
	}

	private void UpdateFocusTarget(AimHelperDataComponent aimHelperDataComp, Entity weaponEntity)
	{
		if (aimHelperDataComp.AutoAimConfigData.AutoAimLockType != EAutoAimLockType.FocusOneTarget)
		{
			return;
		}
		World world = GetWorld();
		bool isJustAfterAds = GetIsJustAfterAds(weaponEntity);
		if (GetIsFiringInput() | isJustAfterAds)
		{
			if (_autoAimDataComp.FocusOneTargetEntityId == 0 || world.GetEntity(_autoAimDataComp.FocusOneTargetEntityId) == null)
			{
				_autoAimDataComp.FocusOneTargetEntityId = aimHelperDataComp.TargetEntityList.get_Item(0).Item1;
			}
			else if (!TargetEntityListContainsFocusTarget(aimHelperDataComp))
			{
				_autoAimDataComp.FocusOneTargetEntityId = aimHelperDataComp.TargetEntityList.get_Item(0).Item1;
			}
		}
		else
		{
			_autoAimDataComp.FocusOneTargetEntityId = 0u;
		}
	}

	private bool TargetEntityListContainsFocusTarget(AimHelperDataComponent aimHelperDataComp)
	{
		bool result = false;
		for (int i = 0; i < aimHelperDataComp.TargetEntityList.Count; i++)
		{
			if (_autoAimDataComp.FocusOneTargetEntityId == aimHelperDataComp.TargetEntityList.get_Item(i).Item1)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private Entity GetLockTargetEntity(AimHelperDataComponent aimHelperDataComp)
	{
		if (aimHelperDataComp.MostImportantTarget == 0)
		{
			return null;
		}
		return GetWorld().GetEntity(aimHelperDataComp.MostImportantTarget);
	}

	private bool CheckCanAutoAimCondition(AimHelperDataComponent aimHelperDataComp)
	{
		World world = GetWorld();
		if (_localRoleEntity == null)
		{
			return false;
		}
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(_localRoleEntity, world);
		if (currentWeaponEntity == null)
		{
			return false;
		}
		return GetIsFiringInput();
	}

	private bool GetIsJustAfterAds(Entity weaponEntity)
	{
		if (weaponEntity != null)
		{
			WeaponFireStateLocalComponent component = weaponEntity.GetComponent<WeaponFireStateLocalComponent>();
			if (component != null)
			{
				return component.IsJustAfterAds;
			}
		}
		return false;
	}

	private float3 GetCenter(Entity entity, AimHelperDataComponent aimHelperDataComp)
	{
		return entity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
	}

	private void TickCalcDeltaRotation(AimHelperDataComponent aimHelperDataComp, float deltaTime, Entity targetEntity)
	{
		if (_localRoleEntity == null || _autoAimDataComp == null)
		{
			_lastIsAutoAiming = false;
			return;
		}
		if (targetEntity == null)
		{
			_lastIsAutoAiming = false;
			return;
		}
		if (_lastTargetEntityID != targetEntity.ID)
		{
			_lastIsAutoAiming = false;
		}
		_lastTargetEntityID = targetEntity.ID;
		if (!_lastIsAutoAiming)
		{
			_lastAutoAimStartTime = Time.time;
		}
		_lastIsAutoAiming = true;
		World world = GetWorld();
		Entity entity = null;
		if (_localRoleEntity != null)
		{
			entity = PawnUtil.GetCurrentWeaponEntity(_localRoleEntity, world);
		}
		float lerpValue = GetLerpValue(entity);
		Vector3 vector = CameraUtil.GetWorldCameraPosition(GetWorld()).ToVector3();
		AutoAimLockTransformComponent singletonComponent = world.GetSingletonComponent<AutoAimLockTransformComponent>();
		if (singletonComponent == null)
		{
			aimHelperDataComp.AutoAimForbiddenFiring = false;
			return;
		}
		bool flag = false;
		Vector3 finalTargetPos = Vector3.zero;
		Vector3 targetCenterPos = Vector3.zero;
		switch (singletonComponent.LockType)
		{
		case LockType.Role:
			flag = LockRoleLogic(singletonComponent, ref finalTargetPos, ref targetCenterPos, aimHelperDataComp, vector, lerpValue);
			break;
		case LockType.Monster:
			flag = LockMonsterLogic(singletonComponent, ref finalTargetPos, ref targetCenterPos, aimHelperDataComp, vector, lerpValue);
			break;
		}
		if (!flag)
		{
			aimHelperDataComp.AutoAimForbiddenFiring = false;
			return;
		}
		FastToolComponent singletonComponent2 = world.GetSingletonComponent<FastToolComponent>();
		Entity entity2 = world.GetEntity(singletonComponent2.CameraEntityId);
		if (entity2 != null)
		{
			CameraEntityActor4Client cameraEntityActor4Client = entity2.GetEntityActor<IEntityActor>() as CameraEntityActor4Client;
			if (cameraEntityActor4Client != null && cameraEntityActor4Client.GetCameraEffectExist(CameraEffectLayer.Skill_Ultimate))
			{
				cameraEntityActor4Client.RemoveAllCameraEffectOnLayer(CameraEffectLayer.Skill_Ultimate);
			}
		}
		Vector3 normalized = (finalTargetPos - vector).normalized;
		Vector3 normalized2 = (targetCenterPos - vector).normalized;
		Quaternion quaternion2 = CameraUtil.GetPlayerLogicAimRotationQua(_localRoleEntity).ToQuaternion();
		Quaternion quaternion3 = Quaternion.LookRotation(normalized);
		Quaternion a = Quaternion.LookRotation(normalized2);
		_autoAimDataComp.CurrentTargetRotation = quaternion3;
		CameraUtil.SetRelativeKeepAimAtPosition(GetWorld(), _localRoleEntity, finalTargetPos.ToFloat3());
		float t = MathExtendUtils.Damp(1f, 0.1f, deltaTime);
		Quaternion quaternion4 = Quaternion.Slerp(quaternion2, quaternion3, t);
		_autoAimDataComp.CurrentFrameExtraRotation = MathExtendUtils.SubtractRotation(quaternion4, quaternion2);
		_autoAimDataComp.bIsActive = true;
		float3 float5 = MathExtendUtils.SubtractRotation(quaternion4.ToQuaternion(), quaternion2.ToQuaternion());
		float num = Quaternion.Angle(a, quaternion2);
		if (num <= 1f)
		{
			SetFiringRotateArriveNewTarget(aimHelperDataComp);
		}
		if ((num <= 1f || (_aimHelperDataComp.AutoAimForbiddenFrame != 0 && world.CommandFrame > _aimHelperDataComp.AutoAimForbiddenFrame + 1)) && !WeaponFireTypeUtil.IsChargingWeapon(world, entity))
		{
			ClearFiringForbidden(aimHelperDataComp);
		}
		_rotationDeltaEulerInDeg += float5;
	}

	private void SetFiringRotateArriveNewTarget(AimHelperDataComponent dataComponent)
	{
		if (dataComponent.smartAimFireLockTargetEntityId != 0 && dataComponent.smartAimWaitingLockFireTarget)
		{
			dataComponent.smartAimWaitingLockFireTarget = false;
		}
	}

	private void ClearFiringForbidden(AimHelperDataComponent aimHelperDataComp)
	{
		if (!aimHelperDataComp.AutoAimLockingState)
		{
			aimHelperDataComp.AutoAimForbiddenFiring = false;
			aimHelperDataComp.AutoAimTriggerFiring = true;
		}
		aimHelperDataComp.AutoAimLockingState = true;
	}

	private float GetLerpValue(Entity weaponEntity)
	{
		float result = 1f;
		if (AimHelperSettting.AutoRotateTime != 0f && Time.time - _lastAutoAimStartTime < AimHelperSettting.AutoRotateTime)
		{
			result = (Time.time - _lastAutoAimStartTime) / AimHelperSettting.AutoRotateTime;
		}
		return result;
	}

	private bool LockMonsterLogic(AutoAimLockTransformComponent lockTransformComponent, ref Vector3 finalTargetPos, ref Vector3 targetCenterPos, AimHelperDataComponent aimHelperDataComp, Vector3 cameraPos, float lerpValue)
	{
		if (lockTransformComponent.CurrentLockSocketA == null)
		{
			return false;
		}
		targetCenterPos = lockTransformComponent.CurrentLockSocketA.position;
		targetCenterPos.y += aimHelperDataComp.AutoAimPosOffset;
		float magnitude = (targetCenterPos - cameraPos).magnitude;
		Vector3 a = cameraPos + CameraUtil.GetWorldCameraForward(GetWorld()).ToVector3().normalized * magnitude;
		finalTargetPos = Vector3.Lerp(a, targetCenterPos, lerpValue);
		return true;
	}

	private bool LockRoleLogic(AutoAimLockTransformComponent lockTransformComponent, ref Vector3 finalTargetPos, ref Vector3 targetCenterPos, AimHelperDataComponent aimHelperDataComp, Vector3 cameraPos, float lerpValue)
	{
		if (lockTransformComponent.CurrentLockSocketA == null || lockTransformComponent.CurrentLockSocketB == null)
		{
			return false;
		}
		targetCenterPos = Vector3.Lerp(lockTransformComponent.CurrentLockSocketA.position, lockTransformComponent.CurrentLockSocketB.position, aimHelperDataComp.AutoAimPosOffset);
		float magnitude = (targetCenterPos - cameraPos).magnitude;
		Vector3 vector = CameraUtil.GetWorldCameraForward(GetWorld()).ToVector3();
		Vector3 a = cameraPos + vector.normalized * magnitude;
		if (lerpValue >= 1f)
		{
			if (lockTransformComponent.OffsetTanSet)
			{
				float num = Vector2.Distance(new Vector2(targetCenterPos.x, targetCenterPos.z), new Vector2(cameraPos.x, cameraPos.z));
				float num2 = cameraPos.y + lockTransformComponent.OffsetTan * num;
				for (int i = 0; i + 1 < lockTransformComponent.SortTransforms.Count; i++)
				{
					Transform transform = lockTransformComponent.SortTransforms.get_Item(i);
					Transform transform2 = lockTransformComponent.SortTransforms.get_Item(i + 1);
					if (transform.position.y > num2 && transform2.position.y < num2)
					{
						lockTransformComponent.CurrentLockSocketA = transform;
						lockTransformComponent.CurrentLockSocketB = transform2;
						aimHelperDataComp.AutoAimPosOffset = Mathf.Clamp01((transform.position.y - num2) / (transform.position.y - transform2.position.y));
						targetCenterPos = Vector3.Lerp(lockTransformComponent.CurrentLockSocketA.position, lockTransformComponent.CurrentLockSocketB.position, aimHelperDataComp.AutoAimPosOffset);
						SetLockTan(targetCenterPos, cameraPos, lockTransformComponent);
						finalTargetPos = targetCenterPos;
					}
					else if (transform.position.y < num2 && i == 0)
					{
						lockTransformComponent.CurrentLockSocketA = transform;
						lockTransformComponent.CurrentLockSocketB = transform2;
						aimHelperDataComp.AutoAimPosOffset = 0f;
						targetCenterPos = Vector3.Lerp(lockTransformComponent.CurrentLockSocketA.position, lockTransformComponent.CurrentLockSocketB.position, aimHelperDataComp.AutoAimPosOffset);
						SetLockTan(targetCenterPos, cameraPos, lockTransformComponent);
						finalTargetPos = targetCenterPos;
					}
					else if (transform.position.y > num2 && i + 1 == lockTransformComponent.SortTransforms.Count - 1)
					{
						lockTransformComponent.CurrentLockSocketA = transform;
						lockTransformComponent.CurrentLockSocketB = transform2;
						aimHelperDataComp.AutoAimPosOffset = 1f;
						targetCenterPos = Vector3.Lerp(lockTransformComponent.CurrentLockSocketA.position, lockTransformComponent.CurrentLockSocketB.position, aimHelperDataComp.AutoAimPosOffset);
						SetLockTan(targetCenterPos, cameraPos, lockTransformComponent);
						finalTargetPos = targetCenterPos;
					}
				}
			}
			else
			{
				SetLockTan(targetCenterPos, cameraPos, lockTransformComponent);
				lockTransformComponent.OffsetTanSet = true;
			}
		}
		finalTargetPos = Vector3.Lerp(a, targetCenterPos, lerpValue);
		return true;
	}

	private void SetLockTan(Vector3 targetCenterPos, Vector3 cameraPos, AutoAimLockTransformComponent lockTransformComponent)
	{
		float num = Vector2.Distance(new Vector2(targetCenterPos.x, targetCenterPos.z), new Vector2(cameraPos.x, cameraPos.z));
		float num2 = targetCenterPos.y - cameraPos.y;
		lockTransformComponent.OffsetTan = num2 / num;
	}

	private float3 FinalFixRotationDelta(float3 inRotationDeltaEuler)
	{
		return inRotationDeltaEuler;
	}
}
