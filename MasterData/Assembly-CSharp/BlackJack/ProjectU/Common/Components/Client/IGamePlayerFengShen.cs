using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFengShen : IGamePlayerFengShenBase
{
	FengShenRoundInfo _0024jwd();

	IStaticActor _0024Jwd(int _1, int _1, int _1);

	int _0024kwd(int _1);

	void _0024Kwd(int _1, int _1);

	void _0024lwd(out FengShenFinalStatisticsInfo _1);

	void _0024Lwd(int _1);

	void _0024mwd(int _1, int _1, bool _1);

	void _0024Mwd(int _1, int _1, bool _1);

	void _0024nwd(int _1);

	void _0024Nwd(FengShenTrainingInfo _1, IEnumerable<FengShenMapEventInfo> _1);

	void _0024owd(List<int> _1);

	void _0024Owd(int _1);

	void _0024pwd(int _1, bool _1, out FengShenFinalStatisticsInfo _1);

	void _0024Pwd(FengShenTrainingInfo _1);

	Dictionary<FengShenTrainingPropertyType, int> _0024qwd(FengShenTrainingInfo _1, List<int> _1);

	FengShenTrainingEffectMultipleResultInfo _0024Qwd(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1);

	IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024Rwd(int _1);

	void _0024rwd(FengShenTrainingInfo _1);
}
