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

	public GDChallengeRewardState UpdateView(GDTribulationLevelInfo _1, LimitTreasureInfo _1)
	{
		m_treasureInfo = _1;
		m_rewardState = GetChallengeTreasureState(_1.LevelID, _1, _1);
		string text = "Lock";
		switch (m_rewardState)
		{
		case GDChallengeRewardState.Got:
			text = "Got";
			break;
		case GDChallengeRewardState.CanGet:
			text = "CanOpen";
			break;
		case GDChallengeRewardState.Expired:
			text = "Expired";
			break;
		}
		m_mainStateCtrl.SetToUIStateExtra(text, true);
		return m_rewardState;
	}

	private GDChallengeRewardState GetChallengeTreasureState(int _1, LimitTreasureInfo _1, GDTribulationLevelInfo _1 = null)
	{
		if (_1 == null)
		{
			_1 = GDTribulationMainUtil.GetGDTribulationLevelInfo(_1);
		}
		if (_1 == null)
		{
			return GDChallengeRewardState.Lock;
		}
		ConfigDataGDTribulationLevelInfo configDataGDTribulationLevelInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationLevelInfo(_1.LevelID);
		bool flag = false;
		if (_1.EndWeeks > 0)
		{
			DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
			if (GDTribulationMainUtil.GetChallengeTreasureEndTime(configDataGDTribulationLevelInfo.EntryId, _1) < dateTime)
			{
				flag = true;
			}
		}
		bool value = false;
		if (!_1.LimitTreasureInfos.TryGetValue(_1.TId, out value))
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
