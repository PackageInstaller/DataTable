using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PVPSouShenCard(IBattleCompOwner _1, uint _1) : BattleCompFight4SouShenCard(_1, _1)
{
	private uint _0024gt;

	protected Dictionary<ControllerId, uint> m_teamInputTimeouts = new Dictionary<ControllerId, uint>();

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		return true;
	}

	public override void _0024KUC(BattleEvent _1)
	{
		base._0024KUC(_1);
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleCampStart && _1 is BattleEventOnBattleCampStart battleEventOnBattleCampStart)
		{
			_0024NOA(battleEventOnBattleCampStart.Camp);
		}
	}

	private void _0024NOA(BattleCamp _1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(_1, 0);
		if (!(m_compActorContainer._0024MUC(controllerId) is BattleTeamPlayer battleTeamPlayer))
		{
			return;
		}
		base._0024gYC();
		uint num = _0024gt;
		if (num == 0)
		{
			num = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputFireTimeout * 1000);
			if (m_compController._0024QDC(controllerId))
			{
				num += m_playerTeamInputTimeout;
			}
		}
		if (num >= m_playerTeamInputTimeout)
		{
			num += _0024JYC();
		}
		m_teamInputTimeouts.set_Item(controllerId, num);
		DebugUtility._0024qdb("[SouShen] BattleCompFight4PVPSouShenCard - OnBattleCampStart do ResetInputDuration inputTimeout:{0} IsTrusteeship:{1} controller:{2}", num, battleTeamPlayer._0024JIA(), controllerId);
	}

	public override bool _0024hYC()
	{
		if (m_state == BattleFightState.Inited)
		{
			return false;
		}
		if (m_state == BattleFightState.InCampAction)
		{
			return !_0024HzC();
		}
		return true;
	}

	public override void _0024HYC(int _1)
	{
		_0024gt = (uint)_1;
	}

	public override int _0024iYC(ControllerId _1)
	{
		if (m_currInTurnTeam == null)
		{
			DebugUtility._0024rdb("[SouShen] GetNextTeamInputTimeout controlerId:{0} m_currInTurnTeam == null", _1);
			return 0;
		}
		BattleCamp battleCamp = m_currInTurnTeam._0024NHA();
		BattleCamp battleCamp2 = BattleCamp.Attack;
		if (battleCamp == BattleCamp.Attack)
		{
			battleCamp2 = BattleCamp.Defend;
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(battleCamp2, 0);
		if (!(m_compActorContainer._0024MUC(controllerId) is BattleTeamPlayer))
		{
			return 0;
		}
		uint num = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputFireTimeout * 1000);
		if (m_compController._0024QDC(controllerId))
		{
			num += m_playerTeamInputTimeout;
		}
		return (int)num;
	}

	protected override void _0024gYC()
	{
	}

	private uint _0024oOA()
	{
		return (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.AutoActionTime * 1000);
	}

	public override void _0024CDC(uint _1)
	{
		base._0024CDC(_1);
	}

	public override DateTime _0024IYC()
	{
		ControllerId key = m_currInTurnTeam._0024oHA();
		uint value = 0u;
		m_teamInputTimeouts.TryGetValue(key, out value);
		if (value >= m_playerTeamInputTimeout)
		{
			value -= _0024JYC();
		}
		return m_compFormationSetup._0024AXC().AddMilliseconds(value);
	}

	protected override void _0024uyC(uint _1)
	{
	}

	public override bool _0024SyC(ControllerId _1, GiveUpType _1, out int _1)
	{
		_0024fQA(_1, _1);
		if (!m_compFormationSetup._0024fXC())
		{
			base._0024SyC(_1, _1, out _1);
		}
		_1 = 0;
		return true;
	}
}
