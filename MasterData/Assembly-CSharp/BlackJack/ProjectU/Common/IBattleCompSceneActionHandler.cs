using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompSceneActionHandler : IBattleCompBase
{
	bool HasAction { get; }

	bool _0024wBd();

	void _0024WBd(ConfigDataBattleSceneActionInfo p1);

	void _0024xBd(int p1);

	void _0024XBd(List<int> p1);

	void _0024yBd();

	bool _0024VBd();
}
