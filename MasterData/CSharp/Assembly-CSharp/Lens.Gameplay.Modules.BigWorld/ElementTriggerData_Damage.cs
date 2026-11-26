namespace Lens.Gameplay.Modules.BigWorld;

public class ElementTriggerData_Damage : ElementTriggerDataBase, IElementTrigger_Damage, IElementTrigger_Element, IElementTrigger_Skill
{
	public int ElementConfigID { get; set; }

	public EDamageType DamageType { get; set; }

	public EDamageElementalType DamageElementalType { get; set; }

	public int SkillSlot { get; set; }

	public int SkillId { get; set; }

	public override void OnReset()
	{
		base.OnReset();
		ElementConfigID = 0;
		DamageType = EDamageType.None;
		DamageElementalType = EDamageElementalType.None;
		SkillSlot = 0;
		SkillId = 0;
	}
}
