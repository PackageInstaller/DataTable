using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PVPLobby : BattleCompFight4PVP
{
	protected new BattleCompControllerPVPLobby m_compController;

	protected uint m_firstTurnInputDelayTime;

	protected uint m_disconnectWaitingTime;

	protected bool m_isInPublicInputTimeout;

	protected Dictionary<ControllerId, uint> m_disconnectTimes = new Dictionary<ControllerId, uint>();

	private Random _0024yS;

	private IBattleCompStat _0024YS;

	private BattleRecordPVPGradeExtraInfo _0024zS;

	private int _0024ZS;

	private bool _0024at;

	private uint _0024At;

	private string _0024bt = "";

	private Dictionary<string, uint> _0024Bt = new Dictionary<string, uint>();

	public BattleCompFight4PVPLobby(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
		m_firstTurnInputDelayTime = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaFirstTurnExtraTime) * 1000);
		m_disconnectWaitingTime = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaDisconnectWaitingTime) * 1000);
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024YS = m_owner._0024XyC();
		m_compController = m_owner._0024NyC() as BattleCompControllerPVPLobby;
		m_compController.EventOnControllerConnectStatusUpdate += (ControllerId key, bool flag) =>
		{
			if (flag)
			{
				m_disconnectTimes.set_Item(key, 0u);
			}
			else
			{
				m_disconnectTimes.set_Item(key, m_disconnectWaitingTime);
			}
		};
		_0024yS = new Random(m_compBasicCtx._0024Lzc());
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024FOA();
		return true;
	}

	public override void _0024iqC(BattleEvent _1)
	{
		base._0024iqC(_1);
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024hOA(battleEventOnBattleTurnStart.Turn);
			}
		}
		else if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnEnd && _1 is BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd)
		{
			_0024HOA(battleEventOnBattleTurnEnd.Turn);
		}
	}

	private void _0024FOA()
	{
		BattleRecord battleRecord = m_compRecord._0024VwC();
		_0024zS = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
	}

	protected override void _0024euC()
	{
		base._0024euC();
		if (m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer)
		{
			_0024JOA();
			if (battleTeamPlayer._0024PIA())
			{
				battleTeamPlayer._0024rIA(_0024gOA());
			}
			if (battleTeamPlayer._0024PIA() || battleTeamPlayer._0024NIA())
			{
				_0024jOA(battleTeamPlayer._0024IIA());
			}
			m_isInPublicInputTimeout = false;
		}
	}

	private uint _0024gOA()
	{
		List<int> peakArenaRobotActionTime = ConfigDataLoader.Instance.GetPeakArenaRobotActionTime();
		if (peakArenaRobotActionTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024yS.Next(peakArenaRobotActionTime.get_Item(0), peakArenaRobotActionTime.get_Item(1)) * 1000);
	}

	protected override void _0024sTC(uint _1)
	{
		if (!(m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer))
		{
			return;
		}
		if (battleTeamPlayer._0024RIA(_1))
		{
			EventOnTeamInputTimeOut(battleTeamPlayer);
			return;
		}
		ControllerId controllerId = m_currInTurnTeam._0024rHA();
		if (m_compController._0024xzc(controllerId) == 0)
		{
			base._0024sTC(_1);
		}
		else
		{
			if (m_playerTeamInputDuration <= m_playerTeamInputTimeout)
			{
				return;
			}
			bool flag = false;
			if (!m_compController._0024Uzc(controllerId))
			{
				uint value;
				if (!m_isInPublicInputTimeout)
				{
					flag = true;
				}
				else if (m_disconnectTimes.TryGetValue(controllerId, out value))
				{
					if (value == 0)
					{
						flag = true;
					}
					else if (value > _1)
					{
						m_disconnectTimes.set_Item(controllerId, value - _1);
					}
					else
					{
						m_disconnectTimes.set_Item(controllerId, 0u);
						flag = true;
					}
				}
			}
			if (flag)
			{
				base._0024sTC(_1);
				return;
			}
			m_isInPublicInputTimeout = true;
			m_compController._0024Sh(controllerId, _1);
		}
	}

	protected override uint _0024STC()
	{
		ControllerId controllerId = m_currInTurnTeam._0024rHA();
		if (!m_compController._0024Uzc(controllerId))
		{
			return m_playerTeamInputTimeout;
		}
		return base._0024STC();
	}

	protected override void _0024EuC(BattleTeamType? _1)
	{
		base._0024EuC(_1);
		_0024iOA();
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

	private void _0024GOA(ControllerId _1, bool _1)
	{
		if (_1)
		{
			m_disconnectTimes.set_Item(_1, 0u);
		}
		else
		{
			m_disconnectTimes.set_Item(_1, m_disconnectWaitingTime);
		}
	}

	private void _0024hOA(int _1)
	{
		_0024ZS = _1 + 1;
		_0024at = false;
		_0024Bt.Clear();
	}

	private void _0024HOA(int _1)
	{
		_0024IOA();
		_0024ZS = 0;
		_0024at = false;
		_0024Bt.Clear();
	}

	private void _0024iOA()
	{
		_0024IOA();
	}

	private void _0024IOA()
	{
		if (_0024ZS == 0 || _0024zS == null)
		{
			return;
		}
		_0024JOA();
		foreach (BattleTeamBase item in m_compActorContainer._0024hqC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				string text = battleTeamPlayer._0024IIA();
				BiPVPGradeInfo biPVPGradeInfo = _0024zS._0024FEb(text);
				BiPVPRoudInfo biPVPRoudInfo = new BiPVPRoudInfo();
				biPVPGradeInfo.BiRoundInfos.Add(biPVPRoudInfo);
				biPVPRoudInfo.Round = _0024ZS;
				biPVPRoudInfo.RoundTime = (int)(m_currTime - m_battleTurnStartTime) / 1000;
				uint value = 0u;
				_0024Bt.TryGetValue(text, out value);
				biPVPRoudInfo.AutoFight = value != 0;
				biPVPRoudInfo.AutoTime = (int)value / 1000;
				int num = biPVPGradeInfo._0024GEb(_0024ZS);
				biPVPRoudInfo.RoundHurt = _0024kOA(text) - num;
				int num2 = biPVPGradeInfo._0024hEb(_0024ZS);
				biPVPRoudInfo.RoundDamage = _0024KOA(text) - num2;
			}
		}
	}

	private void _0024jOA(string _1)
	{
		_0024at = true;
		_0024At = m_currTime;
		_0024bt = _1;
		if (!_0024Bt.ContainsKey(_1))
		{
			_0024Bt.set_Item(_1, 0u);
		}
	}

	private void _0024JOA()
	{
		if (_0024at)
		{
			uint value = 0u;
			_0024Bt.TryGetValue(_0024bt, out value);
			value += m_currTime - _0024At;
			_0024Bt.set_Item(_0024bt, value);
			_0024at = false;
		}
	}

	private int _0024kOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024YS._0024xBd().TryGetValue(_1, out value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			num += chacterBattleStatisticsInfo.BeDamaged;
		}
		return num;
	}

	private int _0024KOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024YS._0024xBd().TryGetValue(_1, out value))
		{
			return 0;
		}
		int num = 0;
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in value.ChacterBattleStatisticsInfos)
		{
			num += chacterBattleStatisticsInfo.Damage;
		}
		return num;
	}
}
