namespace Lens.Gameplay.Modules.BigWorld;

public class AcquireSkillTransmitArgs : BaseTransmitArgs
{
	public int slot;

	public int skillId;

	public int level;

	public override void OnReset()
	{
		base.OnReset();
		slot = 0;
		skillId = 0;
	}
}
