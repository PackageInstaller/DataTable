public class OnAfterDamageEventParam : IParam
{
	public DamageType damageType;

	public BaseUnitCtrl target;

	public BaseUnitCtrl attacker;

	public int SkillId = -1;

	public PerformData PerformData;

	public GridVector hitPos;

	public override void Clear()
	{
		damageType = DamageType.None;
		target = null;
		attacker = null;
		PerformData = null;
		hitPos = GridVector.INVALID;
		SkillId = -1;
	}
}
