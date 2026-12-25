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

	public void UpdateItem(int p1, int p2, int p3)
	{
		m_rewardId = p2;
		GDTribulationEntryInfo gDTribulationEntryInfo = GameStaticVar.gamePlayer._0024zXd(p1);
		ConfigDataGDTribulationCreditRewardInfo configDataGDTribulationCreditRewardInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationCreditRewardInfo(p2);
		List<ItemInfo> list = new List<ItemInfo>();
		UIUtility.AddItemInfoToListByDropGroup(configDataGDTribulationCreditRewardInfo.DropId, list);
		m_scoreText.SetTextSafely(configDataGDTribulationCreditRewardInfo.StageCredit);
		for (int i = 0; i < m_rewardItemList.Count; i++)
		{
			if (i < list.Count)
			{
				m_rewardItemList.get_Item(i).SetActiveSafely(p2: true);
				m_rewardItemList.get_Item(i).SetItemInfo(list.get_Item(i));
			}
			else
			{
				m_rewardItemList.get_Item(i).SetActiveSafely(p2: false);
			}
		}
		int p4 = 0;
		bool flag = GameStaticVar.gamePlayer._0024JVD(p1, configDataGDTribulationCreditRewardInfo.StageIndex, out p4);
		CommonUIStateController buttonStateCtrl = m_buttonStateCtrl;
		string p5;
		if (flag)
		{
			p5 = "Normal";
		}
		else
		{
			p5 = ((gDTribulationEntryInfo.BossBattleGetCreditStage >= configDataGDTribulationCreditRewardInfo.StageIndex) ? "Got" : "Grey");
		}
		buttonStateCtrl.SetToUIStateExtra(p5);
		m_bgStateCtrl.SetToUIStateExtra((p3 % 2 == 1) ? "Normal" : "White");
	}

	private void OnGetButtonClick()
	{
		if (EventOnGetButtonClick != null)
		{
			EventOnGetButtonClick(m_rewardId);
		}
	}
}
