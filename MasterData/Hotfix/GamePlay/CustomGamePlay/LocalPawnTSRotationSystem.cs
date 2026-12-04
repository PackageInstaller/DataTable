#define LOG_PUBLISH
using CSnap.Core;
using CSnap.Math;
using CustomGamePlay.Math;
using Entitas;
using UnityEngine;

namespace CustomGamePlay;

public class LocalPawnTSRotationSystem : ExecuteSystemBase<Game>, IMonoUpdateSystem, ISystem
{
	private IMatcher playerInputMatcher = Matcher.AllOfTags(5)?.NoneOfTags(13);

	public override bool ExecuteInOBMode => false;

	public LocalPawnTSRotationSystem()
		: base((IMatcher)null)
	{
	}

	protected override bool ExecuteRollback()
	{
		return false;
	}

	public override void Execute()
	{
	}

	public void MonoUpdate(float deltaTime)
	{
		Entity entity = PawnUtil.LocalRoleEntity(GetWorld());
		if (entity == null || !PawnUtil.IsAlive(entity) || !CameraUtil.IsCameraOwnerEntity(GetWorld(), entity.ID))
		{
			return;
		}
		Entity entity2 = GetWorld().GetEntity(entity.GetComponent<RoleAvatarInfoComponent, Game>().PlayerEntityId);
		PlayerInputComponent component = entity2.GetComponent<PlayerInputComponent, Game>();
		if (component == null)
		{
			Log.Error("[Input]Entity:" + entity2.ID + " dont have PlayerInputComponent");
			return;
		}
		float2 inputAxisRotate = component.InputAxisRotate;
		PlayerAimViewComponent component2 = entity.GetComponent<PlayerAimViewComponent, Game>();
		CameraControllerComponent component3 = entity.GetComponent<CameraControllerComponent, Game>();
		float3 logicAimRotation = component2.LogicAimRotation;
		float timeScale = GetWorld().GetSingletonComponent<TimeScaleComponent>().TimeScale;
		float deltaTime2 = deltaTime * timeScale;
		component2.LogicAimRotation = GetRotation(component2.LogicAimRotation, inputAxisRotate, deltaTime2);
		PlayerAimAssistDataComponent component4 = entity.GetComponent<PlayerAimAssistDataComponent, Game>();
		PlayerAutoAimDataComponent component5 = entity.GetComponent<PlayerAutoAimDataComponent, Game>();
		if (component5 != null && component5.bIsActive)
		{
			quaternion q = component5.CurrentTargetRotation.ToQuaternion();
			component2.LogicAimRotation = math.degrees(q.ToEular());
		}
		component2.CameraAimRotation = component2.LogicAimRotation;
		bool flag = component3 != null && component3.CameraSide != 1f && component3.CameraSide != 0f;
		if (component2.KeepAimPoint | flag)
		{
			Quaternion rotation = logicAimRotation.ToQuaternion();
			Quaternion q2 = component2.LogicAimRotation.ToQuaternion();
			float3 v = math.mul(Quaternion.Inverse(rotation).ToQuaternion(), component2.RelativeCameraAimPoint);
			float3 relativeCameraAimPoint = math.mul(q2.ToQuaternion(), v);
			component2.RelativeCameraAimPoint = relativeCameraAimPoint;
		}
		if (flag)
		{
			float num = 0.0001f;
			float3 pawnAvatarPosition = PawnUtil.GetPawnAvatarPosition(GetWorld(), entity);
			float3 worldCameraPosition = CameraUtil.GetWorldCameraPosition(GetWorld());
			Vector3 vector = (component2.RelativeCameraAimPoint + pawnAvatarPosition - worldCameraPosition).ToVector3();
			if (vector.magnitude > num)
			{
				Quaternion q3 = ((!(Vector3.Cross(vector.normalized, Vector3.up).magnitude < num)) ? Quaternion.LookRotation(vector, Vector3.up) : Quaternion.FromToRotation(Vector3.forward, vector));
				component2.LogicAimRotation = math.degrees(q3.ToQuaternion().ToEular());
			}
		}
		TransformRotationComponent component6 = entity.GetComponent<TransformRotationComponent, Game>();
		UpdateRotationMode(entity);
		if (IsEntityNeedRotation(entity))
		{
			component6.LogicRotation = component2.LogicAimRotation;
			component6.LogicRotation.x = 0f;
		}
		float curCrosshairScale = 0f;
		component2.CameraAimRotation = CameraUtil.GetWeaponAdjustCameraRotation(GetWorld(), entity, component2.LogicAimRotation, ref curCrosshairScale);
		_ = component4?.bIsActiveAimAssist;
	}

	private bool IsEntityNeedRotation(Entity roleEntity)
	{
		PlayerAimViewComponent component = roleEntity.GetComponent<PlayerAimViewComponent, Game>();
		if (component != null)
		{
			return component.RotationMode == ERotationMode.SyncRotation;
		}
		return false;
	}

	private void UpdateRotationMode(Entity targetEntity)
	{
		if (targetEntity == null)
		{
			return;
		}
		AccelerationComponent component = targetEntity.GetComponent<AccelerationComponent, Game>();
		if (component == null)
		{
			return;
		}
		float3 desiredAcceleration = component.DesiredAcceleration;
		EMoveState entityMoveState = PawnUtil.GetEntityMoveState(targetEntity);
		PlayerAimViewComponent component2 = targetEntity.GetComponent<PlayerAimViewComponent, Game>();
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(targetEntity, GetWorld());
		if (currentWeaponEntity != null)
		{
			LocalAbilityTargetPreSingletonComponent singletonComponent = GetWorld().GetSingletonComponent<LocalAbilityTargetPreSingletonComponent>();
			if (entityMoveState == EMoveState.DashMove || entityMoveState == EMoveState.VaultMove || ((entityMoveState == EMoveState.Idle || desiredAcceleration.Equals(float3.zero)) && !WeaponStateUtil.WeaponStateIsRaisingGun(currentWeaponEntity) && singletonComponent != null && !singletonComponent.IsRoleAbilityTargetPre))
			{
				component2.RotationMode = ERotationMode.NoRotation;
			}
			else
			{
				component2.RotationMode = ERotationMode.SyncRotation;
			}
		}
	}

	private float3 GetRotation(float3 rotOrigin, float2 rot, float deltaTime)
	{
		float3 zero = float3.zero;
		zero.y = rot.x;
		zero.x = 0f - rot.y;
		float3 pRotangle = rotOrigin + zero;
		pRotangle = ClampRotation(pRotangle);
		pRotangle = ClampRotation2(pRotangle);
		Entity entity = PawnUtil.LocalRoleEntity(GetWorld());
		if (entity == null)
		{
			return float3.zero;
		}
		PlayerAimAssistDataComponent component = entity.GetComponent<PlayerAimAssistDataComponent, Game>();
		PlayerAutoAimDataComponent component2 = entity.GetComponent<PlayerAutoAimDataComponent, Game>();
		AimHelperDataComponent singletonComponent = GetWorld().GetSingletonComponent<AimHelperDataComponent>();
		if (component != null)
		{
			quaternion q = quaternion.Euler(rotOrigin);
			float num = Quaternion.Angle(b: quaternion.Euler(pRotangle).ToQuaternion(), a: q.ToQuaternion()) / deltaTime;
			component.CurrentAngleSpeed = num / 100f;
			component.CurrentAngleForward = rot;
			entity.GetComponent<PlayerAimViewComponent, Game>().CurrentRotationAngleSpeed = num;
		}
		if ((component2 == null || !component2.bIsActive) && component != null && (component.bIsActiveAimAssist || (singletonComponent != null && singletonComponent.GetSmartAimActiveFinal())))
		{
			Quaternion currentFrameExtraRotation = component.CurrentFrameExtraRotation;
			Vector3 eulerAngles = currentFrameExtraRotation.eulerAngles;
			eulerAngles = NormalizeEulerAngles(eulerAngles);
			pRotangle += eulerAngles.ToFloat3();
		}
		Quaternion a = Quaternion.Euler(rotOrigin.ToVector3());
		Quaternion b = Quaternion.Euler(pRotangle.ToVector3());
		pRotangle = NormalizeEulerAngles(Quaternion.Slerp(a, b, 50f * deltaTime).eulerAngles).ToFloat3();
		pRotangle = ClampRotation(pRotangle);
		return ClampRotation2(pRotangle);
		static float3 ClampRotation(float3 result)
		{
			if (result.y > 180f)
			{
				result.y -= 360f;
			}
			result.z = 0f;
			return result;
		}
		static float3 ClampRotation2(float3 pEulerAngle)
		{
			if (pEulerAngle.x < -70f || pEulerAngle.x > 80f)
			{
				pEulerAngle.x = math.clamp(pEulerAngle.x, -70f, 80f);
			}
			return pEulerAngle;
		}
		static float NormalizeAngle(float angle)
		{
			return Mathf.Repeat(angle + 180f, 360f) - 180f;
		}
		static Vector3 NormalizeEulerAngles(Vector3 result)
		{
			result.x = NormalizeAngle(result.x);
			result.y = NormalizeAngle(result.y);
			result.z = NormalizeAngle(result.z);
			return result;
		}
	}
}
