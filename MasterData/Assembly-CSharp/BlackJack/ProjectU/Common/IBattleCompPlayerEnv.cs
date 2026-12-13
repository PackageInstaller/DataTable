using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompPlayerEnv : IBattleCompBase, IBattlePlayerEnv
{
	IEnumerable<IBufProvider> _0024Pbd(BattleActorChar _1);

	IEnumerable<int> _0024qbd(string _1);

	Dictionary<PlayerEnvExtType, int> _0024Qbd(string _1);

	IEnumerable<int> _0024sbd(ControllerId _1);

	bool _0024rbd(ControllerId _1, BattleActorBase _1);

	int _0024Rbd(string _1, PlayerEnvExtType _1);
}
