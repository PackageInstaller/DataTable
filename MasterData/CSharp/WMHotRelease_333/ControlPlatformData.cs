using System.Collections.Generic;

public class ControlPlatformData(string position, PlatformType id, int lv, bool isUnlock, Dictionary<int, PlatformDutyPosInfo> DutyPosInfo, Dictionary<int, PlatformChildData> ChildDataDic) : PlatformBaseData(position, id, lv, isUnlock, DutyPosInfo, ChildDataDic)
{
	public float WorkEfficiency { get; private set; } = 1f;

	public float Tired { get; private set; } = 1f;

	public int DutyPosCount { get; private set; }

	public override void RefreshInfo()
	{
		WorkEfficiency = 1f;
		Tired = 1f;
	}

	public override PlatformWorkState GetState()
	{
		int num = 0;
		foreach (PlatformDutyPosInfo value in DutyPosInfo.Values)
		{
			if (value.CardId != 0)
			{
				num++;
			}
		}
		if (num == 0)
		{
			return PlatformWorkState.Stop;
		}
		return PlatformWorkState.Work;
	}
}
