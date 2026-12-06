public class ActiveSkillEnterCDCheckParam : IParam
{
	public BaseUnitCtrl Unit;

	public int SkillId = -1;

	public int ChangeCD;

	public int SetCD = -1;

	public PerformData PerformData;

	public override void Clear()
	{
		Unit = null;
		SkillId = -1;
		ChangeCD = 0;
		SetCD = -1;
		PerformData = null;
	}
}
