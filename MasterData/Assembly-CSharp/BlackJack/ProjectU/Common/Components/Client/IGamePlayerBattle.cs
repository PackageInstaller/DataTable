using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBattle : IGamePlayerBattleBase
{
	Dictionary<int, Grid2D> _0024kpd(BattleType _1, BattleFormationArchiveType _1, ConfigDataBattleSceneInfo _1, BattleCamp _1, out List<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	void _0024Lpd(BattleResultStatInfo _1);

	BattleResultStatInfo _0024Kpd();

	void _0024mpd(ulong _1);

	IClientGameSession _0024Mpd();

	bool _0024npd(GameSessionInitInfo _1);

	void _0024Npd();

	void _0024opd(BattleRecord _1, BattleStatisticsInfo _1);

	bool _0024Opd(int _1);
}
