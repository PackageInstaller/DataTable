using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleActorContainer
{
	List<BattleTeamBase> _0024kVC();

	IEnumerable<BattleTeamBase> _0024KVC(BattleTeamType p1);

	BattleActorBase _0024OVC(int p1, bool p2 = false);

	BattleActorChar _0024pVC(int p1, bool p2 = false);

	IEnumerable<BattleActorChar> _0024PVC(BattleTeamType p1);

	List<BattleActorChar> _0024qVC();

	List<BattleActorChar> _0024QVC();

	List<BattleActorChar> _0024rVC(bool p1 = false);

	BattleActorChar _0024UVC(Grid2D p1);

	BattleActorFacilitie _0024vVC(Grid2D p1);

	BattleActorGroundBuf _0024VVC(Grid2D p1);

	BattleActorWeatherBuf _0024wVC(Grid2D p1);

	BattleTeamBase _0024LVC(ControllerId p1);

	BattleTeamBase _0024mVC(BattleTeamType p1);

	BattleTeamBase _0024MVC(int p1);

	BattleTeamBase _0024nVC(ControllerId p1);

	IEnumerable<BattleTeamBase> _0024NVC(ControllerId p1);

	int _0024oVC(ControllerId p1);

	BattleTeamPlayer _0024ZVC(string p1);

	BattleCamp _0024awC(string p1);

	BattleActorSouShenMonsterRefiner _0024EVC(ControllerId p1);
}
