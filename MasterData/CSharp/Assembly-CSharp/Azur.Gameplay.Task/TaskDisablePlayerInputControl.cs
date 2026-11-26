using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskDisablePlayerInputControl : TaskKeepCommonControl
{
	private TaskDisablePlayerInputController taskData => TryGetControllerData<TaskDisablePlayerInputController>();

	protected override void DoControlStart()
	{
		if (!m_applied && taskData != null)
		{
			m_applied = true;
			ApplyInputMask(canUse: false);
		}
	}

	protected override void DoControlEnd()
	{
		if (m_applied)
		{
			m_applied = false;
			ApplyInputMask(canUse: true);
		}
	}

	private void ApplyInputMask(bool canUse)
	{
		if (taskData == null)
		{
			return;
		}
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || !controllingHeroEntity.IsValid())
		{
			return;
		}
		AliveEntity entity = controllingHeroEntity.GetEntity<AliveEntity>();
		if (entity != null && entity.data != null && entity.data.controlProperty != null)
		{
			ControlProperty controlProperty = entity.data.controlProperty;
			int inputMask = taskData.inputMask;
			if ((inputMask & 1) != 0)
			{
				controlProperty.SetCanAttack(canUse);
			}
			if ((inputMask & 2) != 0)
			{
				controlProperty.SetCanSkill(canUse);
			}
			if ((inputMask & 4) != 0)
			{
				controlProperty.SetFreezeSkillSlot(ESkillSlotType.Evade, canUse);
			}
			if ((inputMask & 8) != 0)
			{
				controlProperty.SetFreezeSkillSlot(ESkillSlotType.Jump, canUse);
			}
			if ((inputMask & 0x10) != 0)
			{
				controlProperty.SetCanMove(canUse);
			}
			if ((inputMask & 0x20) != 0)
			{
				controlProperty.SetCanRotate(canUse);
			}
		}
	}
}
