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

	public void ShowItem(ConfigDataBossChallengeRewardInfo _1, int _1)
	{
		ConfReward = _1;
		m_maxScore = _1;
		ShowItemInternal();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getStateCtrl.SetActiveSafely(_1: false);
		CommonItemIconUIController item = CommonItemIconUIController.CreateItemIcon(m_itemDummy1.transform, null, true, true);
		m_itemICtrl.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy2.transform, null, true, true);
		m_itemICtrl.Add(item);
		item = CommonItemIconUIController.CreateItemIcon(m_itemDummy3.transform, null, true, true);
		m_itemICtrl.Add(item);
	}

	private void ShowItemInternal()
	{
		m_scoreValueText.text = ConfReward.Score.ToString();
		CommonLogicUtil.ConvertDropIdToBagItemBase(ConfReward.Reward, out var _);
		UIUtility.RefreshItemCtrlListByDropGroup(m_itemICtrl, ConfReward.Reward, true);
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
