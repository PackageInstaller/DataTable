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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[QuShuiEntryView] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[QuShuiEntryView] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[QuShuiEntryView] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[QuShuiEntryView] {_1}");
	}

	public static void LogException(Exception _1, string _1 = "")
	{
		Debug.LogError($"[QuShuiEntryView] {_1}{_1.Message}");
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

	public void InitData(GameFunctionType _1, OperationalActivityType _1)
	{
		GameFuncType = _1;
		ActivityType = _1;
	}

	public void SetQuShuiLiuShangActivityId(int _1)
	{
		QuShuiLiuShangActivityId = _1;
		MissionId = QuShuiLiuShangUIHelper.GetEntryMissionIdByQuShuiLiuShangActivity(_1, ActivityType);
	}

	public QuShuiEntryView SetActive(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		return this;
	}

	public void SetEntryClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnEntry", _1);
	}

	public void SetRemindClickListener(Action<UIControllerBase> _1)
	{
		SetButtonClickListener("m_btnRemind", _1);
	}

	public void SetValueText(string _1)
	{
		m_txtRemindValue.SetTextSafely(_1);
	}

	public void SetTimeText(string _1)
	{
		m_txtTime.SetTextSafely(_1);
		m_txtTime.SetActiveSafely(!string.IsNullOrEmpty(_1));
	}

	public void SetTimeText(DateTime _1, DateTime _1)
	{
		float num = (float)(_1 - _1).TotalDays;
		if (num <= 0f)
		{
			SetTimeText(string.Empty);
			m_characterSpine.SetActiveSafely(_1: true);
		}
		else
		{
			int num2 = Mathf.CeilToInt(num);
			SetTimeText(QuShuiLiuShangUIHelper.GetTips1(num2));
			m_characterSpine.SetActiveSafely(_1: false);
		}
	}

	public void Refresh()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = ((ActivityType != OperationalActivityType.OperationalActivityType_Delegate) ? GameStaticVar.gamePlayer._0024xYD(ActivityType) : QuShuiLiuShangUIHelper.GetShanHeYiDongActivity());
		RefreshDays(iLBOperationalActivityBase);
		RefreshCupRewardAndRedPoint(iLBOperationalActivityBase);
		RefreshTitleRedPoint(iLBOperationalActivityBase);
	}

	public void RefreshDays(ILBOperationalActivityBase _1)
	{
		if (_1 == null)
		{
			SetTimeText(string.Empty);
			m_characterSpine.SetActiveSafely(_1: false);
		}
		else
		{
			DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
			DateTime dateTime = _1._0024RIe();
			SetTimeText(currServerTime, dateTime);
		}
	}

	public void RefreshCupRewardAndRedPoint(ILBOperationalActivityBase _1)
	{
		if (MissionId == 0)
		{
			m_remindGroup.SetActiveSafely(_1: false);
			return;
		}
		ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(MissionId);
		if (configDataMissionInfo == null)
		{
			m_remindGroup.SetActiveSafely(_1: false);
			return;
		}
		DateTime currServerTime = GameStaticVar.playerContext.GetCurrServerTime();
		if (_1 == null || !_1._0024tIe(currServerTime))
		{
			m_remindGroup.SetActiveSafely(_1: false);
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
		bool flag = GameStaticVar.gamePlayer._0024mxD(MissionId)?._0024tHe() ?? false;
		bool flag2 = GameStaticVar.gamePlayer._0024rxD(MissionId);
		m_remindGroup.SetActiveSafely(flag || !flag2);
		m_redPointOfRemind.SetActiveSafely(flag);
	}

	public void RefreshTitleRedPoint(ILBOperationalActivityBase _1)
	{
		bool flag = false;
		switch (ActivityType)
		{
		case OperationalActivityType.OperationalActivityType_FeiHuaLing:
			flag = FeiHuaLingUIHelper.HasRedPoint();
			break;
		case OperationalActivityType.OperationalActivityType_PinBallMachine:
			flag = QuShuiLiuShangUIHelper.HasLaoMaoMangHeRedPoint(_1: false);
			break;
		case OperationalActivityType.OperationalActivityType_FreeTenSelect:
			flag = QuShuiLiuShangUIHelper.HasMianFeiZhaoHuanRedPoint(_1: false);
			break;
		case OperationalActivityType.OperationalActivityType_Delegate:
			flag = QuShuiLiuShangUIHelper.HasShanHeYiDongRedPoint(_1: false);
			break;
		}
		m_redPointOfTitle.SetActiveSafely(flag);
	}
}
