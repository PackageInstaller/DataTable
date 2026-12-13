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
		m_itemIconCtrl = UIUtility.AttachCommonItemIconCtrl(m_itemDummy.transform, _1: true, _1: false, OnItemBtnClick);
	}

	public void Init(int _1, Text _1)
	{
		m_index = _1;
		m_scoreText = _1;
	}

	public void SetShow(bool _1)
	{
		gameObject.SetActiveSafely(_1);
		m_scoreText.SetActiveSafely(_1);
	}

	public void Refresh(MoziRoadMissionScoreItemData _1)
	{
		m_data = _1;
		if (_1 != null)
		{
			m_rootStateCtrl.SetToUIStateExtra((_1.rewardState == MoziRoadRewardState.Got) ? "Got" : "Normal");
			m_redPointObj.SetActiveSafely(_1.rewardState == MoziRoadRewardState.CanGet);
			m_effectStateCtrl.SetToUIStateExtra((_1.rewardState == MoziRoadRewardState.CanGet) ? "Show" : "Close");
			m_scoreText.text = _1.scoreConfig.Score.ToString();
			MoziRoadUtils.RefreshItemCtrl(m_itemIconCtrl, _1.scoreConfig.Reward, true);
		}
	}

	private void OnItemBtnClick(UIControllerBase _1)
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
