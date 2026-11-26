namespace Lens.Gameplay.Modules.BigWorld.UI;

public class SkillCastNotificationArgs : BaseTransmitArgs
{
	public Entity unit;

	public SkillProperty.Skill skill;

	public override void OnReset()
	{
		base.OnReset();
		unit = null;
		skill = null;
	}
}
