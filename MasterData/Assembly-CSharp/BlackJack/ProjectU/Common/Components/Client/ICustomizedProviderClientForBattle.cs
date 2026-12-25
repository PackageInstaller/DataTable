using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface ICustomizedProviderClientForBattle : ICustomizedProviderForBattle
{
	bool _0024STd(BattleType p1, List<int> p2);

	bool _0024tTd(BattleType p1);

	void _0024TTd(BattleType p1, bool p2, ref bool p3, List<int> p4);

	bool _0024uTd(BattleType p1, int p2);
}
