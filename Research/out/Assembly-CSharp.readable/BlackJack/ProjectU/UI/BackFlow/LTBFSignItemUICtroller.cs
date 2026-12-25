using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFSignItemUICtroller : UIControllerBase
{
	public enum RewardState
	{
		Normal,
		CanGet,
		Got
	}

	public Action<ConfigDataBackFlowActivity, ActivityParam> ActionOnSignClick;

	private BagItem m_reward;

	private ConfigDataBackFlowActivity m_backFlowInfo;

	private ActivityParam m_param;

	private bool m_canGet;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./CountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./DubleGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_doubleStateCtrl;

	[AutoBind("./MakeUpGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dubleGroupTipTrans;

	[AutoBind("./CanGetGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_dailyGroupTipTrans;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemClick);
	}

	public void SetItemInfo(BagItem p1, ConfigDataBackFlowActivity p2, ActivityParam p3)
	{
		m_reward = p1;
		m_backFlowInfo = p2;
		m_param = p3;
		UIUtility.SetItemIcon(m_itemImg, p1.m_itemId, p1.m_type);
		m_itemCount.SetTextSafely(p1.m_count);
		m_canGet = OperateBackFlowUtil.CanSignGetReward(p2, p3);
		bool flag = OperateBackFlowUtil.HaveSignGotExReward(p2, p3);
		bool flag2 = OperateBackFlowUtil.HaveSignGotReward(p2, p3);
		RewardState rewardState = (OperateBackFlowUtil.IsSignGotAllRewards(p2, p3) ? RewardState.Got : (m_canGet ? RewardState.CanGet : RewardState.Normal));
		m_itemState.SetToUIStateExtra(rewardState.ToString());
		bool flag3 = OperateBackFlowUtil.IsSignMonthCardValid();
		m_dailyGroupTipTrans.SetActiveSafely(m_canGet && !flag2);
		m_dubleGroupTipTrans.SetActiveSafely(((m_canGet && !flag) & flag2) && OperateBackFlowUtil.IsSignExRewardValid(p3));
		bool flag4 = p3.P2 == 1;
		m_doubleStateCtrl.SetActiveSafely(flag4);
		if (flag4)
		{
			m_doubleStateCtrl.SetToUIStateExtra((flag | flag3) ? "Normal" : "Gray");
		}
	}

	private void OnItemClick()
	{
		if (m_canGet)
		{
			if (ActionOnSignClick != null)
			{
				ActionOnSignClick(m_backFlowInfo, m_param);
			}
		}
		else
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_reward.m_type, m_reward.m_itemId, gameObject, m_reward);
		}
	}
}
