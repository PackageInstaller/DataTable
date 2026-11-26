namespace Lens.Gameplay.Modules.BigWorld;

public class SwitchSkillIndexArgs : BaseTransmitArgs
{
	public int originalSkillID;

	public int skillId;

	public int index;

	public override void OnReset()
	{
		originalSkillID = 0;
		skillId = 0;
		index = 0;
		base.OnReset();
	}
}
