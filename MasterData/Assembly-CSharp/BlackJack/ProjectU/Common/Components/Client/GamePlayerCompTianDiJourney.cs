using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTianDiJourney : GamePlayerCompTianDiJourneyBase, IGamePlayerCompTianDiJourney, IGamePlayerCompTianDiJourneyBase, IGamePlayerComp, IGamePlayerTianDiJourneyBase, IGamePlayerTianDiJourney
{
	private ITianDiJourneyDataContainer _0024EDb;

	public GamePlayerCompTianDiJourney(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024EDb = _0024kPB()._0024zLd() as ITianDiJourneyDataContainer;
		return true;
	}

	public void _0024CYd(List<TianDiJourneyMilestoneRankQueryItem> _1)
	{
		foreach (TianDiJourneyMilestoneRankQueryItem item in _1)
		{
			_0024EDb._0024AdE((RankingListType)item.RankingListType, item.KeyList, item.RetList);
		}
		for (int i = 0; i < m_referenceMilestoneItems.Count; i++)
		{
			if (m_referenceMilestoneItems.get_Item(i).MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join && m_referenceMilestoneItems.get_Item(i) is TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase)
			{
				TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase2 = _0024alc(tianDiJourneyMilestoneItem_ActivityBase.KeyId);
				tianDiJourneyMilestoneItem_ActivityBase.Rank = tianDiJourneyMilestoneItem_ActivityBase2.Rank;
			}
		}
	}

	public void _0024dYd(List<TianDiJourneyAbyssChallengeHardItem> _1)
	{
		foreach (TianDiJourneyAbyssChallengeHardItem item in _1)
		{
			_0024EDb._0024FdE(item);
		}
		foreach (TianDiJourneyAbyssChallengeHardItem item2 in _0024EDb._0024fdE())
		{
			TianDiJourneyMilestoneItem_AbysslChallenge tianDiJourneyMilestoneItem_AbysslChallenge = new TianDiJourneyMilestoneItem_AbysslChallenge();
			tianDiJourneyMilestoneItem_AbysslChallenge.KeyId = item2.LevelId;
			tianDiJourneyMilestoneItem_AbysslChallenge.ReachTime = item2.EndTime;
			tianDiJourneyMilestoneItem_AbysslChallenge.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeHard;
			tianDiJourneyMilestoneItem_AbysslChallenge.IsNewHard = item2.IsNewHard;
			tianDiJourneyMilestoneItem_AbysslChallenge.Round = item2.Round;
			tianDiJourneyMilestoneItem_AbysslChallenge.Score = item2.Score;
			tianDiJourneyMilestoneItem_AbysslChallenge.Rank = item2.Rank;
			m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_AbysslChallenge);
		}
	}
}
