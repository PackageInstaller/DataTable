using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.GamePlay;

namespace CustomGamePlay;

public class UpdateWeaponPunchAngleSystem : MonoUpdateSystemBase<Game>, IPostExecuteSystem, ISystem
{
	private bool _isLogicFrame = true;

	public UpdateWeaponPunchAngleSystem()
		: base((IMatcher)null)
	{
	}

	public void PostExecute()
	{
		_isLogicFrame = true;
		Entity entity = GetWorld().GetEntity(GetWorld().GetSingletonComponent<FastToolComponent>().CameraEntityId);
		if (entity != null)
		{
			Entity entity2 = GetWorld().GetEntity(entity.GetComponent<CameraInfoComponent>().CurrentCameraOwnerEntityId);
			DoLogicPawnRotation(GetWorld(), entity2);
		}
	}

	protected void DoLogicPawnRotation(World world, Entity entity)
	{
		if (entity != null)
		{
			entity.HasComponent<PlayerAimViewComponent, Game>();
			DuringDecayRecoil(world, entity);
			if (entity.HasComponent<WeaponShareFireLogicComponent, Game>())
			{
				WeaponShareFireLogicLerpComponent component = entity.GetComponent<WeaponShareFireLogicLerpComponent, Game>();
				WeaponShareFireLogicComponent component2 = entity.GetComponent<WeaponShareFireLogicComponent, Game>();
				component.LastLerpTime = component.LerpTime;
				component.LerpTime = 0f;
				component.BeginLerpAngle = component.CurrentLerpAngle;
				component.LastPunchAngle = component.TargetPunchAngle;
				component.TargetPunchAngle = component2.m_PunchAngle;
			}
		}
	}

	private void DuringDecayRecoil(World world, Entity roleEntity)
	{
		Entity currentWeaponEntity = PawnUtil.GetCurrentWeaponEntity(roleEntity, world);
		if (currentWeaponEntity != null && roleEntity != null && WeaponShotFiredRecoilUtil.IsDecayRecoil(world, currentWeaponEntity))
		{
			float currentRotationAngleSpeed = roleEntity.GetComponent<PlayerAimViewComponent, Game>().CurrentRotationAngleSpeed;
			uint weaponId = currentWeaponEntity.GetComponent<WeaponTagComponent, Game>().WeaponId;
			FireMode currentFireMode = currentWeaponEntity.GetComponent<WeaponFireStateComponent, Game>().m_CurrentFireMode;
			WeaponFireLogicInstantConfigData weaponFireLogicValue = WeaponConfigManager.Manager.GetWeaponFireLogicValue<WeaponFireLogicInstantConfigData>(GetWorld(), weaponId, currentFireMode);
			float num = 15f;
			if (weaponFireLogicValue != null)
			{
				num = weaponFireLogicValue.StopDecayRecoilRotateInputSpeedThreshold;
			}
			bool flag = currentRotationAngleSpeed > num;
			PlayerAimViewComponent component = WeaponFireUtil.GetOwnerEntity(world, currentWeaponEntity).GetComponent<PlayerAimViewComponent, Game>();
			WeaponShareFireLogicLerpComponent component2 = roleEntity.GetComponent<WeaponShareFireLogicLerpComponent, Game>();
			WeaponShareFireLogicComponent component3 = roleEntity.GetComponent<WeaponShareFireLogicComponent, Game>();
			if (flag)
			{
				component.LogicAimRotation += component2.PunchAngle;
				component3.m_PunchAngle = float3.zero;
				component3.m_punchAngleVel = float3.zero;
				component2.PunchAngle = float3.zero;
				component2.CurrentLerpAngle = float3.zero;
				component2.m_lastLerpAimAngle = float3.zero;
			}
		}
	}

	public override void MonoUpdate(float deltaTime)
	{
		World world = GetWorld();
		Entity entity = GetWorld().GetEntity(GetWorld().GetSingletonComponent<FastToolComponent>().CameraEntityId);
		if (entity != null)
		{
			Entity entity2 = GetWorld().GetEntity(entity.GetComponent<CameraInfoComponent>().CurrentCameraOwnerEntityId);
			DoMonoLerpRotation(world, entity2, deltaTime);
		}
		_isLogicFrame = false;
	}

	private void DoMonoLerpRotation(World world, Entity pawnEntity, float deltaTime)
	{
		if (pawnEntity.IsLocalRoleEntity())
		{
			ModifyLocalPawnAimRotation(world, pawnEntity, deltaTime);
		}
	}

	private void ModifyLocalPawnAimRotation(World world, Entity pawnEntity, float deltaTime)
	{
		if (!_isLogicFrame)
		{
			ModifyEntityPresentationPunchAngle(world, pawnEntity, deltaTime);
		}
	}

	private void ModifyEntityPresentationPunchAngle(World world, Entity pawnEntity, float deltaTime)
	{
		WeaponShareFireLogicLerpComponent component = pawnEntity.GetComponent<WeaponShareFireLogicLerpComponent, Game>();
		component.LerpTime += deltaTime;
		float s = math.clamp(component.LerpTime / world.ConstantCommandFrameInterval, 0f, 1f);
		component.PunchAngle = (component.CurrentLerpAngle = math.lerp(component.BeginLerpAngle, component.TargetPunchAngle, s));
	}
}
