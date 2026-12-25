using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCompBattle : IGamePlayerCompBattleBase, IGamePlayerComp, IGamePlayerBattleBase, IGamePlayerBattle
{
	void _0024rUd(BattleType p1, BattleRecord p2, BattleResultStatInfo p3);
}
