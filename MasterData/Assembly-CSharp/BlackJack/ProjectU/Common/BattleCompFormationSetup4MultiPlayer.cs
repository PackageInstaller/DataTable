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

	public override bool _0024Fzc()
	{
		if ((!(m_owner is IBattleBase battleBase) || !_0024smA(battleBase._0024Qzc())) && m_playerInitFormations.Count < 2)
		{
			DebugUtility._0024Pdb("BattleCompFormationSetup4MultiPlayer::Init fail m_playerInitFormations.Count < 2");
			return false;
		}
		return base._0024Fzc();
	}

	private bool _0024smA(BattleType _1)
	{
		if (_1 == BattleType.BattleType_SouShenBoss || (uint)(_1 - 50) <= 2u)
		{
			return true;
		}
		return false;
	}

	public override bool _0024lSC(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (!_0024LSC(_1, out _1))
		{
			return false;
		}
		BattleTeamPlayer battleTeamPlayer = _0024QMA(_1);
		m_confirmedControllerIds.Remove(_1);
		_0024jMA(battleTeamPlayer);
		m_controllerIdConfirmTimes.set_Item(_1, DateTime.MinValue);
		return true;
	}

	public override bool _0024LSC(ControllerId _1, out int _1)
	{
		_1 = 0;
		if (_0024QMA(_1) == null)
		{
			_1 = -33;
			return false;
		}
		if (!_0024DtC(_1))
		{
			_1 = 1069;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1071;
			return false;
		}
		return true;
	}

	public override bool _0024mSC(BattleTeamPlayer _1)
	{
		if (_1._0024kHA()._0024GyA())
		{
			return _0024YmA(_1) >= _0024WtC();
		}
		if (_1._0024kHA()._0024hyA())
		{
			return _0024YmA(_1) >= _0024xtC();
		}
		return false;
	}

	public override bool _0024MSC(BattleTeamPlayer _1)
	{
		return true;
	}

	protected override List<BattleTeamPlayer> _0024nSC()
	{
		int num = _0024SmA(m_attackPlayerTeamList);
		int num2 = _0024SmA(m_defendPlayerTeamList);
		List<BattleTeamPlayer> list = null;
		if (num > 0 || num2 > 0)
		{
			list = new List<BattleTeamPlayer>(num + num2);
			if (num > 0)
			{
				foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
				{
					if (!m_confirmedControllerIds.Contains(attackPlayerTeam._0024rHA()))
					{
						list.Add(attackPlayerTeam);
					}
				}
			}
			if (num2 > 0)
			{
				foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
				{
					if (!m_confirmedControllerIds.Contains(defendPlayerTeam._0024rHA()))
					{
						list.Add(defendPlayerTeam);
					}
				}
			}
		}
		return list;
	}

	protected int _0024SmA(IEnumerable<BattleTeamPlayer> _1)
	{
		int num = 0;
		foreach (BattleTeamPlayer item in _1)
		{
			if (!m_confirmedControllerIds.Contains(item._0024rHA()))
			{
				num++;
			}
		}
		return num;
	}

	protected override bool _0024NSC(BattleTeamPlayer _1)
	{
		int num = _0024YmA(_1);
		if (_1._0024kHA()._0024GyA())
		{
			if (num <= _0024WtC())
			{
				return num >= m_compBasicCtx._0024hzc().AttackTeamFormationMin;
			}
			return false;
		}
		if (_1._0024kHA()._0024hyA())
		{
			if (num <= _0024xtC())
			{
				return num >= m_compBasicCtx._0024hzc().DefendTeamFormationMin;
			}
			return false;
		}
		return true;
	}
}
