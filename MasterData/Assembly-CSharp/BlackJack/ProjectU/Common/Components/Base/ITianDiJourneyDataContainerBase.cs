using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITianDiJourneyDataContainerBase
{
	List<TianDiJourneyOperationalActivityHistory> _0024yCE();

	void _0024YCE(TianDiJourneyOperationalActivityHistory _1);

	void _0024zCE(int _1);

	TianDiJourneyOperationalActivityHistory _0024ZCE(int _1);

	int _0024adE(RankingListType _1, int _1);

	void _0024AdE(RankingListType _1, int _1, int _1);

	bool _0024bdE(int _1);

	void _0024BdE(int _1);

	List<TianDiJourneyMilestoneItem> _0024cdE();

	void _0024CdE(TianDiJourneyMilestoneItem _1);

	TianDiJourneyMilestoneItem_ArenaRecord _0024ddE(int _1, int _1);

	void _0024DdE(TianDiJourneyMilestoneItem _1);

	void _0024edE(TianDiJourneyClimbTowerRecord _1);

	TianDiJourneyClimbTowerRecord _0024EdE(int _1);

	List<TianDiJourneyAbyssChallengeHardItem> _0024fdE();

	void _0024FdE(TianDiJourneyAbyssChallengeHardItem _1);

	TianDiJourneySBSectSeasonRecord _0024gdE(int _1);

	void _0024GdE(int _1, int _1, int _1);

	TianDiJourneyGDTribulationBossRecord _0024hdE(int _1);

	void _0024HdE(TianDiJourneyGDTribulationBossRecord _1);
}
