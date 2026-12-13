using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFMissionScoreItemUICtrl : UIControllerBase
{
	public Action<int> ActionOnScoreItemClick;

	private int m_currSrore;

	private List<BagItem> m_rewardBagItems = new List<BagItem>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./ItemDummy/CommonItemIconUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonItemIconUIController m_itemIconCtrl;

	[AutoBind("./NumberText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_rewardNumber;

	[AutoBind("./Text1/ValuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_scoreText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardNumber.SetActiveSafely(_1: false);
		m_itemIconCtrl.Init();
		m_itemIconCtrl.RegisterItemClickEvent(OnScoreItemClick);
	}

	public void SetItemInfo(int _1, int _1)
	{
		m_currSrore = _1;
		m_rewardBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(_1, m_rewardBagItems);
		if (m_rewardBagItems.Count > 0)
		{
			m_itemIconCtrl.SetItemInfo(m_rewardBagItems.get_Item(0));
		}
		m_scoreText.SetTextSafely(_1);
		bool flag = OperateBackFlowUtil.CanGetScoreReward(_1);
		bool flag2 = OperateBackFlowUtil.HaveGotScoreReward(_1);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string text;
		if (flag2)
		{
			text = "Got";
		}
		else
		{
			text = (flag ? "HighLight" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(text);
	}

	public void OnScoreItemClick(UIControllerBase _1)
	{
		if (OperateBackFlowUtil.CanGetScoreReward(m_currSrore))
		{
			if (ActionOnScoreItemClick != null)
			{
				ActionOnScoreItemClick(m_currSrore);
			}
		}
		else
		{
			m_itemIconCtrl.OnDefaultItemIconClickEvent(m_itemIconCtrl);
		}
	}
}
