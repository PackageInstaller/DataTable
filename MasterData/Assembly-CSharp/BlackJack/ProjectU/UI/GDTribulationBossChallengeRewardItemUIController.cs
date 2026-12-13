using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GDTribulationBossChallengeRewardItemUIController : UIControllerBase
{
	private int m_rewardId;

	private List<CommonItemIconUIController> m_rewardItemList = new List<CommonItemIconUIController>();

	[AutoBind("./ScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	[AutoBind("./ItemDummyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardRoot;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_getButton;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_buttonStateCtrl;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_bgStateCtrl;

	public event Action<int> EventOnGetButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			CommonItemIconUIController.CreateItemIcon(child.transform, null);
		}
	}

	public void Init()
	{
		m_rewardItemList.Clear();
		foreach (GameObject child in m_rewardRoot.GetChildren())
		{
			CommonItemIconUIController componentInChildren = child.GetComponentInChildren<CommonItemIconUIController>();
			if (componentInChildren != null)
			{
				componentInChildren.RegisterDefaultItemClick();
				m_rewardItemList.Add(componentInChildren);
			}
		}
		m_getButton.onClick.RemoveListener(OnGetButtonClick);
		m_getButton.onClick.AddListener(OnGetButtonClick);
	}

	public void UpdateItem(int _1, int _1, int _1)
	{
		m_rewardId = _1;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024xWd(_1);
		ConfigDataGDTribulationCreditRewardInfo configDataGDTribulationCreditRewardInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationCreditRewardInfo(_1);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataGDTribulationCreditRewardInfo.DropId, list);
		m_scoreText.SetTextSafely(configDataGDTribulationCreditRewardInfo.StageCredit);
		for (int i = 0; i < m_rewardItemList.Count; i++)
		{
			if (i < list.Count)
			{
				m_rewardItemList.get_Item(i).SetActiveSafely(_1: true);
				m_rewardItemList.get_Item(i).SetItemInfo(list.get_Item(i));
			}
			else
			{
				m_rewardItemList.get_Item(i).SetActiveSafely(_1: false);
			}
		}
		int _2 = 0;
		bool flag = GameStaticVar.gamePlayer._0024HUD(_1, configDataGDTribulationCreditRewardInfo.StageIndex, out _2);
		CommonUIStateController buttonStateCtrl = m_buttonStateCtrl;
		string text;
		if (flag)
		{
			text = "Normal";
		}
		else
		{
			text = ((gDTribulationEntryInfo.BossBattleGetCreditStage >= configDataGDTribulationCreditRewardInfo.StageIndex) ? "Got" : "Grey");
		}
		buttonStateCtrl.SetToUIStateExtra(text);
		m_bgStateCtrl.SetToUIStateExtra((_1 % 2 == 1) ? "Normal" : "White");
	}

	private void OnGetButtonClick()
	{
		if (EventOnGetButtonClick != null)
		{
			EventOnGetButtonClick(m_rewardId);
		}
	}
}
