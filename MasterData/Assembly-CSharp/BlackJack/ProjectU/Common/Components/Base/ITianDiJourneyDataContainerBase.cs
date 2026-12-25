using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITianDiJourneyDataContainerBase
{
	List<TianDiJourneyOperationalActivityHistory> _0024xKE();

	void _0024XKE(TianDiJourneyOperationalActivityHistory p1);

	void _0024yKE(int p1);

	TianDiJourneyOperationalActivityHistory _0024YKE(int p1);

	int _0024zKE(RankingListType p1, int p2);

	void _0024ZKE(RankingListType p1, int p2, int p3);

	bool _0024alE(int p1);

	void _0024AlE(int p1);

	List<TianDiJourneyMilestoneItem> _0024blE();

	void _0024BlE(TianDiJourneyMilestoneItem p1);

	TianDiJourneyMilestoneItem_ArenaRecord _0024clE(int p1, int p2);

	void _0024ClE(TianDiJourneyMilestoneItem p1);

	void _0024dlE(TianDiJourneyClimbTowerRecord p1);

	TianDiJourneyClimbTowerRecord _0024DlE(int p1);

	List<TianDiJourneyAbyssChallengeHardItem> _0024elE();

	void _0024ElE(TianDiJourneyAbyssChallengeHardItem p1);

	TianDiJourneySBSectSeasonRecord _0024flE(int p1);

	void _0024FlE(int p1, int p2, int p3);

	TianDiJourneyGDTribulationBossRecord _0024glE(int p1);

	void _0024GlE(TianDiJourneyGDTribulationBossRecord p1);
}
