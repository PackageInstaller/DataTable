using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompTianDiJourney : GamePlayerCompTianDiJourneyBase, IGamePlayerCompTianDiJourney, IGamePlayerCompTianDiJourneyBase, IGamePlayerComp, IGamePlayerTianDiJourneyBase, IGamePlayerTianDiJourney
{
	private ITianDiJourneyDataContainer _0024YFb;

	public GamePlayerCompTianDiJourney(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024YFb = _0024NrB()._0024eRd() as ITianDiJourneyDataContainer;
		return true;
	}

	public void _0024OeD(List<TianDiJourneyMilestoneRankQueryItem> p1)
	{
		foreach (TianDiJourneyMilestoneRankQueryItem item in p1)
		{
			_0024YFb._0024ZKE((RankingListType)item.RankingListType, item.KeyList, item.RetList);
		}
		for (int i = 0; i < m_referenceMilestoneItems.Count; i++)
		{
			if (m_referenceMilestoneItems.get_Item(i).MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join && m_referenceMilestoneItems.get_Item(i) is TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase)
			{
				TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase2 = _0024Noc(tianDiJourneyMilestoneItem_ActivityBase.KeyId);
				tianDiJourneyMilestoneItem_ActivityBase.Rank = tianDiJourneyMilestoneItem_ActivityBase2.Rank;
			}
		}
	}

	public void _0024peD(List<TianDiJourneyAbyssChallengeHardItem> p1)
	{
		foreach (TianDiJourneyAbyssChallengeHardItem item in p1)
		{
			_0024YFb._0024ElE(item);
		}
		foreach (TianDiJourneyAbyssChallengeHardItem item2 in _0024YFb._0024elE())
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
