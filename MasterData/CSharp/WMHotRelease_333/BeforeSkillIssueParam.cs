public class BeforeSkillIssueParam : IParam
{
	public BaseUnitCtrl unit;

	public SkillInfo skill;

	public override void Clear()
	{
		unit = null;
		skill = null;
	}
}
