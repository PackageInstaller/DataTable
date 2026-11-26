namespace Lens.Gameplay.Modules.BigWorld;

public class PetResponseInputKeyCondition : PetResponseConditionhBase
{
	public const int petSkillTagInput = 5;

	protected override bool OnCheckCondition(PetResponseConditionArgs args, out SkillProperty.Skill _skill, out int eventId)
	{
		_skill = null;
		eventId = args.skillEvent;
		if (args is PetResponseInputConditionArgs)
		{
			PetResponseInputConditionArgs petResponseInputConditionArgs = args as PetResponseInputConditionArgs;
			SkillProperty.Skill skillByHeroSkillEvent = GetSkillByHeroSkillEvent(5);
			if (skillByHeroSkillEvent != null && skillByHeroSkillEvent.config.GetPetSkillLogicTag().get_Item(5) == (float)petResponseInputConditionArgs.inputKeyType)
			{
				_skill = skillByHeroSkillEvent;
				eventId = 5;
			}
		}
		return _skill != null;
	}
}
