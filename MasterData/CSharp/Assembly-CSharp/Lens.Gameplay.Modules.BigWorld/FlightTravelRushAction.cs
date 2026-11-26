using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class FlightTravelRushAction : PlayerSkillInputAction, IInputUpdate
{
	private bool m_Pressed;

	protected override void OnInputKey(bool ispress)
	{
		base.OnInputKey(ispress);
		OnCharacterEvade(ispress);
	}

	private bool CheckElementLayerCount(AliveEntity entity)
	{
		List<int> elementIdsByTag = entity.data.elementProperty.GetElementIdsByTag(EElementTag.FlightTravelRushSp);
		int num = 0;
		if (elementIdsByTag != null)
		{
			for (int i = 0; i < elementIdsByTag.Count; i++)
			{
				int elementId = elementIdsByTag.get_Item(i);
				BaseElement existElement = entity.data.elementProperty.GetExistElement(elementId);
				num += existElement.numberLayers;
			}
		}
		return num >= 100;
	}

	private void OnCharacterEvade(bool isPress)
	{
		if (!isPress)
		{
			m_Pressed = isPress;
		}
		else
		{
			if (!CheckCanInput() || Macro.FORBID_PLAYER_INPUT || !(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity) || !StateSkillLagTimeCheck(aliveEntity.state, ESkillSlotType.FlightBoostSkill) || !SkillCastCheck(EInputEventType.FlightRush, ESkillSlotType.FlightBoostSkill))
			{
				return;
			}
			m_Pressed = isPress;
			SkillProperty.Skill skillBySlot = aliveEntity.data.skillProperty.GetSkillBySlot(755);
			if (skillBySlot != null)
			{
				using (SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>())
				{
					skillTransmitArgs.slot = 755;
					skillTransmitArgs.direction = aliveEntity.transform.forward.ToVector2XZ();
					skillTransmitArgs.isRotateToTarget = false;
					skillTransmitArgs.skillId = skillBySlot.id;
					aliveEntity.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
				}
			}
		}
	}
}
