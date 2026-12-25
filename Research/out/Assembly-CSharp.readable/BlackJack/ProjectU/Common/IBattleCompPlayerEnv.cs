using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompPlayerEnv : IBattleCompBase, IBattlePlayerEnv
{
	IEnumerable<IBufProvider> _0024TGd(BattleActorChar p1);

	IEnumerable<int> _0024uGd(string p1);

	Dictionary<PlayerEnvExtType, int> _0024UGd(string p1);

	IEnumerable<int> _0024wGd(ControllerId p1);

	bool _0024vGd(ControllerId p1, BattleActorBase p2);

	int _0024VGd(string p1, PlayerEnvExtType p2);
}
