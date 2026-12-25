using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class GDChallengeBattleRewardUICtrl : UIControllerBase
{
	public Action<LimitTreasureInfo, GDChallengeRewardState> ActionOnTreasureClick;

	private LimitTreasureInfo m_treasureInfo;

	private GDChallengeRewardState m_rewardState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_rewardBtn;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_rewardBtn.onClick.AddListener(OnRewardClick);
	}

	public GDChallengeRewardState UpdateView(GDTribulationLevelInfo p1, LimitTreasureInfo p2)
	{
		m_treasureInfo = p2;
		m_rewardState = GetChallengeTreasureState(p1.LevelID, p2, p1);
		string p3 = "Lock";
		switch (m_rewardState)
		{
		case GDChallengeRewardState.Got:
			p3 = "Got";
			break;
		case GDChallengeRewardState.CanGet:
			p3 = "CanOpen";
			break;
		case GDChallengeRewardState.Expired:
			p3 = "Expired";
			break;
		}
		m_mainStateCtrl.SetToUIStateExtra(p3, p2: true);
		return m_rewardState;
	}

	private GDChallengeRewardState GetChallengeTreasureState(int p1, LimitTreasureInfo p2, GDTribulationLevelInfo p3 = null)
	{
		if (p3 == null)
		{
			p3 = GDTribulationMainUtil.GetGDTribulationLevelInfo(p1);
		}
		if (p3 == null)
		{
			return GDChallengeRewardState.Lock;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(p3.LevelID);
		bool flag = false;
		if (p2.EndWeeks > 0)
		{
			DateTime dateTime = GameStaticVar.gamePlayer._0024PUd();
			if (GDTribulationMainUtil.GetChallengeTreasureEndTime(configDataGDTribulationLevelInfo.EntryId, p2) < dateTime)
			{
				flag = true;
			}
		}
		bool value = false;
		if (!p3.LimitTreasureInfos.TryGetValue(p2.TId, out value))
		{
			if (!flag)
			{
				return GDChallengeRewardState.Lock;
			}
			return GDChallengeRewardState.Expired;
		}
		if (value)
		{
			return GDChallengeRewardState.Got;
		}
		return GDChallengeRewardState.CanGet;
	}

	private void OnRewardClick()
	{
		if (m_rewardState != GDChallengeRewardState.Got && ActionOnTreasureClick != null)
		{
			ActionOnTreasureClick(m_treasureInfo, m_rewardState);
		}
	}
}
