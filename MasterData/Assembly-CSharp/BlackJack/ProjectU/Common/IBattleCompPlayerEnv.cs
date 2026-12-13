using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompPlayerEnv : IBattleCompBase, IBattlePlayerEnv
{
	IEnumerable<IBufProvider> _0024RFd(BattleActorChar _1);

	IEnumerable<int> _0024sFd(string _1);

	Dictionary<PlayerEnvExtType, int> _0024SFd(string _1);

	IEnumerable<int> _0024uFd(ControllerId _1);

	bool _0024tFd(ControllerId _1, BattleActorBase _1);

	int _0024TFd(string _1, PlayerEnvExtType _1);
}
