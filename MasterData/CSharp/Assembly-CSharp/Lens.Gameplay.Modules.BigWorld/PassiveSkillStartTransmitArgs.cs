namespace Lens.Gameplay.Modules.BigWorld;

public class PassiveSkillStartTransmitArgs : BaseTransmitArgs
{
	public int skillId;

	public int skillIndex;

	public bool switchSkillIndex;

	public CustomBattleVerifyInfo verifyInfo;

	public override void OnReset()
	{
		skillId = 0;
		skillIndex = 0;
		switchSkillIndex = false;
		verifyInfo = CustomBattleVerifyInfo.s_null;
		base.OnReset();
	}
}
