namespace Lens.Gameplay.Modules.BigWorld;

public class SkillStopTransmitArgs : BaseTransmitArgs
{
	public bool stopNormalAttack = true;

	public int nextSkillId;

	public int nextSkillIndex;

	public bool ignoreSkillCd;

	public MyVector2 nextSkillDirection;

	public bool lockSkillCast;

	public bool costHint = true;

	public bool useNextDirection;

	public override void OnReset()
	{
		ignoreSkillCd = false;
		lockSkillCast = false;
		nextSkillId = 0;
		nextSkillIndex = 0;
		stopNormalAttack = true;
		nextSkillDirection = MyVector2.zero;
		base.OnReset();
		costHint = true;
		useNextDirection = false;
	}
}
