using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerSwordCompetition : IGamePlayerSwordCompetitionBase
{
	void _0024CDD(int p1);

	void _0024dDD(int p1, bool p2, BattleRecord p3, List<int> p4);

	void _0024DDD(out int p1, out int p2);
}
