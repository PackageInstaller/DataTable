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

	public UIProcess CreateUIProcess(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_stateCtrl, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void SetProgressText(string p1, string p2)
	{
		m_txtNum1.SetTextSafely(p1);
		m_txtNum2.SetTextSafely(string.IsNullOrEmpty(p2) ? string.Empty : $"/{p2}");
	}

	public void SetTitleText(string p1)
	{
		m_txtTitle.SetTextSafely(p1);
	}

	public void SetDescText(string p1)
	{
		m_txtDesc.SetTextSafely(p1);
	}

	public void SetTimeText(string p1)
	{
		m_txtTime.SetTextSafely(p1);
		m_txtTime.SetActiveSafely(!string.IsNullOrEmpty(p1));
		m_txtTimeTitle.SetActiveSafely(!string.IsNullOrEmpty(p1));
	}

	public void SetTimeText(DateTime p1, DateTime p2)
	{
		SetTimeText(string.Format("{0}-{1}", p1.ToString("yyyy.MM.dd HH:mm"), p2.ToString("yyyy.MM.dd HH:mm")));
	}

	public void SetRewardView(BagItem p1)
	{
		if (p1 == null)
		{
			m_itemCtrl.SetActiveSafely(p2: false);
			return;
		}
		if (!m_itemCtrl)
		{
			m_itemCtrl = m_itemDummyPoint.GetComponentInChildren<CommonItemIconUIController>();
		}
		if (!m_itemCtrl)
		{
			m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_itemDummyPoint, p1, p3: true, p4: true);
		}
		m_itemCtrl.SetActiveSafely(p2: true);
		m_itemCtrl.SetItemInfo(p1);
	}

	public void RefreshMissionInfo(ConfigDataFeiHuaLingInfo p1, bool p2)
	{
		string p3 = "0";
		string text = "0";
		string titleText = string.Empty;
		string descText = string.Empty;
		string p4 = "Normal";
		BagItem rewardView = null;
		if (p1 != null)
		{
			int missionId = p1.MissionId;
			ConfigDataMissionInfo configDataMissionInfo = ConfigDataLoader.Instance.GetConfigDataMissionInfo(missionId);
			if (configDataMissionInfo != null)
			{
				titleText = ConfigDataUtils._0024Shb(configDataMissionInfo.TitleStrKey);
				descText = ConfigDataUtils._0024Shb(configDataMissionInfo.DescStrKey);
				text = configDataMissionInfo._0024zJb(0).ToString();
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataMissionInfo.DropReward, out var p5);
				if (p5.IsIndexValid(0))
				{
					rewardView = p5.get_Item(0);
				}
			}
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = GameStaticVar.gamePlayer._0024oyD(missionId);
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				p3 = iLBGamePlayerProcessingMissionBase._0024Ije().ToString();
			}
			else if (GameStaticVar.gamePlayer._0024tyD(missionId))
			{
				p3 = text;
				p4 = (p2 ? "Completed" : "UnLock");
			}
		}
		SetProgressText(p3, text);
		SetTitleText(titleText);
		SetDescText(descText);
		SetRewardView(rewardView);
		m_downGroupStateCtrl.SetToUIStateExtra(p4);
	}

	public void RefreshCards(List<ConfigDataFeiHuaLingInfo> p1, int p2)
	{
		int num = p1?.Count ?? 0;
		for (int i = 0; i < num; i++)
		{
			ConfigDataFeiHuaLingInfo p3 = p1.get_Item(i);
			FeiHuaLingCard feiHuaLingCard = m_cards.get_Item(i);
			feiHuaLingCard.SetActive(p1: true);
			feiHuaLingCard.Inflate(p3, p2);
		}
		for (int j = num; j < m_cards.Count; j++)
		{
			m_cards.get_Item(j).SetActive(p1: false);
		}
	}
}
