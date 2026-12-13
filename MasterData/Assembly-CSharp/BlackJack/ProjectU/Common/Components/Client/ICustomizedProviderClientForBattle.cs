using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface ICustomizedProviderClientForBattle : ICustomizedProviderForBattle
{
	bool _0024QSd(BattleType _1, List<int> _1);

	bool _0024rSd(BattleType _1);

	void _0024RSd(BattleType _1, bool _1, ref bool _1, List<int> _1);

	bool _0024sSd(BattleType _1, int _1);
}
