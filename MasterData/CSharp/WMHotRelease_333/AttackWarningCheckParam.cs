public class AttackWarningCheckParam : IParam
{
	public BaseUnitCtrl Target;

	public GridVector TargetPos;

	public PerformData PerformData;

	public override void Clear()
	{
		Target = null;
		TargetPos = null;
		PerformData = null;
	}
}
