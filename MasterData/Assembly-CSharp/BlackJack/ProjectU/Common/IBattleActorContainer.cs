using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorContainer
{
	List<BattleTeamBase> _0024hqC();

	IEnumerable<BattleTeamBase> _0024HqC(BattleTeamType _1);

	BattleActorBase _0024LqC(int _1, bool _1 = false);

	BattleActorChar _0024mqC(int _1, bool _1 = false);

	IEnumerable<BattleActorChar> _0024MqC(BattleTeamType _1);

	List<BattleActorChar> _0024nqC();

	List<BattleActorChar> _0024NqC();

	List<BattleActorChar> _0024oqC(bool _1 = false);

	BattleActorChar _0024RqC(Grid2D _1);

	BattleActorFacilitie _0024sqC(Grid2D _1);

	BattleActorGroundBuf _0024SqC(Grid2D _1);

	BattleActorWeatherBuf _0024tqC(Grid2D _1);

	BattleTeamBase _0024IqC(ControllerId _1);

	BattleTeamBase _0024jqC(BattleTeamType _1);

	BattleTeamBase _0024JqC(int _1);

	BattleTeamBase _0024kqC(ControllerId _1);

	IEnumerable<BattleTeamBase> _0024KqC(ControllerId _1);

	int _0024lqC(ControllerId _1);

	BattleTeamPlayer _0024WqC(string _1);

	BattleCamp _0024xqC(string _1);

	BattleActorSouShenMonsterRefiner _0024BqC(ControllerId _1);
}
