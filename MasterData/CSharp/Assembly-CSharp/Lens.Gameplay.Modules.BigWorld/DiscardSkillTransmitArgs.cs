namespace Lens.Gameplay.Modules.BigWorld;

public class DiscardSkillTransmitArgs : BaseTransmitArgs
{
	public int skillId;

	public int slot;

	public override void OnReset()
	{
		base.OnReset();
		slot = 0;
	}
}
