using Azur.Gameplay.Log;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld.Common;

namespace Lens.Gameplay.Modules.BigWorld.Mount;

public class MountState : BaseState
{
	protected EntityHandle p_MountEntity;

	protected float p_offsetTime;

	public override void Initialize(EntityHandle entityHandle)
	{
		base.Initialize(entityHandle);
		p_MountEntity = entityHandle;
	}

	public override void Enter(IFsmArgs args)
	{
		base.Enter(args);
		MountEntity entity = p_MountEntity.GetEntity<MountEntity>();
		if (entity != null && entity.data.isMainControl && !entity.data.isPreloadMount)
		{
			AliveEntity entity2 = m_entity.GetEntity<AliveEntity>();
			if (entity2 == null)
			{
				MJLog.LogError("entity is null", ELogModule.Entity);
				return;
			}
			RiderCameraTacticsManager.CameraSet(entity.data.mountControlConfig, entity2.state.currentFsmStateType);
			RiderCameraTacticsManager.ChangeMountStatus(entity2.state.currentFsmStateType);
		}
	}

	protected override void EnterDefaultPose()
	{
	}

	protected void SetOffsetTime(ControlProperty.EMoveType moveType)
	{
		MountEntity entity = m_entity.GetEntity<MountEntity>();
		if (entity == null)
		{
			MJLog.LogError("entity is null", ELogModule.Entity);
			return;
		}
		float magnitude = blackBoard.lastStateVelocity.magnitude;
		float theoreticalSpeedNoScale = entity.GetTheoreticalSpeedNoScale(entity.data.aliveProperty.moveSpeed, entity.data.aliveProperty.SpeedReviseRatio);
		int num = 0;
		float num2 = 0f;
		switch (moveType)
		{
		case ControlProperty.EMoveType.Air:
			num = entity.data.mountControlConfig.airMoveParam.runVelocityCurve.length;
			num2 = entity.data.mountControlConfig.airMoveParam.runVelocityCurve.keys[num - 1].time;
			break;
		case ControlProperty.EMoveType.WaterSurface:
			num = entity.data.mountControlConfig.waterSurfaceMoveParam.runVelocityCurve.length;
			num2 = entity.data.mountControlConfig.waterSurfaceMoveParam.runVelocityCurve.keys[num - 1].time;
			break;
		case ControlProperty.EMoveType.HookAir:
			num = entity.data.mountControlConfig.hookAirMoveParam.runVelocityCurve.length;
			num2 = entity.data.mountControlConfig.hookAirMoveParam.runVelocityCurve.keys[num - 1].time;
			break;
		default:
			num = entity.data.mountControlConfig.groundMoveParam.runVelocityCurve.length;
			num2 = entity.data.mountControlConfig.groundMoveParam.runVelocityCurve.keys[num - 1].time;
			break;
		}
		if (magnitude >= theoreticalSpeedNoScale)
		{
			p_offsetTime = num2;
			return;
		}
		int arrCount = (int)(num2 / TimeManager.fixedDeltaTime);
		int num3 = FindInsertPosition(arrCount, magnitude, entity, theoreticalSpeedNoScale, moveType);
		p_offsetTime = (float)(num3 + 1) * TimeManager.fixedDeltaTime;
	}

	private int FindInsertPosition(int arrCount, float target, MountEntity MountEntity, float speed, ControlProperty.EMoveType moveType)
	{
		int num = 0;
		int num2 = arrCount - 1;
		while (num <= num2)
		{
			int num3 = (num + num2) / 2;
			float num4 = (float)num3 * TimeManager.fixedDeltaTime;
			float num5 = 0f;
			if (moveType switch
			{
				ControlProperty.EMoveType.Air => MountEntity.data.mountControlConfig.airMoveParam.runVelocityCurve.Evaluate(num4), 
				ControlProperty.EMoveType.WaterSurface => MountEntity.data.mountControlConfig.waterSurfaceMoveParam.runVelocityCurve.Evaluate(num4), 
				ControlProperty.EMoveType.HookAir => MountEntity.data.mountControlConfig.hookAirMoveParam.runVelocityCurve.Evaluate(num4), 
				_ => MountEntity.data.mountControlConfig.groundMoveParam.runVelocityCurve.Evaluate(num4), 
			} * speed < target)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3 - 1;
			}
		}
		return num;
	}

	public override void OnReset()
	{
		base.OnReset();
		p_MountEntity = null;
	}

	protected override void ResetCameraOffset()
	{
		NewCameraTacticsBase tactics = CameraManager.GetTactics();
		if (tactics is RiderCameraTacticsManager || tactics is FlightChaseCameraTacticsManager || tactics is FlightChaseLookAtCameraTacticsManager)
		{
			base.ResetCameraOffset();
		}
	}
}
