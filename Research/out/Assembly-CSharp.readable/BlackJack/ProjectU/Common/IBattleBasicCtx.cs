using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleBasicCtx
{
	void _0024FEC(bool p1);

	void _0024GEC(int p1, bool p2);

	bool _0024hEC(int p1);

	BattleType _0024HEC();

	int _0024iEC(GameInitParamType p1);

	Dictionary<GameInitParamType, int> _0024IEC();
}
