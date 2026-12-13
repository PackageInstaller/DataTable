using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBattle : IGamePlayerBattleBase
{
	Dictionary<int, Grid2D> _0024oTd(BattleType _1, BattleFormationArchiveType _1, ConfigDataBattleSceneInfo _1, BattleCamp _1, out List<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	void _0024PTd(BattleResultStatInfo _1);

	BattleResultStatInfo _0024OTd();

	void _0024qTd(ulong _1);

	IClientGameSession _0024QTd();

	bool _0024rTd(GameSessionInitInfo _1);

	void _0024RTd();

	void _0024sTd(BattleRecord _1, BattleStatisticsInfo _1);

	bool _0024STd(int _1);
}
