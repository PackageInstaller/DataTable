using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleBasicCtx
{
	void _0024Ozc(bool _1);

	void _0024Pzc(int _1, bool _1);

	bool _0024qzc(int _1);

	BattleType _0024Qzc();

	int _0024rzc(GameInitParamType _1);

	Dictionary<GameInitParamType, int> _0024Rzc();
}
