namespace Lens.Gameplay.Modules.BigWorld;

public class ElementTriggerData_Skill : ElementTriggerDataBase, IElementTrigger_Skill
{
	public int SkillSlot { get; set; }

	public int SkillId { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		SkillSlot = 0;
		SkillId = 0;
	}
}
