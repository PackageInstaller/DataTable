using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFengShen : IGamePlayerFengShenBase
{
	FengShenRoundInfo _0024fRd();

	IStaticActor _0024FRd(int _1, int _1, int _1);

	int _0024gRd(int _1);

	void _0024GRd(int _1, int _1);

	void _0024hRd(out FengShenFinalStatisticsInfo _1);

	void _0024HRd(int _1);

	void _0024iRd(int _1, int _1, bool _1);

	void _0024IRd(int _1, int _1, bool _1);

	void _0024jRd(int _1);

	void _0024JRd(FengShenTrainingInfo _1, IEnumerable<FengShenMapEventInfo> _1);

	void _0024kRd(List<int> _1);

	void _0024KRd(int _1);

	void _0024lRd(int _1, bool _1, out FengShenFinalStatisticsInfo _1);

	void _0024LRd(FengShenTrainingInfo _1);

	Dictionary<FengShenTrainingPropertyType, int> _0024mRd(FengShenTrainingInfo _1, List<int> _1);

	FengShenTrainingEffectMultipleResultInfo _0024MRd(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024NRd(int _1);

	void _0024nRd(FengShenTrainingInfo _1);
}
