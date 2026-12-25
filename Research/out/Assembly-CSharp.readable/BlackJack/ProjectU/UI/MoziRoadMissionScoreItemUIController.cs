using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadMissionScoreItemUIController : UIControllerBase
{
	public Action<int> ActionOnGetReward;

	private int m_index;

	private MoziRoadMissionScoreItemData m_data;

	private CommonItemIconUIController m_itemIconCtrl;

	public Text m_scoreText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy;

	[AutoBind("./RedMark", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_redPointObj;

	public int Index => m_index;

	public MoziRoadMissionScoreItemData Data => m_data;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemIconCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, p2: true, p3: false, OnItemBtnClick);
	}

	public void Init(int p1, Text p2)
	{
		m_index = p1;
		m_scoreText = p2;
	}

	public void SetShow(bool p1)
	{
		gameObject.SetActiveSafely(p1);
		m_scoreText.SetActiveSafely(p1);
	}

	public void Refresh(MoziRoadMissionScoreItemData p1)
	{
		m_data = p1;
		if (p1 != null)
		{
			m_rootStateCtrl.SetToUIStateExtra((p1.rewardState == MoziRoadRewardState.Got) ? "Got" : "Normal");
			m_redPointObj.SetActiveSafely(p1.rewardState == MoziRoadRewardState.CanGet);
			m_effectStateCtrl.SetToUIStateExtra((p1.rewardState == MoziRoadRewardState.CanGet) ? "Show" : "Close");
			m_scoreText.text = p1.scoreConfig.Score.ToString();
			MoziRoadUtils.RefreshItemCtrl(m_itemIconCtrl, p1.scoreConfig.Reward, p3: true);
		}
	}

	private void OnItemBtnClick(UIControllerBase p1)
	{
		if (m_data == null)
		{
			return;
		}
		if (m_data.rewardState == MoziRoadRewardState.CanGet)
		{
			if (ActionOnGetReward != null)
			{
				ActionOnGetReward(m_data.scoreConfig.ID);
			}
		}
		else
		{
			m_itemIconCtrl.OnDefaultItemIconClickEvent(m_itemIconCtrl);
		}
	}
}
