using System.Collections.Generic;

public class DormitoryPlatformData : PlatformBaseData
{
	public int DutyPosCount { get; set; }

	public DormitoryPlatformData(string position, PlatformType id, int lv, bool isUnlock, Dictionary<int, PlatformDutyPosInfo> DutyPosInfo, Dictionary<int, PlatformChildData> ChildDataDic)
		: base(position, id, lv, isUnlock, DutyPosInfo, ChildDataDic)
	{
	}

	public override void RefreshInfo()
	{
	}

	public override PlatformWorkState GetState()
	{
		return PlatformWorkState.Work;
	}
}
