using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class QuShuiEntryView : UIControllerBase
{
	public GameFunctionType GameFuncType;

	public OperationalActivityType ActivityType;

	public int QuShuiLiuShangActivityId;

	public int MissionId;

	public GameObject m_characterSpine;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnEntry;

	[AutoBind("./ButtonGroup/DayText", AutoBindAttribute.InitState.Inactive, false)]
	public Text m_txtTime;

	[AutoBind("./ButtonGroup/RedPoint", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_redPointOfTitle;

	[AutoBind("./RemindGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_remindGroup;

	[AutoBind("./RemindGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnRemind;

	[AutoBind("./RemindGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgRemindIcon;

	[AutoBind("./RemindGroup/RedPoint", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointOfRemind;

	[AutoBind("./RemindGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtRemindValue;

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[QuShuiEntryView] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[QuShuiEntryView] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[QuShuiEntryView] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[QuShuiEntryView] {p1}");
	}

	public static void LogException(Exception p1, string p2 = "")
	{
		Debug.LogError($"[QuShuiEntryView] {p2}{p1.Message}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public void InitViews()
	{
		SetTimeText(string.Empty);
		SetValueText(string.Empty);
	}

	public void InitData(GameFunctionType p1, OperationalActivityType p2)
	{
		GameFuncType = p1;
		ActivityType = p2;
	}

	public void SetQuShuiLiuShangActivityId(int p1)
	{
		QuShuiLiuShangActivityId = p1;
		MissionId = QuShuiLiuShangUIHelper.GetEntryMissionIdByQuShuiLiuShangActivity(p1, ActivityType);
	}

	public QuShuiEntryView SetActive(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		return this;
	}

	public void SetEntryClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnEntry", p1);
	}

	public void SetRemindClickListener(Action<UIControllerBase> p1)
	{
		SetButtonClickListener("m_btnRemind", p1);
	}

	public void SetValueText(string p1)
	{
		m_txtRemindValue.SetTextSafely(p1);
	}

	public void SetTimeText(string p1)
	{
		m_txtTime.SetTextSafely(p1);
		m_txtTime.SetActiveSafely(!string.IsNullOrEmpty(p1));
	}

	public void SetTimeText(DateTime p1, DateTime p2)
	{
		float num = (float)(p2 - p1).TotalDays;
		if (num <= 0f)
		{
			SetTimeText(string.Empty);
			m_characterSpine.SetActiveSafely(p2: true);
		}
		else
		{
			int p3 = Mathf.CeilToInt(num);
			SetTimeText(QuShuiLiuShangUIHelper.GetTips1(p3));
			m_characterSpine.SetActiveSafely(p2: false);
		}
	}

	public void Refresh()
	{
		ILBOperationalActivityBase p = ((ActivityType != OperationalActivityType.OperationalActivityType_Delegate) ? GameStaticVar.gamePlayer._0024zZD(ActivityType) : QuShuiLiuShangUIHelper.GetShanHeYiDongActivity());
		RefreshDays(p);
		RefreshCupRewardAndRedPoint(p);
		RefreshTitleRedPoint(p);
	}

	public void RefreshDays(ILBOperationalActivityBase p1)
	{
		if (p1 == null)
		{
			SetTimeText(string.Empty);
			m_characterSpine.SetActiveSafely(p2: false);
		}
		else
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime p2 = p1._0024Gke();
			SetTimeText(currServerTime, p2);
		}
	}

	public void RefreshCupRewardAndRedPoint(ILBOperationalActivityBase p1)
	{
		if (MissionId == 0)
		{
			m_remindGroup.SetActiveSafely(p2: false);
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(MissionId);
		if (configDataMissionInfo == null)
		{
			m_remindGroup.SetActiveSafely(p2: false);
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (p1 == null || !p1._0024ike(currServerTime))
		{
			m_remindGroup.SetActiveSafely(p2: false);
			return;
		}
		int num = 0;
		if (configDataMissionInfo.PostEventList.IsIndexValid(0))
		{
			MissionPostEventInfo missionPostEventInfo = configDataMissionInfo.PostEventList.get_Item(0);
			if (missionPostEventInfo.PostEventType == MissionPostEventType.MissionPostEventType_AddActivityActiveValue && missionPostEventInfo.P1 == QuShuiLiuShangActivityId)
			{
				num = missionPostEventInfo.P2;
			}
		}
		SetValueText(num.ToString());
		bool flag = GameStaticVar.gamePlayer._0024oyD(MissionId)?._0024ije() ?? false;
		bool flag2 = GameStaticVar.gamePlayer._0024tyD(MissionId);
		m_remindGroup.SetActiveSafely(flag || !flag2);
		m_redPointOfRemind.SetActiveSafely(flag);
	}

	public void RefreshTitleRedPoint(ILBOperationalActivityBase p1)
	{
		bool p2 = false;
		switch (ActivityType)
		{
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
			p2 = FeiHuaLingUIHelper.HasRedPoint();
			break;
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
			p2 = QuShuiLiuShangUIHelper.HasLaoMaoMangHeRedPoint(p1: false);
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			p2 = QuShuiLiuShangUIHelper.HasMianFeiZhaoHuanRedPoint(p1: false);
			break;
		case OperationalActivityType.OperationalActivityType_Delegate:
			p2 = QuShuiLiuShangUIHelper.HasShanHeYiDongRedPoint(p1: false);
			break;
		}
		m_redPointOfTitle.SetActiveSafely(p2);
	}
}
