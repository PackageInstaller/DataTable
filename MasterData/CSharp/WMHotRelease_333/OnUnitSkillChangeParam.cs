public class OnUnitSkillChangeParam : IParam
{
	public int oldSkillId;

	public int newSkillId;

	public BaseUnitCtrl unit;

	public override void Clear()
	{
		oldSkillId = -1;
		newSkillId = -1;
		unit = null;
	}
}
