using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface ICustomizedProviderClientForBattle : ICustomizedProviderForBattle
{
	bool _0024Mod(BattleType _1, List<int> _1);

	bool _0024nod(BattleType _1);

	void _0024Nod(BattleType _1, bool _1, ref bool _1, List<int> _1);

	bool _0024ood(BattleType _1, int _1);
}
