using System.Collections.Generic;

public class TransportPlatformData : PlatformBaseData
{
	public int MaxTogetherNum;

	public TransportPlatformData(string position, PlatformType id, int lv, bool isUnlock, Dictionary<int, PlatformDutyPosInfo> DutyPosInfo, Dictionary<int, PlatformChildData> ChildDataDic)
		: base(position, id, lv, isUnlock, DutyPosInfo, ChildDataDic)
	{
	}

	public override void RefreshInfo()
	{
		MaxTogetherNum = int.Parse(PlatformConfig.get_Item("max_route"));
	}

	public override PlatformWorkState GetState()
	{
		return PlatformWorkState.Work;
	}

	public int GetUnlockChildCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, PlatformChildData> item in ChildDataDic)
		{
			if (item.Value.IsUnlock)
			{
				num++;
			}
		}
		return num;
	}
}
