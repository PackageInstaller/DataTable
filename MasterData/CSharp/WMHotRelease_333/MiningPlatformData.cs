using System.Collections.Generic;

public class MiningPlatformData : PlatformBaseData
{
	public int ProductionNum { get; private set; }

	public int ProductionTime { get; private set; }

	public int CostPower { get; private set; }

	public MiningPlatformData(string position, PlatformType id, int lv, bool isUnlock, Dictionary<int, PlatformDutyPosInfo> DutyPosInfo, Dictionary<int, PlatformChildData> ChildDataDic)
		: base(position, id, lv, isUnlock, DutyPosInfo, ChildDataDic)
	{
	}

	public override void RefreshInfo()
	{
		ProductionNum = int.Parse(PlatformConfig.get_Item("production"));
		ProductionTime = int.Parse(PlatformConfig.get_Item("product_time"));
		CostPower = int.Parse(PlatformConfig.get_Item("cost_power"));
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
