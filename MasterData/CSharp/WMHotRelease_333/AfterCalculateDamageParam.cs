public class AfterCalculateDamageParam : IParam
{
	public int DamageValue;

	public int SkillId;

	public DamageType DamageType;

	public BaseUnitCtrl Target;

	public BaseUnitCtrl Attacker;

	public PerformData PerformData;

	public UnitForces AttackerUnitForces;

	public override void Clear()
	{
		DamageValue = 0;
		SkillId = -1;
		DamageType = DamageType.None;
		Target = null;
		Attacker = null;
		PerformData = null;
		AttackerUnitForces = UnitForces.None;
	}
}
