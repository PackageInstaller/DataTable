using System.Collections.Generic;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public interface IBattleTeamEnv
{
	ListPool<BattleActorBase> _0024PPC();

	int _0024qPC(ControllerId _1);

	int _0024QPC(ControllerId _1, FaBaoCustomizeType _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024rPC(ControllerId _1);

	void _0024RPC(BattleCamp _1, List<int> _1, bool _1);
}
