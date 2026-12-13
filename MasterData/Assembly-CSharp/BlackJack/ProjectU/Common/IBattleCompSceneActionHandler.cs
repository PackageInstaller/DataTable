using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSceneActionHandler : IBattleCompBase
{
	bool HasAction { get; }

	bool _0024twC();

	void _0024TwC(ConfigDataBattleSceneActionInfo _1);

	void _0024uwC(int _1);

	void _0024UwC(List<int> _1);

	void _0024vwC();

	bool _0024SwC();
}
