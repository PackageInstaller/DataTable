namespace Lens.Gameplay.Modules.BigWorld;

public class SkillProcessEventArgs : BaseEventArgs
{
	public int curSkillId;

	public float process;

	public override void OnReset()
	{
		base.OnReset();
		curSkillId = 0;
		process = 0f;
	}
}
