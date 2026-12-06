using System.Collections.Generic;

public class PowerPlatformData : PlatformBaseData
{
	public int MaxPowerNum;

	public int AddPower;

	public PowerPlatformData(string position, PlatformType id, int lv, bool isUnlock, Dictionary<int, PlatformDutyPosInfo> DutyPosInfo, Dictionary<int, PlatformChildData> ChildDataDic)
		: base(position, id, lv, isUnlock, DutyPosInfo, ChildDataDic)
	{
	}

	public override void RefreshInfo()
	{
		int typeId = (int)TypeId;
		string key = typeId + "_" + Lv;
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.GetPlatformDicsByType(TypeId).get_Item(key);
		MaxPowerNum = int.Parse(readOnlyDictionary.get_Item("max_power"));
		AddPower = int.Parse(readOnlyDictionary.get_Item("add_power"));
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
