using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompHalloween : GamePlayerCompHalloweenBase, IGamePlayerCompHalloween, IGamePlayerHalloween, IGamePlayerHalloweenBase, IGamePlayerCompHalloweenBase, IGamePlayerComp
{
	public GamePlayerCompHalloween(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public HashSet<int> _0024qSd()
	{
		return m_dcBase._0024fue();
	}

	public void _0024pSd(bool _1, int _1, BattleRecord _1)
	{
		BattleResultStatInfo battleResultStatInfo = (m_compBattleBase as IGamePlayerCompBattle)._0024Kpd();
		_0024aTD(_1, _1, _1, battleResultStatInfo._0024lEb());
	}

	public HashSet<int> _0024PSd()
	{
		return m_dcBase._0024eue();
	}
}
