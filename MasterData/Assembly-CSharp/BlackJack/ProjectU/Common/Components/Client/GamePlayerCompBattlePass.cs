using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBattlePass : GamePlayerCompBattlePassBase, IGamePlayerCompBattlePass, IGamePlayerCompBattlePassBase, IGamePlayerComp, IGamePlayerBattlePassBase, IGamePlayerBattlePass
{
	private IBattlePassDataContainer _0024MCb;

	public GamePlayerCompBattlePass(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024MCb = _0024fQB()._0024Uqd() as IBattlePassDataContainer;
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public void _0024tTd(int _1)
	{
		int num = _0024MCb._0024OTe();
		if (_1 <= num)
		{
			_0024HQB("GamePlayerCompBattlePass::BuyBattlePassLevel targetLevel error. targetLevel={0} level={1}", _1, num);
			return;
		}
		long _2 = 0L;
		if (!_0024rJD(_0024MCb._0024OTe(), _1, out _2))
		{
			_0024HQB("GamePlayerCompBattlePass::BuyBattlePassLevel CalCostForBuyBattlePassLevel failed. targetLevel={0} level={1}", _1, num);
		}
		else if (!m_compBasicCtxBase._0024PjD(CurrencyType.CurrencyType_Crystal, _2))
		{
			_0024HQB("GamePlayerCompBattlePass::BuyBattlePassLevel crystal not enough. targetLevel={0} level={1} crystal={2} cost={3}", _1, num, m_compBasicCtxBase._0024ajD(CurrencyType.CurrencyType_Crystal), _2);
		}
		else
		{
			m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_Crystal, -_2, GameFunctionType.GameFunctionType_BattlePassLevel);
			_0024MCb._0024pTe(_1);
			int num2 = _0024MCb._0024PTe();
			_0024MCb._0024qTe(0);
			_0024AnB(num2);
		}
	}

	public void _0024TTd(int _1, int _1)
	{
		_0024MCb._0024sTe(_1);
		_0024MCb._0024tTe(_1);
	}

	public void _0024uTd(bool _1)
	{
		_0024MCb._0024uTe(_1);
	}
}
