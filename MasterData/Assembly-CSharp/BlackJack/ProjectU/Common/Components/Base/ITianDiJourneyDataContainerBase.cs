using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITianDiJourneyDataContainerBase
{
	List<TianDiJourneyOperationalActivityHistory> _0024GJE();

	void _0024hJE(TianDiJourneyOperationalActivityHistory _1);

	void _0024HJE(int _1);

	TianDiJourneyOperationalActivityHistory _0024iJE(int _1);

	int _0024IJE(RankingListType _1, int _1);

	void _0024jJE(RankingListType _1, int _1, int _1);

	bool _0024JJE(int _1);

	void _0024kJE(int _1);

	List<TianDiJourneyMilestoneItem> _0024KJE();

	void _0024lJE(TianDiJourneyMilestoneItem _1);

	TianDiJourneyMilestoneItem_ArenaRecord _0024LJE(int _1, int _1);

	void _0024mJE(TianDiJourneyMilestoneItem _1);

	void _0024MJE(TianDiJourneyClimbTowerRecord _1);

	TianDiJourneyClimbTowerRecord _0024nJE(int _1);

	List<TianDiJourneyAbyssChallengeHardItem> _0024NJE();

	void _0024oJE(TianDiJourneyAbyssChallengeHardItem _1);

	TianDiJourneySBSectSeasonRecord _0024OJE(int _1);

	void _0024pJE(int _1, int _1, int _1);

	TianDiJourneyGDTribulationBossRecord _0024PJE(int _1);

	void _0024qJE(TianDiJourneyGDTribulationBossRecord _1);
}
