namespace Lens.Gameplay.Modules.BigWorld;

public class OnSkillStartTransmitArgs : BaseTransmitArgs
{
	public int skillId;

	public int subSkillIndex;

	public int skillSlot;

	public override void OnReset()
	{
		skillId = -1;
		subSkillIndex = -1;
		skillSlot = -1;
	}
}
