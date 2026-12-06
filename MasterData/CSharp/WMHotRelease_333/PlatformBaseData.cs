using System.Collections.Generic;
using UnityEngine;

public abstract class PlatformBaseData
{
	private PlatformWorkState State;

	public PlatformType TypeId { get; private set; }

	public int Lv { get; private set; }

	public bool IsUnlock { get; private set; }

	public Dictionary<int, PlatformDutyPosInfo> DutyPosInfo { get; private set; }

	public Dictionary<int, PlatformChildData> ChildDataDic { get; private set; } = new Dictionary<int, PlatformChildData>();

	public string Position { get; private set; }

	public IReadOnlyDictionary<string, string> PlatformConfig { get; private set; }

	public int MaxLv { get; private set; } = 5;

	public PlatformBaseData(string position, PlatformType id, int lv, bool isUnlock, Dictionary<int, PlatformDutyPosInfo> dutyPosInfo, Dictionary<int, PlatformChildData> childDataDic)
	{
		TypeId = id;
		Position = position;
		Lv = lv;
		IsUnlock = isUnlock;
		DutyPosInfo = dutyPosInfo;
		ChildDataDic = childDataDic;
		RefreshConfig();
		RefreshInfo();
	}

	public void SetLv(int lv)
	{
		if (lv <= Lv)
		{
			Debug.LogError("当前等级没有提升");
		}
		else
		{
			Lv = lv;
		}
	}

	public void SetIsUnlock(bool isUnlock)
	{
		if (IsUnlock == isUnlock)
		{
			Debug.LogError("当前解锁状态没有改变");
		}
		else
		{
			IsUnlock = isUnlock;
		}
	}

	public virtual PlatformWorkState GetState()
	{
		return State;
	}

	public void SetDutyPosInfo(Dictionary<int, PlatformDutyPosInfo> DutyPosInfo)
	{
		this.DutyPosInfo = DutyPosInfo;
	}

	public void SetChildData(Dictionary<int, PlatformChildData> ChildDataDic)
	{
		this.ChildDataDic = ChildDataDic;
	}

	public void RefreshConfig()
	{
		string key = (int)TypeId + "_" + Lv;
		PlatformConfig = LogicCache.GetPlatformDicByTypeKey(TypeId, key);
	}

	public abstract void RefreshInfo();
}
