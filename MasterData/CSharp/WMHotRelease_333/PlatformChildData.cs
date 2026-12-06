using System.Collections.Generic;

public class PlatformChildData
{
	public int Id { get; private set; }

	public bool IsUnlock { get; private set; }

	public PlatformWorkStateInfo WorkState { get; private set; }

	public Dictionary<int, PlatformDutyPosInfo> DutyPosInfos { get; private set; }

	public PlatformChildData(int id, bool isUnlock, PlatformWorkStateInfo state, Dictionary<int, PlatformDutyPosInfo> dutyPosInfos)
	{
		Id = id;
		IsUnlock = isUnlock;
		DutyPosInfos = dutyPosInfos;
		WorkState = state;
	}

	public void SetIsUnlock(bool unlock)
	{
		IsUnlock = unlock;
	}

	public void SetWorkState(PlatformWorkStateInfo state)
	{
		WorkState = state;
	}

	public void SetDutyPosInfo(Dictionary<int, PlatformDutyPosInfo> dutyPosInfos)
	{
		DutyPosInfos = dutyPosInfos;
	}

	public bool HaveCardDuty()
	{
		foreach (KeyValuePair<int, PlatformDutyPosInfo> dutyPosInfo in DutyPosInfos)
		{
			if (dutyPosInfo.Value.CardId != 0)
			{
				return true;
			}
		}
		return false;
	}
}
