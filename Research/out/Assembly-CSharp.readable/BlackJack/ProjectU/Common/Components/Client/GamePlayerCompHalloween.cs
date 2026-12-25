using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayerCompHalloween : GamePlayerCompHalloweenBase, IGamePlayerCompHalloween, IGamePlayerHalloween, IGamePlayerHalloweenBase, IGamePlayerCompHalloweenBase, IGamePlayerComp
{
	public GamePlayerCompHalloween(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public HashSet<int> _0024Wyd()
	{
		return m_dcBase._0024oBE();
	}

	public void _0024Vyd(bool p1, int p2, BattleRecord p3)
	{
		BattleResultStatInfo battleResultStatInfo = (m_compBattleBase as IGamePlayerCompBattle)._0024QUd();
		_0024TZD(p1, p2, p3, battleResultStatInfo._0024Sfb());
	}

	public HashSet<int> _0024wyd()
	{
		return m_dcBase._0024nBE();
	}
}
