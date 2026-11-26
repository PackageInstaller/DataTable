namespace Lens.Gameplay.Modules.BigWorld;

public class UIChargingSkillEventArgs : BaseEventArgs
{
	public int skillId;

	public float chargeProcess;

	public int count;

	public int curIndex;

	public EChargingSkillStatus status;

	public int configId;

	public override void OnReset()
	{
		skillId = 0;
		chargeProcess = 0f;
		count = 0;
		curIndex = 0;
		status = EChargingSkillStatus.Start;
		base.OnReset();
	}
}
