using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PVPSouShenCard(IBattleCompOwner p1, uint p2) : BattleCompFight4SouShenCard(p1, p2)
{
	private uint _0024Qt;

	protected Dictionary<ControllerId, uint> m_teamInputTimeouts = new Dictionary<ControllerId, uint>();

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		return true;
	}

	public override void _0024lVC(BattleEvent p1)
	{
		base._0024lVC(p1);
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleCampStart && p1 is BattleEventOnBattleCampStart battleEventOnBattleCampStart)
		{
			_0024FpA(battleEventOnBattleCampStart.Camp);
		}
	}

	private void _0024FpA(BattleCamp p1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024hEb(p1, 0);
		if (!(m_compActorContainer._0024nVC(controllerId) is BattleTeamPlayer battleTeamPlayer))
		{
			return;
		}
		base._0024hZC();
		uint num = _0024Qt;
		if (num == 0)
		{
			num = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputFireTimeout * 1000);
			if (m_compController._0024LEC(controllerId))
			{
				num += m_playerTeamInputTimeout;
			}
		}
		if (num >= m_playerTeamInputTimeout)
		{
			num += _0024KZC();
		}
		m_teamInputTimeouts.set_Item(controllerId, num);
		DebugUtility._0024VDb("[SouShen] BattleCompFight4PVPSouShenCard - OnBattleCampStart do ResetInputDuration inputTimeout:{0} IsTrusteeship:{1} controller:{2}", num, battleTeamPlayer._0024zIA(), controllerId);
	}

	public override bool _0024iZC()
	{
		if (m_state == BattleFightState.Inited)
		{
			return false;
		}
		if (m_state == BattleFightState.InCampAction)
		{
			return !_0024Iad();
		}
		return true;
	}

	public override void _0024IZC(int p1)
	{
		_0024Qt = (uint)p1;
	}

	public override int _0024jZC(ControllerId p1)
	{
		if (m_currInTurnTeam == null)
		{
			DebugUtility._0024WDb("[SouShen] GetNextTeamInputTimeout controlerId:{0} m_currInTurnTeam == null", p1);
			return 0;
		}
		BattleCamp battleCamp = m_currInTurnTeam._0024ciA();
		BattleCamp p2 = BattleCamp.Attack;
		if (battleCamp == BattleCamp.Attack)
		{
			p2 = BattleCamp.Defend;
		}
		ControllerId p3 = BattleTeamControllerHelper._0024hEb(p2, 0);
		if (!(m_compActorContainer._0024nVC(p3) is BattleTeamPlayer))
		{
			return 0;
		}
		uint num = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputFireTimeout * 1000);
		if (m_compController._0024LEC(p3))
		{
			num += m_playerTeamInputTimeout;
		}
		return (int)num;
	}

	protected override void _0024hZC()
	{
	}

	private uint _0024gpA()
	{
		return (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.AutoActionTime * 1000);
	}

	public override void _0024XeC(uint p1)
	{
		base._0024XeC(p1);
	}

	public override DateTime _0024JZC()
	{
		ControllerId key = m_currInTurnTeam._0024CiA();
		uint value = 0u;
		m_teamInputTimeouts.TryGetValue(key, out value);
		if (value >= m_playerTeamInputTimeout)
		{
			value -= _0024KZC();
		}
		return m_compFormationSetup._0024bYC().AddMilliseconds(value);
	}

	protected override void _0024vzC(uint p1)
	{
	}

	public override bool _0024TzC(ControllerId p1, GiveUpType p2, out int p3)
	{
		_0024yQA(p1, p2);
		if (!m_compFormationSetup._0024FYC())
		{
			base._0024TzC(p1, p2, out p3);
		}
		p3 = 0;
		return true;
	}
}
