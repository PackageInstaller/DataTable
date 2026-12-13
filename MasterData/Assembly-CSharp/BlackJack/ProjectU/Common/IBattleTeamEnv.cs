using System.Collections.Generic;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public interface IBattleTeamEnv
{
	ListPool<BattleActorBase> _0024nuC();

	int _0024NuC(ControllerId _1);

	int _0024ouC(ControllerId _1, FaBaoCustomizeType _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024OuC(ControllerId _1);

	void _0024puC(BattleCamp _1, List<int> _1, bool _1);
}
