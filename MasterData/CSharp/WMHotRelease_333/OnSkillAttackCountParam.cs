public class OnSkillAttackCountParam : IParam
{
	public BaseUnitCtrl Attacker;

	public int SkillId;

	public int Count;

	public PerformData PerformData;

	public override void Clear()
	{
		SkillId = -1;
		Count = -1;
		Attacker = null;
		PerformData = null;
	}
}
