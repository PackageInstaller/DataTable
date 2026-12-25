using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBattlePass : GamePlayerCompBattlePassBase, IGamePlayerCompBattlePass, IGamePlayerCompBattlePassBase, IGamePlayerComp, IGamePlayerBattlePassBase, IGamePlayerBattlePass
{
	private IBattlePassDataContainer _0024kdb;

	public GamePlayerCompBattlePass(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024kdb = _0024NrB()._0024Wrd() as IBattlePassDataContainer;
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public void _0024vUd(int p1)
	{
		int num = _0024kdb._0024Dve();
		if (p1 <= num)
		{
			_0024qrB("GamePlayerCompBattlePass::BuyBattlePassLevel targetLevel error. targetLevel={0} level={1}", p1, num);
			return;
		}
		long p2 = 0L;
		if (!_0024tKD(_0024kdb._0024Dve(), p1, out p2))
		{
			_0024qrB("GamePlayerCompBattlePass::BuyBattlePassLevel CalCostForBuyBattlePassLevel failed. targetLevel={0} level={1}", p1, num);
		}
		else if (!m_compBasicCtxBase._0024RkD(CurrencyType.CurrencyType_Crystal, p2))
		{
			_0024qrB("GamePlayerCompBattlePass::BuyBattlePassLevel crystal not enough. targetLevel={0} level={1} crystal={2} cost={3}", p1, num, m_compBasicCtxBase._0024ckD(CurrencyType.CurrencyType_Crystal), p2);
		}
		else
		{
			m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_Crystal, -p2, GameFunctionType.GameFunctionType_BattlePassLevel);
			_0024kdb._0024eve(p1);
			int p3 = _0024kdb._0024Eve();
			_0024kdb._0024fve(0);
			_0024jNB(p3);
		}
	}

	public void _0024VUd(int p1, int p2)
	{
		_0024kdb._0024hve(p1);
		_0024kdb._0024ive(p2);
	}

	public void _0024wUd(bool p1)
	{
		_0024kdb._0024jve(p1);
	}
}
