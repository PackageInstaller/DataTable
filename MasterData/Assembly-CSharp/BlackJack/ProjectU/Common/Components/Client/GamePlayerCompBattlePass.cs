using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GamePlayerCompBattlePass : GamePlayerCompBattlePassBase, IGamePlayerCompBattlePass, IGamePlayerCompBattlePassBase, IGamePlayerComp, IGamePlayerBattlePassBase, IGamePlayerBattlePass
{
	private IBattlePassDataContainer _0024rAb;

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
		_0024rAb = _0024kPB()._0024RLd() as IBattlePassDataContainer;
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public void _0024ppd(int _1)
	{
		int num = _0024rAb._0024Une();
		if (_1 <= num)
		{
			_0024MPB("GamePlayerCompBattlePass::BuyBattlePassLevel targetLevel error. targetLevel={0} level={1}", _1, num);
			return;
		}
		long _2 = 0L;
		if (!_0024SED(_0024rAb._0024Une(), _1, out _2))
		{
			_0024MPB("GamePlayerCompBattlePass::BuyBattlePassLevel CalCostForBuyBattlePassLevel failed. targetLevel={0} level={1}", _1, num);
		}
		else if (!m_compBasicCtxBase._0024reD(CurrencyType.CurrencyType_Crystal, _2))
		{
			_0024MPB("GamePlayerCompBattlePass::BuyBattlePassLevel crystal not enough. targetLevel={0} level={1} crystal={2} cost={3}", _1, num, m_compBasicCtxBase._0024BeD(CurrencyType.CurrencyType_Crystal), _2);
		}
		else
		{
			m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_Crystal, -_2, GameFunctionType.GameFunctionType_BattlePassLevel);
			_0024rAb._0024vne(_1);
			int num2 = _0024rAb._0024Vne();
			_0024rAb._0024wne(0);
			_0024BmB(num2);
		}
	}

	public void _0024Ppd(int _1, int _1)
	{
		_0024rAb._0024yne(_1);
		_0024rAb._0024zne(_1);
	}

	public void _0024qpd(bool _1)
	{
		_0024rAb._0024aNe(_1);
	}
}
