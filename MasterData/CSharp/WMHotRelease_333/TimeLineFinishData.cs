public class TimeLineFinishData : BattlePerformData
{
	public bool NeedWaitFinish { get; private set; } = true;

	public int UnitDynamicId { get; private set; } = -1;

	public void Init(int unitDynamicId, bool needWaitFinish)
	{
		NeedWaitFinish = needWaitFinish;
		UnitDynamicId = unitDynamicId;
	}

	public override void Clear()
	{
		base.Clear();
		NeedWaitFinish = true;
		UnitDynamicId = -1;
	}

	public void OnFinishEvent()
	{
		NeedWaitFinish = false;
	}
}
