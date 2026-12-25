using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFormationSetup4MultiPlayer : BattleCompFormationSetupBase
{
	public BattleCompFormationSetup4MultiPlayer(IBattleCompOwner p1, List<PlayerTeamBattleFormationInfo> p2, uint p3)
		: base(p1, p2, p3)
	{
	}

	public override bool _0024WeC()
	{
		if ((!(m_owner is IBattleBase battleBase) || !_0024MMA(battleBase._0024HEC())) && m_playerInitFormations.Count < 2)
		{
			DebugUtility._0024WDb("BattleCompFormationSetup4MultiPlayer::Init fail m_playerInitFormations.Count < 2");
			return false;
		}
		return base._0024WeC();
	}

	private bool _0024MMA(BattleType p1)
	{
		if (p1 == BattleType.BattleType_SouShenBoss || (uint)(p1 - 50) <= 2u)
		{
			return true;
		}
		return false;
	}

	public override bool _0024oyC(ControllerId p1, out int p2)
	{
		p2 = 0;
		if (!_0024OyC(p1, out p2))
		{
			return false;
		}
		BattleTeamPlayer p3 = _0024lnA(p1);
		m_confirmedControllerIds.Remove(p1);
		_0024DnA(p3);
		m_controllerIdConfirmTimes.set_Item(p1, DateTime.MinValue);
		return true;
	}

	public override bool _0024OyC(ControllerId p1, out int p2)
	{
		p2 = 0;
		if (_0024lnA(p1) == null)
		{
			p2 = -33;
			return false;
		}
		if (!_0024GYC(p1))
		{
			p2 = 1069;
			return false;
		}
		if (_0024gYC())
		{
			p2 = 1071;
			return false;
		}
		return true;
	}

	public override bool _0024pyC(BattleTeamPlayer p1)
	{
		if (p1._0024VHA()._0024cYA())
		{
			return _0024tMA(p1) >= _0024ZYC();
		}
		if (p1._0024VHA()._0024CYA())
		{
			return _0024tMA(p1) >= _0024azC();
		}
		return false;
	}

	public override bool _0024PyC(BattleTeamPlayer p1)
	{
		return true;
	}

	protected override List<BattleTeamPlayer> _0024qyC()
	{
		int num = _0024nMA(m_attackPlayerTeamList);
		int num2 = _0024nMA(m_defendPlayerTeamList);
		List<BattleTeamPlayer> list = null;
		if (num > 0 || num2 > 0)
		{
			list = new List<BattleTeamPlayer>(num + num2);
			if (num > 0)
			{
				foreach (BattleTeamPlayer attackPlayerTeam in m_attackPlayerTeamList)
				{
					if (!m_confirmedControllerIds.Contains(attackPlayerTeam._0024CiA()))
					{
						list.Add(attackPlayerTeam);
					}
				}
			}
			if (num2 > 0)
			{
				foreach (BattleTeamPlayer defendPlayerTeam in m_defendPlayerTeamList)
				{
					if (!m_confirmedControllerIds.Contains(defendPlayerTeam._0024CiA()))
					{
						list.Add(defendPlayerTeam);
					}
				}
			}
		}
		return list;
	}

	protected int _0024nMA(IEnumerable<BattleTeamPlayer> p1)
	{
		int num = 0;
		foreach (BattleTeamPlayer item in p1)
		{
			if (!m_confirmedControllerIds.Contains(item._0024CiA()))
			{
				num++;
			}
		}
		return num;
	}

	protected override bool _0024QyC(BattleTeamPlayer p1)
	{
		int num = _0024tMA(p1);
		if (p1._0024VHA()._0024cYA())
		{
			if (num <= _0024ZYC())
			{
				return num >= m_compBasicCtx._0024yeC().AttackTeamFormationMin;
			}
			return false;
		}
		if (p1._0024VHA()._0024CYA())
		{
			if (num <= _0024azC())
			{
				return num >= m_compBasicCtx._0024yeC().DefendTeamFormationMin;
			}
			return false;
		}
		return true;
	}
}
