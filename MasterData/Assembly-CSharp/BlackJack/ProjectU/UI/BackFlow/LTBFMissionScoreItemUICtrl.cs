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
		m_rewardNumber.SetActiveSafely(p2: false);
		m_itemIconCtrl.Init();
		m_itemIconCtrl.RegisterItemClickEvent(OnScoreItemClick);
	}

	public void SetItemInfo(int p1, int p2)
	{
		m_currSrore = p2;
		m_rewardBagItems.Clear();
		CommonLogicUtil.ConvertDropIdToBagItemBaseImp(p1, m_rewardBagItems);
		if (m_rewardBagItems.Count > 0)
		{
			m_itemIconCtrl.SetItemInfo(m_rewardBagItems.get_Item(0));
		}
		m_scoreText.SetTextSafely(p2);
		bool flag = OperateBackFlowUtil.CanGetScoreReward(p2);
		bool flag2 = OperateBackFlowUtil.HaveGotScoreReward(p2);
		CommonUIStateController stateCtrl = m_stateCtrl;
		string p3;
		if (flag2)
		{
			p3 = "Got";
		}
		else
		{
			p3 = (flag ? "HighLight" : "Normal");
		}
		stateCtrl.SetToUIStateExtra(p3);
	}

	public void OnScoreItemClick(UIControllerBase p1)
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
