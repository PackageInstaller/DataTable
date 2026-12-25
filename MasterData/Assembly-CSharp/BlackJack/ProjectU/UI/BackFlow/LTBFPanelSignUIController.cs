using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFPanelSignUIController : LTBFPanelBaseUIController
{
	[AutoBind("./NoticeGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_monthCardStateCtrl;

	[AutoBind("./NoticeGroup/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_buyCardBtn;

	public Action<ConfigDataBackFlowActivity, ActivityParam> ActionOnDailySignClick;

	public Action ActionOnBuyMonthCard;

	private List<LTBFSignItemUICtroller> m_dayCtrls = new List<LTBFSignItemUICtroller>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_buyCardBtn.onClick.AddListener(() =>
		{
			if (ActionOnBuyMonthCard != null)
			{
				ActionOnBuyMonthCard();
			}
		});
		for (int num = 0; num < transform.childCount; num++)
		{
			Transform child = transform.GetChild(num);
			if (child.name.StartsWith("Day"))
			{
				LTBFSignItemUICtroller lTBFSignItemUICtroller = GameObjectUtility.AddControllerToGameObject<LTBFSignItemUICtroller>(child.gameObject);
				lTBFSignItemUICtroller.ActionOnSignClick = OnItemClick;
				m_dayCtrls.Add(lTBFSignItemUICtroller);
			}
		}
	}

	private void OnItemClick(ConfigDataBackFlowActivity p1, ActivityParam p2)
	{
		if (ActionOnDailySignClick != null)
		{
			ActionOnDailySignClick(p1, p2);
		}
	}

	public static void UpdateRedPoint(ConfigDataBackFlowActivity p1, bool p2 = false)
	{
		string p3 = Singleton<RedPointSystem>.Instance._0024ZPb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, p1.ID);
		Singleton<RedPointSystem>.Instance._0024WPb(p3, 0);
		foreach (ActivityParam operationalActivityParm in p1.OperationalActivityParms)
		{
			if (OperateBackFlowUtil.CanSignGetReward(p1, operationalActivityParm))
			{
				Singleton<RedPointSystem>.Instance._0024WPb(p3, 1);
				break;
			}
		}
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity p1, bool p2)
	{
		UpdateRedPoint(p1);
		base.UpdatePanel(p1, p2);
		m_monthCardStateCtrl.SetToUIStateExtra(OperateBackFlowUtil.IsSignMonthCardValid() ? "Got" : "Normal");
		for (int i = 0; i < m_dayCtrls.Count; i++)
		{
			ActivityParam activityParam = p1.OperationalActivityParms.get_Item(i);
			List<BagItem> rewardItems = OperateBackFlowUtil.GetRewardItems(p1, activityParam);
			m_dayCtrls.get_Item(i).SetItemInfo(rewardItems.get_Item(0), p1, activityParam);
		}
	}
}
