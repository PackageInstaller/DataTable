using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorContainer
{
	List<BattleTeamBase> _0024JUC();

	IEnumerable<BattleTeamBase> _0024kUC(BattleTeamType _1);

	BattleActorBase _0024oUC(int _1, bool _1 = false);

	BattleActorChar _0024OUC(int _1, bool _1 = false);

	IEnumerable<BattleActorChar> _0024pUC(BattleTeamType _1);

	List<BattleActorChar> _0024PUC();

	List<BattleActorChar> _0024qUC();

	List<BattleActorChar> _0024QUC(bool _1 = false);

	BattleActorChar _0024uUC(Grid2D _1);

	BattleActorFacilitie _0024UUC(Grid2D _1);

	BattleActorGroundBuf _0024vUC(Grid2D _1);

	BattleActorWeatherBuf _0024VUC(Grid2D _1);

	BattleTeamBase _0024lUC(ControllerId _1);

	BattleTeamBase _0024LUC(BattleTeamType _1);

	BattleTeamBase _0024mUC(int _1);

	BattleTeamBase _0024MUC(ControllerId _1);

	IEnumerable<BattleTeamBase> _0024nUC(ControllerId _1);

	int _0024NUC(ControllerId _1);

	BattleTeamPlayer _0024zUC(string _1);

	BattleCamp _0024ZUC(string _1);

	BattleActorSouShenMonsterRefiner _0024eUC(ControllerId _1);
}
