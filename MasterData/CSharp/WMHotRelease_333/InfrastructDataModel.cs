using System.Collections.Generic;
using UnityEngine;

public class InfrastructDataModel
{
	public Dictionary<PlatformType, PlatformBaseData> platformInfoDict { get; private set; } = new Dictionary<PlatformType, PlatformBaseData>();

	public Dictionary<int, PlatformType> cardDutyDic { get; private set; } = new Dictionary<int, PlatformType>();

	public long powerStartTime { get; private set; }

	public int asynPower { get; private set; }

	public Dictionary<int, long> dormitoryStartTimeDict { get; private set; } = new Dictionary<int, long>();

	public void Init(Dictionary<string, object> infrastructureInfoObj)
	{
		UpdatePowerStartTime(long.Parse(infrastructureInfoObj.get_Item("powerStartTime").ToString()));
		Dictionary<string, object> dictionary = infrastructureInfoObj.get_Item("platformDic") as Dictionary<string, object>;
		platformInfoDict?.Clear();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			PlatformType platformType = (PlatformType)int.Parse(item.Key.ToString());
			if (!platformInfoDict.ContainsKey(platformType))
			{
				Dictionary<string, object> platformDataDic = item.Value as Dictionary<string, object>;
				PlatformBaseData value = CreatePlatformData(platformDataDic);
				platformInfoDict.Add(platformType, value);
			}
			else
			{
				Debug.LogError("重复的平台类型初始化：" + platformType);
			}
		}
		Dictionary<string, object> dormitoryStartTimeObjDic = infrastructureInfoObj.get_Item("cardRestTime") as Dictionary<string, object>;
		UpdateDormitoryStartTime(dormitoryStartTimeObjDic);
		RefreshCardDutyInfo();
	}

	private void RefreshCardDutyInfo()
	{
		cardDutyDic.Clear();
		foreach (KeyValuePair<PlatformType, PlatformBaseData> item in platformInfoDict)
		{
			PlatformType key = item.Key;
			if (item.Value.DutyPosInfo != null)
			{
				foreach (PlatformDutyPosInfo value in item.Value.DutyPosInfo.Values)
				{
					if (value.CardId != 0)
					{
						cardDutyDic.Add(value.CardId, key);
					}
				}
			}
			if (item.Value.ChildDataDic == null)
			{
				continue;
			}
			foreach (PlatformChildData value2 in item.Value.ChildDataDic.Values)
			{
				if (value2.DutyPosInfos == null)
				{
					continue;
				}
				foreach (PlatformDutyPosInfo value3 in value2.DutyPosInfos.Values)
				{
					if (value3.CardId != 0)
					{
						cardDutyDic.Add(value3.CardId, key);
					}
				}
			}
		}
		ClientCache.GetInfrasContainer().DispatchDutyCardNumChangedEvent();
	}

	public static PlatformBaseData CreatePlatformData(Dictionary<string, object> platformDataDic)
	{
		PlatformType platformType = (PlatformType)int.Parse(platformDataDic.get_Item("id").ToString());
		int lv = int.Parse(platformDataDic.get_Item("level").ToString());
		bool isUnlock = bool.Parse(platformDataDic.get_Item("isUnlock").ToString());
		string position = platformDataDic.get_Item("postion").ToString();
		Dictionary<string, object> dictionary = platformDataDic.get_Item("dutyInfo") as Dictionary<string, object>;
		Dictionary<int, PlatformDutyPosInfo> dictionary2 = new Dictionary<int, PlatformDutyPosInfo>();
		foreach (KeyValuePair<string, object> item in dictionary)
		{
			Dictionary<string, object> dictionary3 = item.Value as Dictionary<string, object>;
			int num = int.Parse(dictionary3.get_Item("posId").ToString());
			bool isUnlock2 = bool.Parse(dictionary3.get_Item("isUnlock").ToString());
			int cardId = int.Parse(dictionary3.get_Item("cardId").ToString());
			PlatformDutyPosInfo value = new PlatformDutyPosInfo(num, isUnlock2, cardId);
			dictionary2.Add(num, value);
		}
		Dictionary<string, object> dictionary4 = platformDataDic.get_Item("childInfo") as Dictionary<string, object>;
		Dictionary<int, PlatformChildData> dictionary5 = new Dictionary<int, PlatformChildData>();
		foreach (KeyValuePair<string, object> item2 in dictionary4)
		{
			Dictionary<string, object> dictionary6 = item2.Value as Dictionary<string, object>;
			int num2 = int.Parse(dictionary6.get_Item("childId").ToString());
			bool isUnlock3 = bool.Parse(dictionary6.get_Item("isUnlock").ToString());
			Dictionary<string, object> dictionary7 = dictionary6.get_Item("dutyInfo") as Dictionary<string, object>;
			Dictionary<int, PlatformDutyPosInfo> dictionary8 = new Dictionary<int, PlatformDutyPosInfo>();
			foreach (KeyValuePair<string, object> item3 in dictionary7)
			{
				Dictionary<string, object> dictionary9 = item3.Value as Dictionary<string, object>;
				int num3 = int.Parse(dictionary9.get_Item("posId").ToString());
				bool isUnlock4 = bool.Parse(dictionary9.get_Item("isUnlock").ToString());
				int cardId2 = int.Parse(dictionary9.get_Item("cardId").ToString());
				PlatformDutyPosInfo value2 = new PlatformDutyPosInfo(num3, isUnlock4, cardId2);
				dictionary8.Add(num3, value2);
			}
			long workStartTime = long.Parse(dictionary6.get_Item("workStartTime").ToString());
			long workNeedTime = long.Parse(dictionary6.get_Item("workNeedTime").ToString());
			int workCount = int.Parse(dictionary6.get_Item("workCount").ToString());
			PlatformWorkStateInfo state = new PlatformWorkStateInfo(workNeedTime, workStartTime, workCount);
			PlatformChildData value3 = new PlatformChildData(num2, isUnlock3, state, dictionary8);
			dictionary5.Add(num2, value3);
		}
		switch (platformType)
		{
		case PlatformType.Control:
			return new ControlPlatformData(position, platformType, lv, isUnlock, dictionary2, null);
		case PlatformType.Mining:
			return new MiningPlatformData(position, platformType, lv, isUnlock, dictionary2, dictionary5);
		case PlatformType.Power:
			return new PowerPlatformData(position, platformType, lv, isUnlock, dictionary2, dictionary5);
		case PlatformType.Dormitory:
			return new DormitoryPlatformData(position, platformType, lv, isUnlock, dictionary2, dictionary5);
		case PlatformType.Refinery:
			return new RefineryPlatformData(position, platformType, lv, isUnlock, dictionary2, dictionary5);
		case PlatformType.Transport:
			return new TransportPlatformData(position, platformType, lv, isUnlock, dictionary2, dictionary5);
		default:
			Debug.LogError("未知的平台类型初始化：" + platformType);
			return null;
		}
	}

	public void RefreshUnlock(List<PlatformType> platformTypeList)
	{
		foreach (PlatformType platformType in platformTypeList)
		{
			if (platformInfoDict.ContainsKey(platformType))
			{
				if (platformInfoDict.get_Item(platformType).IsUnlock)
				{
					Debug.LogError("平台已解锁：" + platformType);
				}
				platformInfoDict.get_Item(platformType).SetIsUnlock(isUnlock: true);
			}
		}
	}

	public void RefreshUpgrade(PlatformType type, PlatformBaseData platformBaseData)
	{
		if (platformInfoDict.ContainsKey(type))
		{
			platformInfoDict.set_Item(type, platformBaseData);
		}
	}

	public void UpdateDutyPosInfo(PlatformType type, Dictionary<int, PlatformDutyPosInfo> dutyPosInfoDic)
	{
		if (platformInfoDict.ContainsKey(type))
		{
			platformInfoDict.get_Item(type).SetDutyPosInfo(dutyPosInfoDic);
		}
		RefreshCardDutyInfo();
	}

	public void UpdateChildDutyPosInfo(PlatformType type, int childId, Dictionary<int, PlatformDutyPosInfo> dutyPosInfoDic)
	{
		if (platformInfoDict.ContainsKey(type) && platformInfoDict.get_Item(type).ChildDataDic.ContainsKey(childId))
		{
			platformInfoDict.get_Item(type).ChildDataDic.get_Item(childId).SetDutyPosInfo(dutyPosInfoDic);
		}
		RefreshCardDutyInfo();
	}

	public void UpdateChildWorkStateInfo(PlatformType type, int childId, PlatformWorkStateInfo workStateInfo)
	{
		if (platformInfoDict.ContainsKey(type) && platformInfoDict.get_Item(type).ChildDataDic.ContainsKey(childId))
		{
			platformInfoDict.get_Item(type).ChildDataDic.get_Item(childId).SetWorkState(workStateInfo);
		}
	}

	public void UpdateDormitoryStartTime(Dictionary<string, object> dormitoryStartTimeObjDic)
	{
		dormitoryStartTimeDict.Clear();
		foreach (KeyValuePair<string, object> item in dormitoryStartTimeObjDic)
		{
			int key = int.Parse(item.Key.ToString());
			long value = long.Parse(item.Value.ToString());
			dormitoryStartTimeDict.Add(key, value);
		}
	}

	public void UpdatePowerStartTime(long startTime)
	{
		powerStartTime = startTime;
	}

	public void RefreshSelfAsynPower()
	{
		PowerPlatformData powerPlatformData = platformInfoDict.get_Item(PlatformType.Power) as PowerPlatformData;
		int num = Mathf.FloorToInt((float)(RpcClient.inst.ServerTime - powerStartTime) / 60f) * powerPlatformData.AddPower;
		if (InfrastructController.Inst.infrastructDataModel.powerStartTime <= 0)
		{
			num = 0;
		}
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		int num2 = (int)resourceContainer.GetResById(5003).r_num;
		int num3;
		if (num2 < powerPlatformData.MaxPowerNum)
		{
			num3 = ((num2 + num <= powerPlatformData.MaxPowerNum) ? (num2 + num) : powerPlatformData.MaxPowerNum);
		}
		else
		{
			num3 = num2;
		}
		if (num3 != asynPower)
		{
			ClientCache.GetInfrasContainer().DispatchPowerChangedEvent(num3);
			asynPower = num3;
		}
	}
}
