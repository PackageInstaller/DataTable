namespace Lens.Gameplay.Modules.BigWorld;

public class CDReadyTriggerParams : BaseTriggerParams
{
	public EntityHandle entity;

	public SkillProperty.Skill skill;

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
		skill = null;
	}
}
