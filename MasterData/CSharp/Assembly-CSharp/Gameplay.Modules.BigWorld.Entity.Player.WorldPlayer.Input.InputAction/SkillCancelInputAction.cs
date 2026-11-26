using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Gameplay.Modules.BigWorld.Entity.Player.WorldPlayer.Input.InputAction;

public class SkillCancelInputAction : PlayerInputAction
{
	protected override void OnInputKey(bool isPress)
	{
		base.OnInputKey(isPress);
		if (!CheckLock())
		{
			OnSkillCancel(isPress);
		}
	}

	private void OnSkillCancel(bool isPress)
	{
		if (!isPress)
		{
			return;
		}
		AliveEntity aliveEntity = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity as AliveEntity;
		SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, 1);
		IReadOnlyList<int> listVal = TDGameTable.GetData("WORLD_PUZZLE_PLAYABLE_AIM").listVal;
		if (skill.id == listVal.get_Item(0) && GetNormalAttackSkill() != null)
		{
			SkillSyncInfo skillSyncInfo = aliveEntity?.data.skillSyncInfo;
			if (skillSyncInfo != null)
			{
				bool flag = skillSyncInfo.curSkillId == listVal.get_Item(1);
				bool flag2 = skillSyncInfo.curSkillId == -1 && (skillSyncInfo.nextSkillId == listVal.get_Item(1) || skillSyncInfo.nextSkillId == -1);
				if (flag | flag2)
				{
					return;
				}
			}
		}
		if (aliveEntity != null)
		{
			SkillStopTransmitArgs args = ClassManager.Get<SkillStopTransmitArgs>();
			aliveEntity.Transmit(ETransmitType.SkillStop, args);
		}
	}

	private SkillProperty.Skill GetNormalAttackSkill()
	{
		ESkillSlotType slotType = ESkillSlotType.Attack;
		if (!(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity?.entity is AliveEntity aliveEntity))
		{
			return null;
		}
		aliveEntity.data.skillProperty.GetSkillBySlot((int)slotType);
		return aliveEntity.data.skillProperty.GetSkillBySlot(1);
	}

	private SkillProperty.Skill GetSkill(EntityHandle aliveEntity, int slot)
	{
		return aliveEntity?.GetEntity<AliveEntity>()?.data.skillProperty.GetSkillBySlot(slot);
	}
}
