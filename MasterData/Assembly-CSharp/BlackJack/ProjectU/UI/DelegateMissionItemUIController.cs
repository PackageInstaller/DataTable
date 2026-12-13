using System;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DelegateMissionItemUIController : UIControllerBase
{
	public Action<DelegateMissionItemUIController> actionOnHandleClick;

	private int m_missionId;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_mainBtn;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./TimeTitleText/TimeValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_timeText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_selectObj;

	[AutoBind("./PrestigeTitleText/PrestigeValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_prestigeText;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_redMarkObj;

	[AutoBind("./IconSelectImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_dropIcon;

	[AutoBind("./GrayImage/Text2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_lockText;

	[AutoBind("./GrayImage/Text1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_lockCondText;

	public int missionId => m_missionId;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainBtn.onClick.AddListener(OnMainBtnClick);
	}

	private void OnMainBtnClick()
	{
		if (actionOnHandleClick != null)
		{
			actionOnHandleClick(this);
		}
		EraseRedPoint();
	}

	public void EraseRedPoint()
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		DistrictType districtType = DistrictType.DistrictType_None;
		if (projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_DelegateMission, (int)districtType, missionId))
		{
			projectUPlayerContext.GamePlayer._0024Uzd(GameFunctionType.GameFunctionType_DelegateMission, m_missionId);
			projectUPlayerContext.SaveRedPointData();
			m_redMarkObj.SetActiveSafely(_1: false);
			Singleton<EventManager>.Instance._0024VNb(EventID.LocalRedPointUpdate, 91);
		}
	}

	public void SetSelect(bool _1)
	{
		m_selectObj.SetActiveSafely(_1);
	}

	public void UpdateView(int _1, bool _1)
	{
		m_missionId = _1;
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		DistrictType districtType = DistrictType.DistrictType_None;
		m_redMarkObj.SetActiveSafely(projectUPlayerContext.GamePlayer._0024vzd(GameFunctionType.GameFunctionType_DelegateMission, (int)districtType, _1));
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (_1)
		{
			RefreshMainState(configDataDelegateMissionInfo);
		}
		else
		{
			RefreshLockedView(configDataDelegateMissionInfo);
		}
		m_nameText.text = ConfigDataUtils._0024MGb(configDataDelegateMissionInfo.NameStrKey);
		m_timeText.text = UIUtility.TimeSpanToString3(new TimeSpan(configDataDelegateMissionInfo.CompleteTime / 60, configDataDelegateMissionInfo.CompleteTime % 60, 0));
		m_prestigeText.text = configDataDelegateMissionInfo.Prestige.ToString();
		RefreshDropIcon(configDataDelegateMissionInfo);
	}

	private void RefreshLockedView(ConfigDataDelegateMissionInfo _1)
	{
		bool flag = false;
		if (_1.MissionShowType == MissionShowType.MissionShowType_PlayerLevel)
		{
			if (GameStaticVar.gamePlayer._0024uiD() >= _1.MissionShowParam1)
			{
				flag = true;
			}
		}
		else if (_1.MissionShowType == MissionShowType.MissionShowType_PrestigeLevel && (int)GameStaticVar.gamePlayer._0024IxD((DistrictType)_1.MissionShowParam1) >= _1.MissionShowParam2)
		{
			flag = true;
		}
		DelegateUnlockCondInfo delegateUnlockCondInfo = (flag ? _1.UnlockConditions.GetValueSafely(0) : null);
		if (delegateUnlockCondInfo != null)
		{
			m_mainStateCtrl.SetActiveSafely(_1: true);
			m_mainStateCtrl.SetToUIStateExtra("Lock");
			if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_PrestigeLevel)
			{
				m_lockCondText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_DelegateLockCondPrestige);
				m_lockText.text = ConfigDataLoader.Instance.GetConfigDataPrestigeLevelInfo(delegateUnlockCondInfo.P2).Name;
			}
			else if (delegateUnlockCondInfo.ConditionType == DelegateUnlockType.DelegateUnlockType_PlayerLevel)
			{
				m_lockCondText.text = ConfigDataUtils._0024nGb(StringTableId.StringTableId_DelegateLockCondPlayerLevel);
				m_lockText.text = delegateUnlockCondInfo.P1.ToString();
			}
		}
		else
		{
			m_mainStateCtrl.SetActiveSafely(_1: false);
		}
	}

	private void RefreshMainState(ConfigDataDelegateMissionInfo _1)
	{
		string stateName = GetStateName(_1);
		if (!string.IsNullOrEmpty(stateName))
		{
			m_mainStateCtrl.SetActiveSafely(_1: true);
			m_mainStateCtrl.SetToUIStateExtra(stateName);
		}
		else
		{
			m_mainStateCtrl.SetActiveSafely(_1: false);
		}
	}

	private void RefreshDropIcon(ConfigDataDelegateMissionInfo _1)
	{
		Sprite sprite = AssetUtility.GetSprite(_1.DropIcon);
		if (sprite != null)
		{
			m_dropIcon.enabled = true;
			m_dropIcon.sprite = sprite;
		}
		else
		{
			m_dropIcon.enabled = false;
		}
	}

	private string GetStateName(ConfigDataDelegateMissionInfo _1)
	{
		if (DelegateUIUtility.IsMissionAssist(_1))
		{
			return "Assist";
		}
		if (DelegateUIUtility.IsMissionDaily(_1))
		{
			return "Daily";
		}
		if (DelegateUIUtility.IsMissionUnique(_1))
		{
			return "Unique";
		}
		if (DelegateUIUtility.IsMissionLimitDaily(_1))
		{
			return "Limite";
		}
		return "Normal";
	}
}
