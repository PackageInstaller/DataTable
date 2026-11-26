namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseSkillEventCondition : PetResponseConditionhBase
{
	protected override bool OnCheckCondition(PetResponseConditionArgs args, out SkillProperty.Skill _skill, out int eventId)
	{
		eventId = args.skillEvent;
		_skill = GetSkillByHeroSkillEvent(args.skillEvent);
		return _skill != null;
	}
}
