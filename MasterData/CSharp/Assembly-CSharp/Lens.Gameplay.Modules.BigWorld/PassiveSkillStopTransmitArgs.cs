namespace Lens.Gameplay.Modules.BigWorld;

public class PassiveSkillStopTransmitArgs : BaseTransmitArgs
{
	public int skillId;

	public override void OnReset()
	{
		skillId = 0;
		base.OnReset();
	}
}
