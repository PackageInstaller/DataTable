using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FeiHuaLingUICtrl : UIControllerBase
{
	public List<FeiHuaLingCard> m_cards;

	public CommonItemIconUIController m_itemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnBack;

	[AutoBind("./Detail/DownGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_downGroupStateCtrl;

	[AutoBind("./Detail/DownGroup/Normal/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnAnswer;

	[AutoBind("./Detail/DownGroup/Normal/BorderImage/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTitle;

	[AutoBind("./Detail/DownGroup/Normal/BorderImage/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDesc;

	[AutoBind("./Detail/DownGroup/Normal/BorderImage/TextNum1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum1;

	[AutoBind("./Detail/DownGroup/Normal/BorderImage/TextNum1/TextNum2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum2;

	[AutoBind("./Detail/DownGroup/Normal/Item/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_itemDummyPoint;

	[AutoBind("./Detail/TextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_itemGroup;

	[AutoBind("./TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTime;

	[AutoBind("./TimeText/Text", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_txtTimeTitle;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cards = new List<FeiHuaLingCard>();
		for (int i = 0; i < m_itemGroup.childCount; i++)
		{
			Transform child = m_itemGroup.GetChild(i);
			if (child.name.StartsWith("Item"))
			{
				m_cards.Add(GameObjectUtility.AddControllerToGameObject<FeiHuaLingCard>(child.gameObject));
			}
		}
		SetProgressText(string.Empty, string.Empty);
		SetTitleText(string.Empty);
		SetDescText(string.Empty);
		SetTimeText(string.Empty);
	}

	public UIProcess CreateUIProcess(bool _1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetProgressText(string _1, string _1)
	{
		m_txtNum1.SetTextSafely(_1);
		m_txtNum2.SetTextSafely(string.IsNullOrEmpty(_1) ? string.Empty : $"/{_1}");
	}

	public void SetTitleText(string _1)
	{
		m_txtTitle.SetTextSafely(_1);
	}

	public void SetDescText(string _1)
	{
		m_txtDesc.SetTextSafely(_1);
	}

	public void SetTimeText(string _1)
	{
		m_txtTime.SetTextSafely(_1);
		m_txtTime.SetActiveSafely(!string.IsNullOrEmpty(_1));
		m_txtTimeTitle.SetActiveSafely(!string.IsNullOrEmpty(_1));
	}

	public void SetTimeText(DateTime _1, DateTime _1)
	{
		SetTimeText(string.Format("{0}-{1}", _1.ToString("yyyy.MM.dd HH:mm"), _1.ToString("yyyy.MM.dd HH:mm")));
	}

	public void SetRewardView(BagItem _1)
	{
		if (_1 == null)
		{
			m_itemCtrl.SetActiveSafely(_1: false);
			return;
		}
		if (!m_itemCtrl)
		{
			m_itemCtrl = m_itemDummyPoint.GetComponentInChildren<CommonItemIconUIController>();
		}
		if (!m_itemCtrl)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummyPoint, _1, true, true);
		}
		m_itemCtrl.SetActiveSafely(_1: true);
		m_itemCtrl.SetItemInfo(_1);
	}

	public void RefreshMissionInfo(ConfigDataFeiHuaLingInfo _1, bool _1)
	{
		string text = "0";
		string text2 = "0";
		string titleText = string.Empty;
		string descText = string.Empty;
		string text3 = "Normal";
		BagItem rewardView = null;
		if (_1 != null)
		{
			int missionId = _1.MissionId;
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(missionId);
			if (configDataMissionInfo != null)
			{
				titleText = ConfigDataUtils._0024MGb(configDataMissionInfo.TitleStrKey);
				descText = ConfigDataUtils._0024MGb(configDataMissionInfo.DescStrKey);
				text2 = configDataMissionInfo._0024tjb(0).ToString();
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataMissionInfo.DropReward, out var _2);
				if (_2.IsIndexValid(0))
				{
					rewardView = _2.get_Item(0);
				}
			}
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024mxD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				text = iLBGamePlayerProcessingMissionBase._0024THe().ToString();
			}
			else if (GameStaticVar.gamePlayer._0024rxD(missionId))
			{
				text = text2;
				text3 = (_1 ? "Completed" : "UnLock");
			}
		}
		SetProgressText(text, text2);
		SetTitleText(titleText);
		SetDescText(descText);
		SetRewardView(rewardView);
		m_downGroupStateCtrl.SetToUIStateExtra(text3);
	}

	public void RefreshCards(List<ConfigDataFeiHuaLingInfo> _1, int _1)
	{
		int num = _1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ConfigDataFeiHuaLingInfo configDataFeiHuaLingInfo = _1.get_Item(i);
			FeiHuaLingCard feiHuaLingCard = m_cards.get_Item(i);
			feiHuaLingCard.SetActive(_1: true);
			feiHuaLingCard.Inflate(configDataFeiHuaLingInfo, _1);
		}
		for (int j = num; j < m_cards.Count; j++)
		{
			m_cards.get_Item(j).SetActive(_1: false);
		}
	}
}
