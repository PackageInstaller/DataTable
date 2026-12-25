using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XJChallengeRewardItemUIController : UIControllerBase
{
	public List<CommonItemIconUIController> m_itemICtrl = new List<CommonItemIconUIController>();

	private int m_maxScore;

	[AutoBind("./SwitchState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_switchState;

	[AutoBind("./ItemDummyGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./ItemDummyGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./ItemDummyGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./GetButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getStateCtrl;

	[AutoBind("./ScoreValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreValueText;

	public ConfigDataBossChallengeRewardInfo ConfReward { get; private set; }

	public event Action<XJChallengeRewardItemUIController> EventOnGetReward;

	public void ShowItem(ConfigDataBossChallengeRewardInfo p1, int p2)
	{
		ConfReward = p1;
		m_maxScore = p2;
		ShowItemInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getStateCtrl.SetActiveSafely(p2: false);
		CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(m_itemDummy1.transform, null, p3: true, p4: true);
		m_itemICtrl.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy2.transform, null, p3: true, p4: true);
		m_itemICtrl.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy3.transform, null, p3: true, p4: true);
		m_itemICtrl.Add(item);
	}

	private void ShowItemInternal()
	{
		m_scoreValueText.text = ConfReward.Score.ToString();
		CommonLogicUtil.ConvertDropIdToBagItemBase(ConfReward.Reward, out var _);
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemICtrl, ConfReward.Reward, p3: true);
		m_getStateCtrl.SetToUIStateExtra((m_maxScore >= ConfReward.Score) ? "Got" : "Grey");
	}

	private void OnGetCb()
	{
		if (EventOnGetReward != null)
		{
			EventOnGetReward(this);
		}
	}
}
