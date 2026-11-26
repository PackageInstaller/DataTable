using Cysharp.Threading.Tasks;
using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class SimulationControlSystem : ISystem, IClass, IUpdate, ITransmit
{
	public static bool isSimulatingOperation;

	private Transform m_followTarget;

	private EntityHandle m_entityHandle;

	private ETrackTargetType m_trackTargetType;

	private Vector3 m_targetPos;

	private AliveEntity m_entity => m_entityHandle.GetEntity<AliveEntity>();

	public string className { get; set; } = "SimulationControlSystem";

	public bool isUpdateFrameAble { get; } = true;

	public bool staticBeforeUpdateCondition => false;

	public bool staticLateUpdateCondition => false;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public async UniTask Initialize(EntityHandle entity)
	{
		m_entityHandle = entity;
	}

	public void OnBeforeUpdate()
	{
	}

	void IUpdate.OnUpdateDeltaTime(float deltaTime)
	{
		if (!isSimulatingOperation)
		{
			return;
		}
		if (m_trackTargetType == ETrackTargetType.pos)
		{
			if (Vector3.Distance(m_entity.transform.position, m_targetPos) <= 0.1f)
			{
				m_entity.data.characterControlProperty.SetMoveAxis(Vector2.zero);
				isSimulatingOperation = false;
				m_entity.handler.autoMoveHandler.Invoke(EMoveState.MoveCompleted);
			}
			else
			{
				Vector3 normalized = (m_targetPos - m_entity.transform.position).normalized;
				m_entity.data.characterControlProperty.SetMoveAxis(new Vector2(normalized.x, normalized.z));
			}
		}
		else if (m_trackTargetType == ETrackTargetType.Transform && !(m_followTarget == null))
		{
			if (Vector3.Distance(m_entity.transform.position, m_followTarget.transform.position) <= 0.1f)
			{
				m_entity.data.characterControlProperty.SetMoveAxis(Vector2.zero);
				isSimulatingOperation = false;
				m_entity.handler.autoMoveHandler.Invoke(EMoveState.MoveCompleted);
			}
			else
			{
				Vector3 normalized2 = (m_followTarget.transform.position - m_entity.transform.position).normalized;
				m_entity.data.characterControlProperty.SetMoveAxis(new Vector2(normalized2.x, normalized2.z));
			}
		}
	}

	public void OnLateUpdate()
	{
	}

	public void OnReset()
	{
		m_trackTargetType = ETrackTargetType.None;
	}

	public void OnTransmit(ETransmitType type, ITransmitArgs args)
	{
		switch (type)
		{
		case ETransmitType.MoveToLocation:
		{
			if (isSimulatingOperation)
			{
				m_entity.handler.autoMoveHandler.Invoke(EMoveState.MoveInterrupted);
			}
			MoveToLocationTransmitArgs moveToLocationTransmitArgs = args as MoveToLocationTransmitArgs;
			isSimulatingOperation = true;
			m_trackTargetType = moveToLocationTransmitArgs.trackTargetType;
			m_targetPos = moveToLocationTransmitArgs.pos;
			m_followTarget = moveToLocationTransmitArgs.followTarget;
			break;
		}
		case ETransmitType.CancelMoveToLocation:
			m_entity.handler.autoMoveHandler.Invoke(EMoveState.MoveCancelled);
			isSimulatingOperation = false;
			m_targetPos = Vector3.zero;
			m_followTarget = null;
			m_trackTargetType = ETrackTargetType.None;
			break;
		}
	}
}
