using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetUltimateCameraStartAction : EntityAction
{
	public Vector2 m_direction;

	public override void OnEnter()
	{
		base.OnEnter();
		using PetUltimateBehaviorArgs petUltimateBehaviorArgs = ClassManager.Get<PetUltimateBehaviorArgs>();
		petUltimateBehaviorArgs.behaviorType = EFluentBehaviorType.PetUltimate;
		petUltimateBehaviorArgs.direction = m_direction;
		m_entity.entity.Transmit(ETransmitType.PetUltimateCamera, petUltimateBehaviorArgs);
	}

	public override bool IsFinished()
	{
		return true;
	}
}
