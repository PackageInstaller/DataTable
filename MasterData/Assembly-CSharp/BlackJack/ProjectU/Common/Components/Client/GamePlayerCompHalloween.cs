using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompHalloween : GamePlayerCompHalloweenBase, IGamePlayerCompHalloween, IGamePlayerHalloween, IGamePlayerHalloweenBase, IGamePlayerCompHalloweenBase, IGamePlayerComp
{
	public GamePlayerCompHalloween(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public HashSet<int> _0024Uxd()
	{
		return m_dcBase._0024zaE();
	}

	public void _0024Txd(bool _1, int _1, BattleRecord _1)
	{
		BattleResultStatInfo battleResultStatInfo = (m_compBattleBase as IGamePlayerCompBattle)._0024OTd();
		_0024RYD(_1, _1, _1, battleResultStatInfo._0024MEb());
	}

	public HashSet<int> _0024uxd()
	{
		return m_dcBase._0024yaE();
	}
}
