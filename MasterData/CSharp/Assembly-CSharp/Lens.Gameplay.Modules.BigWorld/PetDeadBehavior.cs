using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetDeadBehavior : FluentBehavior
{
	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		aliveEntity.entity?.Transmit(ETransmitType.PetStartExit, null);
		WaitAction waitAction = ClassManager.Get<WaitAction>();
		waitAction.waitType = WaitAction.WaitType.UntilCanMove;
		m_actions.Enqueue((EntityAction)waitAction);
		MoveDirectionAction moveDirectionAction = ClassManager.Get<MoveDirectionAction>();
		moveDirectionAction.finishCondition = MoveDirectionAction.FinishCondition.Time;
		moveDirectionAction.duration = 1f;
		moveDirectionAction.isFadeIn = false;
		moveDirectionAction.fadeTime = 1f;
		moveDirectionAction.startFadeTime = TimeManager.globalTime + moveDirectionAction.duration - moveDirectionAction.fadeTime;
		moveDirectionAction.direction = -aliveEntity.entity.data.transform.forward.ToVector2XZ();
		m_actions.Enqueue((EntityAction)moveDirectionAction);
		SetEntityDisplayAction setEntityDisplayAction = ClassManager.Get<SetEntityDisplayAction>();
		setEntityDisplayAction.isShow = false;
		m_actions.Enqueue((EntityAction)setEntityDisplayAction);
	}

	public override void OnStart()
	{
		base.OnStart();
		MovementUtility.StopMove(m_entity);
		if (m_entity.entity.data is PetData petData)
		{
			petData.SetIsManualStopBT(isStop: true);
		}
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.Die);
		m_entity.entity.handler.boardCastEventHandler?.Invoke(EBoardCastEventType.OnDeadBehaviourStart, 0);
	}

	public override void OnFinish()
	{
		base.OnFinish();
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.None);
		m_entity.GetEntity<AliveEntity>().handler.boardCastEventHandler?.Invoke(EBoardCastEventType.OnDeadBehaviourEnd, 0);
	}

	public override void OnUpdate()
	{
		base.OnUpdate();
	}

	private bool IsUnderControl()
	{
		ControlProperty controlProperty = m_entity.GetEntity<AliveEntity>().data.controlProperty;
		if (!controlProperty.HasControlElement(EControlElementType.KnockUp) && !controlProperty.HasControlElement(EControlElementType.Down) && !controlProperty.HasControlElement(EControlElementType.KnockBack) && !controlProperty.HasControlElement(EControlElementType.Stun) && !controlProperty.HasControlElement(EControlElementType.Bond) && !controlProperty.HasControlElement(EControlElementType.Sleep))
		{
			return controlProperty.HasControlElement(EControlElementType.MindControl);
		}
		return true;
	}
}
