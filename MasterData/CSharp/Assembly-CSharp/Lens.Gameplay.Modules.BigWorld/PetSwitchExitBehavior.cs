using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class PetSwitchExitBehavior : FluentBehavior
{
	public MyVector3 exitDirection;

	private bool isForceSwitch;

	public bool isSvrSync;

	public bool isNotMove;

	public override void Initialize(EntityHandle aliveEntity)
	{
		base.Initialize(aliveEntity);
		aliveEntity.entity.Transmit(ETransmitType.PetStartExit, null);
		if (m_entity.entity.data is PetData petData)
		{
			petData.SetIsManualStopBT(isStop: true);
		}
		if (IsUnderControl())
		{
			WaitAction waitAction = ClassManager.Get<WaitAction>();
			waitAction.waitType = WaitAction.WaitType.UntilCanMove;
			m_actions.Enqueue((EntityAction)waitAction);
		}
		SetPetStayAction setPetStayAction = ClassManager.Get<SetPetStayAction>();
		setPetStayAction.isStay = false;
		m_actions.Enqueue((EntityAction)setPetStayAction);
		PlayDissolveAction playDissolveAction = ClassManager.Get<PlayDissolveAction>();
		playDissolveAction.dissolveTime = (isNotMove ? (BattleConfigManager.Data.petSwitchExitDissolveTime * 0.4f) : BattleConfigManager.Data.petSwitchExitDissolveTime);
		playDissolveAction.isShow = false;
		m_actions.Enqueue((EntityAction)playDissolveAction);
		if (!isSvrSync)
		{
			if (!isNotMove)
			{
				MoveDirectionAction moveDirectionAction = ClassManager.Get<MoveDirectionAction>();
				moveDirectionAction.finishCondition = MoveDirectionAction.FinishCondition.Time;
				moveDirectionAction.duration = BattleConfigManager.Data.petExitDuration;
				moveDirectionAction.isExiting = true;
				moveDirectionAction.direction = exitDirection.ToVector2XZ();
				m_actions.Enqueue((EntityAction)moveDirectionAction);
			}
			else
			{
				string petHideShowHideEffectName = BattleConfigManager.Data.petHideShowHideEffectName;
				if (!string.IsNullOrEmpty(petHideShowHideEffectName))
				{
					MediaPackUtility.MediaPackPlayOnPosition(petHideShowHideEffectName, 5f, aliveEntity.entity.data.GetPosition(), aliveEntity.entity.data.GetRotation());
				}
				WaitAction waitAction2 = ClassManager.Get<WaitAction>();
				waitAction2.waitType = WaitAction.WaitType.Time;
				waitAction2.time = BattleConfigManager.Data.petSwitchExitDissolveTime * 0.4f;
				m_actions.Enqueue((EntityAction)waitAction2);
			}
			SetEntityDisplayAction setEntityDisplayAction = ClassManager.Get<SetEntityDisplayAction>();
			setEntityDisplayAction.isShow = false;
			setEntityDisplayAction.isSvrSync = false;
			m_actions.Enqueue((EntityAction)setEntityDisplayAction);
		}
		else
		{
			SetEntityDisplayAction setEntityDisplayAction2 = ClassManager.Get<SetEntityDisplayAction>();
			setEntityDisplayAction2.isShow = false;
			setEntityDisplayAction2.isSvrSync = true;
			setEntityDisplayAction2.delayTime = BattleConfigManager.Data.petSwitchExitDissolveTime;
			m_actions.Enqueue((EntityAction)setEntityDisplayAction2);
		}
	}

	public override void OnStart()
	{
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.SwitchExit);
		base.OnStart();
		if (m_entity.entity.data is PetData petData)
		{
			petData.remoteSwitch = false;
			petData.SetPetState(0);
		}
	}

	public override void OnFinish()
	{
		m_entity.entity.Transmit(ETransmitType.PetExitFinish, null);
		m_entity.GetEntity<AliveEntity>().data.SetFluentBehaviorType(EFluentBehaviorType.None);
		base.OnFinish();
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

	public override void OnReset()
	{
		base.OnReset();
	}
}
