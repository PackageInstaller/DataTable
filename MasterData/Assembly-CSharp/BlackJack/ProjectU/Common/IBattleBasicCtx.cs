using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleBasicCtx
{
	void _0024KDC(bool _1);

	void _0024LDC(int _1, bool _1);

	bool _0024mDC(int _1);

	BattleType _0024MDC();

	int _0024nDC(GameInitParamType _1);

	Dictionary<GameInitParamType, int> _0024NDC();
}
