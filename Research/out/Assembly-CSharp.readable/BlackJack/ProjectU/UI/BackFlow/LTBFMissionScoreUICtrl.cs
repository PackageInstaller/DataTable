using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI.BackFlow;

public class LTBFMissionScoreUICtrl : UIControllerBase
{
	public Action<int> ActionOnMissionScoreItemClick;

	private GameObjectPool<LTBFMissionScoreItemUICtrl> m_scoreItemPool = new GameObjectPool<LTBFMissionScoreItemUICtrl>();

	[AutoBind("./ItemGroup/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreItemProto;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_scoreItemsRoot;

	[AutoBind("./CurrentScoreGroup/ScoreGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_currScore;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_scoreItemPool.Setup(m_scoreItemProto, m_scoreItemsRoot);
		m_scoreItemProto.SetActiveSafely(p2: false);
	}

	public void UpdateInfo(ConfigDataBackFlowActivity p1)
	{
		m_scoreItemPool.Deactive();
		m_currScore.SetTextSafely(OperateBackFlowUtil.GetMissionMaxScore());
		ConfigDataBackFlowMissionRewardInfo rewardInfo = OperateBackFlowUtil.GetRewardInfo(p1.BackFlowID);
		if (rewardInfo == null)
		{
			Debug.LogError("rewardInfo is null: " + p1.BackFlowID);
			return;
		}
		for (int i = 0; i < rewardInfo.BackFlowPoints.Count; i++)
		{
			LTBFMissionScoreItemUICtrl lTBFMissionScoreItemUICtrl = m_scoreItemPool.Allocate();
			lTBFMissionScoreItemUICtrl.SetItemInfo(rewardInfo.DropReward.get_Item(i), rewardInfo.BackFlowPoints.get_Item(i));
			lTBFMissionScoreItemUICtrl.ActionOnScoreItemClick = (int obj) =>
			{
				if (ActionOnMissionScoreItemClick != null)
				{
					ActionOnMissionScoreItemClick(obj);
				}
			};
		}
	}
}
