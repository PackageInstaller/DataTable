using System.Collections.Generic;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public interface IBattleTeamEnv
{
	ListPool<BattleActorBase> _0024NvC();

	int _0024ovC(ControllerId p1);

	int _0024OvC(ControllerId p1, FaBaoCustomizeType p2);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024pvC(ControllerId p1);

	void _0024PvC(BattleCamp p1, List<int> p2, bool p3);
}
