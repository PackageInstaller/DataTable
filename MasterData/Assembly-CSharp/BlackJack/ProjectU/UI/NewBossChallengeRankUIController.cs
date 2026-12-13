using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class NewBossChallengeRankUIController : CommonActivityRankUIController
{
	[AutoBind("./AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardViewButton;

	[AutoBind("./AchievementButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rewardViewButtonStateCtrl;

	[AutoBind("./RemindTextGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_remindTextGroup;

	[AutoBind("./RemindTextGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_remindText;

	public event Action<UserSummary> EventOnSquadDetailButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		GameObjectUtility.AddControllerToGameObject<BossChallengeRankItemUIController>(ScrollPool.poolInfo[0].prefab);
		m_selfItemCtrl = GameObjectUtility.AddControllerToGameObject<BossChallengeRankItemUIController>(SelfItem);
		BossChallengeRankItemUIController obj = m_selfItemCtrl as BossChallengeRankItemUIController;
		obj.Init();
		obj.EventOnSquadDetailButtonClick += OnSquadDetailButtonClick;
		base.OnBindFiledsCompleted();
	}

	public void UpdateButtonState(RankingListType _1)
	{
		if (_1 == RankingListType.RankingListType_BossChallengeExTotalScore)
		{
			m_rewardViewButtonStateCtrl.SetToUIStateExtra("Show");
		}
		else
		{
			m_rewardViewButtonStateCtrl.SetToUIStateExtra("Close");
		}
	}

	protected override void OnPoolObjectCreated(string _1, GameObject _1)
	{
		base.OnPoolObjectCreated(_1, _1);
		BossChallengeRankItemUIController component = _1.GetComponent<BossChallengeRankItemUIController>();
		component.Init();
		component.EventOnSquadDetailButtonClick += OnSquadDetailButtonClick;
	}

	public override void UpdateOtherInfo(RankingListType _1)
	{
		m_remindTextGroup.SetActiveSafely(_1 != RankingListType.RankingListType_BossChallengeExTotalScore);
		if (m_remindText != null)
		{
			m_remindText.text = ((_1 == RankingListType.RankingListType_CliqueChallengeEnergyAct) ? StringTableId.StringTableId_FaBaoRankTip6.GetString() : StringTableId.StringTableId_FaBaoRankTip5.GetString());
		}
	}

	protected override void OnUIItemNeedFill(UIControllerBase _1)
	{
		base.OnUIItemNeedFill(_1);
	}

	private void OnSquadDetailButtonClick(UserSummary _1)
	{
		if (EventOnSquadDetailButtonClick != null)
		{
			EventOnSquadDetailButtonClick(_1);
		}
	}
}
