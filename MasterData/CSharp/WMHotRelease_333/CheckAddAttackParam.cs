public class CheckAddAttackParam : IParam
{
	public int SkillId = -1;

	public BaseUnitCtrl Attacker;

	public BaseUnitCtrl Target;

	public DamageType DamageType;

	public PerformData PerformData;

	public override void Clear()
	{
		SkillId = -1;
		Attacker = null;
		Target = null;
		DamageType = DamageType.None;
		PerformData = null;
	}
}
