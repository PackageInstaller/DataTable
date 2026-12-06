public class OnTimelineAnimEventParam : IParam
{
	public string animState;

	public BaseUnitView unitView;

	public override void Clear()
	{
		animState = null;
		unitView = null;
	}
}
