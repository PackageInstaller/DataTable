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

	private void OnItemClick(ConfigDataBackFlowActivity _1, ActivityParam _1)
	{
		if (ActionOnDailySignClick != null)
		{
			ActionOnDailySignClick(_1, _1);
		}
	}

	public static void UpdateRedPoint(ConfigDataBackFlowActivity _1, bool _1 = false)
	{
		string text = Singleton<RedPointSystem>.Instance._0024spb(RedPointSystem.E_UIList.E_MAIN_LONGTIMEBACKFLOWACTIVITY_SUBACTIVITY, _1.ID);
		Singleton<RedPointSystem>.Instance._0024ppb(text, 0);
		foreach (ActivityParam operationalActivityParm in _1.OperationalActivityParms)
		{
			if (OperateBackFlowUtil.CanSignGetReward(_1, operationalActivityParm))
			{
				Singleton<RedPointSystem>.Instance._0024ppb(text, 1);
				break;
			}
		}
	}

	public override void UpdatePanel(ConfigDataBackFlowActivity _1, bool _1)
	{
		UpdateRedPoint(_1);
		base.UpdatePanel(_1, _1);
		m_monthCardStateCtrl.SetToUIStateExtra(OperateBackFlowUtil.IsSignMonthCardValid() ? "Got" : "Normal");
		for (int i = 0; i < m_dayCtrls.Count; i++)
		{
			ActivityParam activityParam = _1.OperationalActivityParms.get_Item(i);
			List<BagItem> rewardItems = OperateBackFlowUtil.GetRewardItems(_1, activityParam);
			m_dayCtrls.get_Item(i).SetItemInfo(rewardItems.get_Item(0), _1, activityParam);
		}
	}
}
