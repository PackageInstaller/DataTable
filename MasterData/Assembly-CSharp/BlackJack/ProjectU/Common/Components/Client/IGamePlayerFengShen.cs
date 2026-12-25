using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFengShen : IGamePlayerFengShenBase
{
	FengShenRoundInfo _0024lxd();

	IStaticActor _0024Lxd(int p1, int p2, int p3);

	int _0024mxd(int p1);

	void _0024Mxd(int p1, int p2);

	void _0024nxd(out FengShenFinalStatisticsInfo p1);

	void _0024Nxd(int p1);

	void _0024oxd(int p1, int p2, bool p3);

	void _0024Oxd(int p1, int p2, bool p3);

	void _0024pxd(int p1);

	void _0024Pxd(FengShenTrainingInfo p1, IEnumerable<FengShenMapEventInfo> p2);

	void _0024qxd(List<int> p1);

	void _0024Qxd(int p1);

	void _0024rxd(int p1, bool p2, out FengShenFinalStatisticsInfo p3);

	void _0024Rxd(FengShenTrainingInfo p1);

	Dictionary<FengShenTrainingPropertyType, int> _0024sxd(FengShenTrainingInfo p1, List<int> p2);

	FengShenTrainingEffectMultipleResultInfo _0024Sxd(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024Txd(int p1);

	void _0024txd(FengShenTrainingInfo p1);
}
