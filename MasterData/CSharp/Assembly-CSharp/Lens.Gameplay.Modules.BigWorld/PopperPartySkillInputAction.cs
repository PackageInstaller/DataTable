using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;

namespace Lens.Gameplay.Modules.BigWorld;

public class PopperPartySkillInputAction : PlayerSkillInputAction
{
	protected override void OnKeyDown()
	{
		base.OnKeyDown();
		if (CanCast())
		{
			SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.PopperPartySkill));
			if (skill != null && skill.config.inputTriggerType == 0)
			{
				OnSkill(EInputEventType.PopperPartySkill, GetSkillSlotType(EInputEventType.PopperPartySkill), EInputTriggerType.Down);
			}
		}
	}

	protected override bool OnKeyPress(float pressedTime)
	{
		base.OnKeyPress(pressedTime);
		if (!CanCast())
		{
			return false;
		}
		SkillProperty.Skill skill = GetSkill(m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity, (int)GetSkillSlotType(EInputEventType.PopperPartySkill));
		if (skill == null || skill.config.inputTriggerType != 1 || (float)skill.config.holdTriggerTime > pressedTime * 1000f)
		{
			return false;
		}
		return OnSkill(EInputEventType.PopperPartySkill, GetSkillSlotType(EInputEventType.PopperPartySkill), EInputTriggerType.Press);
	}

	private bool CanCast()
	{
		if (!CheckCanInput())
		{
			return false;
		}
		EntityHandle entityHandle = m_playerEntity.GetEntity<PlayerEntity>()?.data.controllingEntity;
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		if (!AzurWorld.popperPartyMgr.IsInPopperPary())
		{
			return false;
		}
		if (!StoreManager.GetStore<PopperPartyStore>().CanTriggerSkill())
		{
			return false;
		}
		return true;
	}
}
