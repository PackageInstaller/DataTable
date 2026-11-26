namespace Lens.Gameplay.Modules.BigWorld;

public class JointStrikeSkillArgs : BaseEventArgs
{
	public int skillId;

	public bool succeed;

	public override void OnReset()
	{
		skillId = 0;
		base.OnReset();
	}
}
