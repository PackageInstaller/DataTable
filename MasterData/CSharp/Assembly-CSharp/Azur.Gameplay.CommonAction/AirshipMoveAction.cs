using System;
using Azur.Gameplay.Core;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class AirshipMoveAction : BaseCommonAction
{
	private int m_EntityId;

	private float m_Acceleration;

	private float m_TargetSpeed;

	private float m_RotationSpeed;

	private float m_ApproachDistanceThreshold;

	private bool m_ShouldDecelerate;

	private EAirshipMoveType m_MoveType;

	private float m_TranslateAcceleration;

	private float m_TranslateSpeed;

	private bool m_IsDeploy;

	private float m_WingsStateChangeTime;

	protected override void OnExecute()
	{
		if (GetConfigData<AirshipMoveData>() == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		if (!GetBlackBoardValue<int>("EntityParentID", out m_EntityId))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		EntityHandle aliveEntity = EntityManager.GetAliveEntity(m_EntityId);
		if (aliveEntity == null || aliveEntity.entity == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		AirshipMoveData airshipMoveData = GetConfigData<AirshipMoveData>();
		m_Acceleration = airshipMoveData.acceleration;
		m_TargetSpeed = airshipMoveData.targetSpeed;
		m_RotationSpeed = airshipMoveData.rotationSpeed;
		m_ApproachDistanceThreshold = airshipMoveData.approachDistanceThreshold;
		m_ShouldDecelerate = airshipMoveData.shouldDecelerate;
		m_MoveType = airshipMoveData.moveType;
		m_TranslateAcceleration = airshipMoveData.translateAcceleration;
		m_TranslateSpeed = airshipMoveData.translateSpeed;
		m_IsDeploy = airshipMoveData.isDeploy;
		m_WingsStateChangeTime = airshipMoveData.wingsStateChangeTime;
		SetStatus(ECommonActionStatus.Running);
		MoveVehicleControlData moveVehicleControlData = ClassManager.Get<MoveVehicleControlData>();
		moveVehicleControlData.actionType = EMoveVehicleActionType.AccelMove;
		moveVehicleControlData.varList = VarList.Get().AddFloat(m_Acceleration).AddFloat(m_TargetSpeed)
			.AddObject(new Action<int, Vector3>(OnMoveReachTargetFromVarList))
			.AddFloat(m_RotationSpeed)
			.AddFloat(m_ApproachDistanceThreshold)
			.AddFloat(m_ShouldDecelerate ? 1f : 0f)
			.AddFloat((float)m_MoveType)
			.AddFloat(m_TranslateAcceleration)
			.AddFloat(m_TranslateSpeed)
			.AddFloat(m_IsDeploy ? 1f : 0f)
			.AddFloat(m_WingsStateChangeTime);
		aliveEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.MoveVehicleControl, moveVehicleControlData);
		ClassManager.Free(moveVehicleControlData);
	}

	private void OnMoveReachTargetFromVarList(int step, Vector3 point)
	{
		if (GetStatus() == ECommonActionStatus.Running)
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnStop()
	{
		m_EntityId = 0;
		m_Acceleration = 0f;
		m_TargetSpeed = 0f;
		m_RotationSpeed = 0f;
		m_ApproachDistanceThreshold = 0f;
		m_ShouldDecelerate = false;
		m_MoveType = EAirshipMoveType.NormalMove;
		m_TranslateAcceleration = 0f;
		m_TranslateSpeed = 0f;
		m_IsDeploy = false;
		m_WingsStateChangeTime = 0f;
	}
}
