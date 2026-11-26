namespace Lens.Gameplay.Modules.BigWorld;

public class OnSkillStopTransmitArgs : BaseTransmitArgs
{
	public int skillId;

	public int subSkillId = -1;

	public override void OnReset()
	{
		skillId = -1;
	}
}
