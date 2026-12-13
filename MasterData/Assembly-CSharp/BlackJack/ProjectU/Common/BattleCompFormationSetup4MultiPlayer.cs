using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4MultiPlayer : BattleCompFormationSetupBase
{
	public BattleCompFormationSetup4MultiPlayer(IBattleCompOwner _1, List<PlayerTeamBattleFormationInfo> _1, uint _1)
		: base(_1, _1, _1)
	{
	}

	public override bool _0024BDC()
	{
		if ((!(m_owner is IBattleBase battleBase) || !_0024WmA(battleBase._0024MDC())) && m_playerInitFormations.Count < 2)
		{
			DebugUtility._0024rdb("BattleCompFormationSetup4MultiPlayer::Init fail m_playerInitFormations.Count < 2");
			return false;
		}
		return base._0024BDC();
	}

	private bool _0024WmA(BattleType _1)
	{
		if (_1 == BattleType.BattleType_SouShenBoss || (uint)(_1 - 50) <= 2u)
		{
			return true;
		}
		return false;
	}

	public override bool _0024NxC(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (!_0024oxC(_1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024vMA(_1);
		m_confirmedControllerIds.Remove(_1);
		_0024NMA(battleTeamPlayer);
		m_controllerIdConfirmTimes.set_Item(_1, DateTime.MinValue);
		return true;
	}

	public override bool _0024oxC(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (_0024vMA(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024gXC(_1))
		{
			_1 = 1069;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1071;
			return false;
		}
		return true;
	}

	public override bool _0024OxC(BattleTeamPlayer _1)
	{
		if (_1._0024hHA()._0024iyA())
		{
			return _0024dMA(_1) >= _0024zXC();
		}
		if (_1._0024hHA()._0024IyA())
		{
			return _0024dMA(_1) >= _0024ZXC();
		}
		return false;
	}

	public override bool _0024pxC(BattleTeamPlayer _1)
	{
		return true;
	}

	protected override List<BattleTeamPlayer> _0024PxC()
	{
		int num = _0024xmA(m_attackPlayerTeamList);
		int num2 = _0024xmA(m_defendPlayerTeamList);
		List<BattleTeamPlayer> list = null;
		if (num > 0 || num2 > 0)
		{
			list = new List<BattleTeamPlayer>(num + num2);
			if (num > 0)
			{
				foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
				{
					if (!m_confirmedControllerIds.Contains(attackPlayerTeam._0024oHA()))
					{
						list.Add(attackPlayerTeam);
					}
				}
			}
			if (num2 > 0)
			{
				foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
				{
					if (!m_confirmedControllerIds.Contains(defendPlayerTeam._0024oHA()))
					{
						list.Add(defendPlayerTeam);
					}
				}
			}
		}
		return list;
	}

	protected int _0024xmA(IEnumerable<BattleTeamPlayer> _1)
	{
		int num = 0;
		foreach (BattleTeamPlayer item in _1)
		{
			if (!m_confirmedControllerIds.Contains(item._0024oHA()))
			{
				num++;
			}
		}
		return num;
	}

	protected override bool _0024qxC(BattleTeamPlayer _1)
	{
		int num = _0024dMA(_1);
		if (_1._0024hHA()._0024iyA())
		{
			if (num <= _0024zXC())
			{
				return num >= m_compBasicCtx._0024dDC().AttackTeamFormationMin;
			}
			return false;
		}
		if (_1._0024hHA()._0024IyA())
		{
			if (num <= _0024ZXC())
			{
				return num >= m_compBasicCtx._0024dDC().DefendTeamFormationMin;
			}
			return false;
		}
		return true;
	}
}
