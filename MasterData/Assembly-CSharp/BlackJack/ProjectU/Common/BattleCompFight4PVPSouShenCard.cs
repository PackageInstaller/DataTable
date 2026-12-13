using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PVPSouShenCard(IBattleCompOwner _1, uint _1) : BattleCompFight4SouShenCard(_1, _1)
{
	private uint _0024ct;

	protected Dictionary<ControllerId, uint> m_teamInputTimeouts = new Dictionary<ControllerId, uint>();

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		return true;
	}

	public override void _0024iqC(BattleEvent _1)
	{
		base._0024iqC(_1);
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleCampStart && _1 is BattleEventOnBattleCampStart battleEventOnBattleCampStart)
		{
			_0024lOA(battleEventOnBattleCampStart.Camp);
		}
	}

	private void _0024lOA(BattleCamp _1)
	{
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(_1, 0);
		if (!(m_compActorContainer._0024kqC(controllerId) is BattleTeamPlayer battleTeamPlayer))
		{
			return;
		}
		base._0024euC();
		uint num = _0024ct;
		if (num == 0)
		{
			num = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputFireTimeout * 1000);
			if (m_compController._0024Uzc(controllerId))
			{
				num += m_playerTeamInputTimeout;
			}
		}
		if (num >= m_playerTeamInputTimeout)
		{
			num += _0024HuC();
		}
		m_teamInputTimeouts.set_Item(controllerId, num);
		DebugUtility._0024Odb("[SouShen] BattleCompFight4PVPSouShenCard - OnBattleCampStart do ResetInputDuration inputTimeout:{0} IsTrusteeship:{1} controller:{2}", num, battleTeamPlayer._0024NIA(), controllerId);
	}

	public override bool _0024fuC()
	{
		if (m_state == BattleFightState.Inited)
		{
			return false;
		}
		if (m_state == BattleFightState.InCampAction)
		{
			return !_0024FUC();
		}
		return true;
	}

	public override void _0024FuC(int _1)
	{
		_0024ct = (uint)_1;
	}

	public override int _0024guC(ControllerId _1)
	{
		if (m_currInTurnTeam == null)
		{
			DebugUtility._0024Pdb("[SouShen] GetNextTeamInputTimeout controlerId:{0} m_currInTurnTeam == null", _1);
			return 0;
		}
		BattleCamp battleCamp = m_currInTurnTeam._0024QHA();
		BattleCamp battleCamp2 = BattleCamp.Attack;
		if (battleCamp == BattleCamp.Attack)
		{
			battleCamp2 = BattleCamp.Defend;
		}
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(battleCamp2, 0);
		if (!(m_compActorContainer._0024kqC(controllerId) is BattleTeamPlayer))
		{
			return 0;
		}
		uint num = (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.TeamInputFireTimeout * 1000);
		if (m_compController._0024Uzc(controllerId))
		{
			num += m_playerTeamInputTimeout;
		}
		return (int)num;
	}

	protected override void _0024euC()
	{
	}

	private uint _0024LOA()
	{
		return (uint)(ConfigDataSouShenPVPConstInfo.ConstValue.AutoActionTime * 1000);
	}

	public override void _0024Gzc(uint _1)
	{
		base._0024Gzc(_1);
	}

	public override DateTime _0024GuC()
	{
		ControllerId key = m_currInTurnTeam._0024rHA();
		uint value = 0u;
		m_teamInputTimeouts.TryGetValue(key, out value);
		if (value >= m_playerTeamInputTimeout)
		{
			value -= _0024HuC();
		}
		return m_compFormationSetup._0024ySC().AddMilliseconds(value);
	}

	protected override void _0024sTC(uint _1)
	{
	}

	public override bool _0024QTC(ControllerId _1, GiveUpType _1, out int _1)
	{
		_0024CQA(_1, _1);
		if (!m_compFormationSetup._0024CtC())
		{
			base._0024QTC(_1, _1, out _1);
		}
		_1 = 0;
		return true;
	}
}
