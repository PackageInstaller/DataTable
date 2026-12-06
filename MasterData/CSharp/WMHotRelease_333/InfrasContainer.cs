using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class InfrasContainer : ContainerBase
{
	public const string KEY = "refresh_infras_container";

	public const string CHILD_KEY_UPGRADE_PLATFORM = "upgrade_platform";

	public const string CHILD_KEY_CHANGE_DUTY_POS_INFO = "change_duty_card";

	public const string CHILD_KEY_CHANGE_CHILD_DUTY_POS_INFO = "change_platform_child_card";

	public const string CHILD_KEY_PLATFORM_CHILD_CHANGE_WORK_STATE = "platform_child_change_work_state";

	public const string CHILD_KEY_DORMITORY_CHANGE_REST_TIME = "dormitory_change_rest_time";

	public const string CHILD_KEY_POWER_CHANGE_START_TIME = "power_change_start_time";

	public override string Key
	{
		[CompilerGenerated]
		get
		{
			return "refresh_infras_container";
		}
	}

	public event Action OnPlatfromUpgraded;

	public event Action OnPlatfromDutyPosChanged;

	public event Action<int, int> OnPlatfromChildCardChanged;

	public event Action<int, int> OnPlatfromChildWorkStateChanged;

	public event Action OnDormitoryRestTimeChanged;

	public event Action OnPowerStartChanged;

	public event Action<int> OnRefreshPower;

	public event Action OnRefreshDutyCardNumChanged;

	public event Action<Dictionary<int, int>> OnRefreshCardFitChanged;

	public event Action<int, int> OnShowCardTalk;

	public event Action<int> OnHideCardTalk;

	public override void RefreshModel(object obj)
	{
		if (InfrastructController.Inst.infrastructDataModel == null)
		{
			return;
		}
		Dictionary<string, object> dictionary = obj as Dictionary<string, object>;
		if (dictionary.ContainsKey("upgrade_platform"))
		{
			Dictionary<string, object> dictionary2 = dictionary.get_Item("upgrade_platform") as Dictionary<string, object>;
			Dictionary<string, object> platformDataDic = dictionary2.get_Item("newPlatformData") as Dictionary<string, object>;
			PlatformBaseData platformBaseData = InfrastructDataModel.CreatePlatformData(platformDataDic);
			InfrastructController.Inst.infrastructDataModel.RefreshUpgrade(platformBaseData.TypeId, platformBaseData);
			if (OnPlatfromUpgraded != null)
			{
				OnPlatfromUpgraded();
			}
		}
		if (dictionary.ContainsKey("change_duty_card"))
		{
			Dictionary<string, object> dictionary3 = dictionary.get_Item("change_duty_card") as Dictionary<string, object>;
			PlatformType type = (PlatformType)int.Parse(dictionary3.get_Item("platformId").ToString());
			Dictionary<string, object> dictionary4 = dictionary3.get_Item("newDutyInfo") as Dictionary<string, object>;
			Dictionary<int, PlatformDutyPosInfo> dictionary5 = new Dictionary<int, PlatformDutyPosInfo>();
			foreach (KeyValuePair<string, object> item in dictionary4)
			{
				Dictionary<string, object> dictionary6 = item.Value as Dictionary<string, object>;
				int num = int.Parse(dictionary6.get_Item("posId").ToString());
				bool isUnlock = bool.Parse(dictionary6.get_Item("isUnlock").ToString());
				int cardId = int.Parse(dictionary6.get_Item("cardId").ToString());
				PlatformDutyPosInfo value = new PlatformDutyPosInfo(num, isUnlock, cardId);
				dictionary5.Add(num, value);
			}
			InfrastructController.Inst.infrastructDataModel.UpdateDutyPosInfo(type, dictionary5);
			if (OnPlatfromDutyPosChanged != null)
			{
				OnPlatfromDutyPosChanged();
			}
		}
		if (dictionary.ContainsKey("change_platform_child_card"))
		{
			Dictionary<string, object> dictionary7 = dictionary.get_Item("change_platform_child_card") as Dictionary<string, object>;
			PlatformType platformType = (PlatformType)int.Parse(dictionary7.get_Item("platformId").ToString());
			int num2 = int.Parse(dictionary7.get_Item("childId").ToString());
			Dictionary<string, object> dictionary8 = dictionary7.get_Item("newDutyInfo") as Dictionary<string, object>;
			Dictionary<int, PlatformDutyPosInfo> dictionary9 = new Dictionary<int, PlatformDutyPosInfo>();
			foreach (KeyValuePair<string, object> item2 in dictionary8)
			{
				Dictionary<string, object> dictionary10 = item2.Value as Dictionary<string, object>;
				int num3 = int.Parse(dictionary10.get_Item("posId").ToString());
				bool isUnlock2 = bool.Parse(dictionary10.get_Item("isUnlock").ToString());
				int cardId2 = int.Parse(dictionary10.get_Item("cardId").ToString());
				PlatformDutyPosInfo value2 = new PlatformDutyPosInfo(num3, isUnlock2, cardId2);
				dictionary9.Add(num3, value2);
			}
			InfrastructController.Inst.infrastructDataModel.UpdateChildDutyPosInfo(platformType, num2, dictionary9);
			if (OnPlatfromChildCardChanged != null)
			{
				OnPlatfromChildCardChanged((int)platformType, num2);
			}
		}
		if (dictionary.ContainsKey("platform_child_change_work_state"))
		{
			List<object> list = dictionary.get_Item("platform_child_change_work_state") as List<object>;
			foreach (object item3 in list)
			{
				Dictionary<string, object> dictionary11 = item3 as Dictionary<string, object>;
				PlatformType platformType2 = (PlatformType)int.Parse(dictionary11.get_Item("platformId").ToString());
				int num4 = int.Parse(dictionary11.get_Item("childId").ToString());
				long workStartTime = long.Parse(dictionary11.get_Item("workStartTime").ToString());
				long workNeedTime = long.Parse(dictionary11.get_Item("workNeedTime").ToString());
				int workCount = int.Parse(dictionary11.get_Item("workCount").ToString());
				PlatformWorkStateInfo workStateInfo = new PlatformWorkStateInfo(workNeedTime, workStartTime, workCount);
				InfrastructController.Inst.infrastructDataModel.UpdateChildWorkStateInfo(platformType2, num4, workStateInfo);
				if (OnPlatfromChildWorkStateChanged != null)
				{
					OnPlatfromChildWorkStateChanged((int)platformType2, num4);
				}
			}
		}
		if (dictionary.ContainsKey("dormitory_change_rest_time"))
		{
			Dictionary<string, object> dictionary12 = dictionary.get_Item("dormitory_change_rest_time") as Dictionary<string, object>;
			Dictionary<string, object> dormitoryStartTimeObjDic = dictionary12.get_Item("newCardRestTime") as Dictionary<string, object>;
			InfrastructController.Inst.infrastructDataModel.UpdateDormitoryStartTime(dormitoryStartTimeObjDic);
			if (OnDormitoryRestTimeChanged != null)
			{
				OnDormitoryRestTimeChanged();
			}
			Dictionary<string, object> dictionary13 = dictionary12.get_Item("addFitDic") as Dictionary<string, object>;
			Dictionary<int, int> dictionary14 = new Dictionary<int, int>();
			foreach (KeyValuePair<string, object> item4 in dictionary13)
			{
				int key = int.Parse(item4.Key);
				int value3 = int.Parse(item4.Value.ToString());
				dictionary14.Add(key, value3);
			}
			if (dictionary14.Count > 0 && OnRefreshCardFitChanged != null)
			{
				OnRefreshCardFitChanged(dictionary14);
			}
		}
		if (dictionary.ContainsKey("power_change_start_time"))
		{
			Dictionary<string, object> dictionary15 = dictionary.get_Item("power_change_start_time") as Dictionary<string, object>;
			long startTime = long.Parse(dictionary15.get_Item("powerStartTime").ToString());
			InfrastructController.Inst.infrastructDataModel.UpdatePowerStartTime(startTime);
			if (OnPowerStartChanged != null)
			{
				OnPowerStartChanged();
			}
		}
	}

	public void DispatchPowerChangedEvent(int powerValue)
	{
		if (OnRefreshPower != null)
		{
			OnRefreshPower(powerValue);
		}
	}

	public void DispatchDutyCardNumChangedEvent()
	{
		if (OnRefreshDutyCardNumChanged != null)
		{
			OnRefreshDutyCardNumChanged();
		}
	}

	public void DispatchOnShowCardTalk(int cardId, int voiceId)
	{
		if (OnShowCardTalk != null)
		{
			OnShowCardTalk(cardId, voiceId);
		}
	}

	public void DispatchOnHideCardTalk(int cardId)
	{
		if (OnHideCardTalk != null)
		{
			OnHideCardTalk(cardId);
		}
	}
}
