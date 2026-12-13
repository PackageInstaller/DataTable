using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerCompBattle : IGamePlayerCompBattleBase, IGamePlayerComp, IGamePlayerBattleBase, IGamePlayerBattle
{
	void _0024lpd(BattleType _1, BattleRecord _1, BattleResultStatInfo _1);
}
