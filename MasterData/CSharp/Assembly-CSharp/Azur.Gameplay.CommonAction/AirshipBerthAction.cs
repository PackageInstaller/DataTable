using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.CommonAction;

public class AirshipBerthAction : BaseCommonAction
{
	private int m_EntityId;

	private float m_CurrentTimer;

	private float m_BerthTime;

	protected override void OnExecute()
	{
		if (GetConfigData<AirshipBerthActionData>() == null)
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
		if (aliveEntity == null || aliveEntity.GetEntity<AliveEntity>() == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		AirshipBerthActionData airshipBerthActionData = GetConfigData<AirshipBerthActionData>();
		m_BerthTime = airshipBerthActionData.berthTime;
		m_CurrentTimer = 0f;
		MoveVehicleControlData moveVehicleControlData = ClassManager.Get<MoveVehicleControlData>();
		moveVehicleControlData.actionType = EMoveVehicleActionType.Wait;
		moveVehicleControlData.varList = null;
		aliveEntity.GetEntity<AliveEntity>().Transmit(ETransmitType.MoveVehicleControl, moveVehicleControlData);
		ClassManager.Free(moveVehicleControlData);
		SetStatus(ECommonActionStatus.Running);
	}

	protected override void OnUpdate(float deltaTime)
	{
		m_CurrentTimer += deltaTime;
		if (m_CurrentTimer >= m_BerthTime)
		{
			SetStatus(ECommonActionStatus.Success);
		}
	}

	protected override void OnStop()
	{
		m_EntityId = 0;
		m_CurrentTimer = 0f;
		m_BerthTime = 0f;
	}
}
