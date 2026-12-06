public class OnCheckBloodDrainParam : IParam
{
	public int DamageValue;

	public int SkillId = -1;

	public DamageType DamageType;

	public BaseUnitCtrl Target;

	public BaseUnitCtrl Attacker;

	public PerformData PerformData;

	public override void Clear()
	{
		DamageValue = 0;
		SkillId = -1;
		DamageType = DamageType.None;
		Target = null;
		Attacker = null;
		PerformData = null;
	}
}
