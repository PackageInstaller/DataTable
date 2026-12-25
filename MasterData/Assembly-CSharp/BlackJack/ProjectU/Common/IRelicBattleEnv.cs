using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public interface IRelicBattleEnv
{
	Grid2D _0024aGd();

	BattleActorChar _0024AGd();

	void _0024bGd(BattleActorChar p1);

	bool _0024BGd(int p1);

	int _0024cGd();

	List<ConfigDataBattleAchievementInfo> _0024CGd();

	bool _0024dGd(out int p1, out int p2);
}
