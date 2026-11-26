using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoBackToCardBehavior : FluentBehavior
{
	public MyVector3 exitDirection;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		PlayDissolveAction playDissolveAction = ClassManager.Get<PlayDissolveAction>();
		playDissolveAction.dissolveTime = BattleConfigManager.Data.petSwitchExitDissolveTime;
		playDissolveAction.isShow = false;
		m_actions.Enqueue((EntityAction)playDissolveAction);
		MoveDirectionAction moveDirectionAction = ClassManager.Get<MoveDirectionAction>();
		moveDirectionAction.finishCondition = MoveDirectionAction.FinishCondition.Time;
		moveDirectionAction.duration = BattleConfigManager.Data.petExitDuration;
		moveDirectionAction.isExiting = true;
		moveDirectionAction.direction = exitDirection.ToVector2XZ();
		m_actions.Enqueue((EntityAction)moveDirectionAction);
		SetEntityDisplayAction setEntityDisplayAction = ClassManager.Get<SetEntityDisplayAction>();
		setEntityDisplayAction.isShow = false;
		setEntityDisplayAction.position = Vector3.zero;
		setEntityDisplayAction.rotation = Quaternion.identity;
		setEntityDisplayAction.isSvrSync = false;
		m_actions.Enqueue((EntityAction)setEntityDisplayAction);
	}

	public override void OnStart()
	{
		base.OnStart();
		if (Macro.IsKiboRingSimulator)
		{
			AliveEntity entity = m_entity.GetEntity<AliveEntity>();
			if (entity.ai.isRunning)
			{
				entity.ai?.StopGraph();
			}
		}
	}

	public override void OnFinish()
	{
	}
}
