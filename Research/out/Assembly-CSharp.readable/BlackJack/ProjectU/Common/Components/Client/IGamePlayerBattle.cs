using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBattle : IGamePlayerBattleBase
{
	Dictionary<int, Grid2D> _0024qUd(BattleType p1, BattleFormationArchiveType p2, ConfigDataBattleSceneInfo p3, BattleCamp p4, out List<PlayerTeamBattleFormationInfo.ReInforceItem> p5);

	void _0024RUd(BattleResultStatInfo p1);

	BattleResultStatInfo _0024QUd();

	void _0024sUd(ulong p1);

	IClientGameSession _0024SUd();

	bool _0024tUd(GameSessionInitInfo p1);

	void _0024TUd();

	void _0024uUd(BattleRecord p1, BattleStatisticsInfo p2);

	bool _0024UUd(int p1);
}
