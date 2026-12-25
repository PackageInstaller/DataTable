using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompSwordCompetitionBase : IGamePlayerComp, IGamePlayerSwordCompetitionBase
{
	void _0024dpe(int p1);

	void _0024epe(int p1, bool p2, List<int> p3, BattleRecord p4, BattleStatisticsInfo p5, List<int> p6);

	int _0024Epe();
}
