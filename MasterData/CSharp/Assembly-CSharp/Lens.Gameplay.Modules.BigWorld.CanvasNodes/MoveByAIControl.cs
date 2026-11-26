using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Entity/移动")]
[Description("英雄Nav寻路")]
[Name("英雄Nav寻路", 0)]
public class MoveByAIControl : ActionTask
{
	[Name("目标点", 0)]
	public BBParameter<Vector3> targetPos;

	private Vector3 m_lastPos;

	private void OnArrival()
	{
		m_lastPos = Vector3.zero;
		EndAction(success: true);
	}

	protected override void OnExecute()
	{
		if (base.entity != null && base.entity.IsValid())
		{
			Entity entity = base.entity.entity;
			m_lastPos = entity.transform.position;
			AliveData obj = base.entity.entity.data as AliveData;
			if (obj.characterControlProperty.navmeshAgent.InPathing)
			{
				base.entity.entity.Transmit(ETransmitType.CastInput, null);
			}
			obj.controlProperty.SetMovementDirectionType(EMovementDirectionType.NavAgent);
			using SetAIDestinationArgs setAIDestinationArgs = ClassManager.Get<SetAIDestinationArgs>();
			setAIDestinationArgs.destination = targetPos.value;
			setAIDestinationArgs.arriveCallback = OnArrival;
			entity.Transmit(ETransmitType.SetAIDestination, setAIDestinationArgs);
			return;
		}
		EndAction(success: false);
	}

	protected override void OnUpdate()
	{
		if ((double)Vector3.Distance(targetPos.value, m_lastPos) <= 0.5)
		{
			entity.entity.Transmit(ETransmitType.CastInput, null);
			EndAction(success: true);
		}
		else
		{
			m_lastPos = entity.entity.transform.position;
		}
	}

	protected override void OnStop()
	{
	}

	public override void OnDrawGizmosSelected()
	{
	}
}
