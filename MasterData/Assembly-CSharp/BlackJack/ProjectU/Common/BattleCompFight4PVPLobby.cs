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

	private Random _0024ct;

	private IBattleCompStat _0024Ct;

	private BattleRecordPVPGradeExtraInfo _0024dt;

	private int _0024Dt;

	private bool _0024et;

	private uint _0024Et;

	private string _0024ft = "";

	private Dictionary<string, uint> _0024Ft = new Dictionary<string, uint>();

	public BattleCompFight4PVPLobby(IBattleCompOwner _1, uint _1)
		: base(_1, _1)
	{
		m_firstTurnInputDelayTime = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaFirstTurnExtraTime) * 1000);
		m_disconnectWaitingTime = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaDisconnectWaitingTime) * 1000);
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		_0024Ct = m_owner._0024ZCd();
		m_compController = m_owner._0024PCd() as BattleCompControllerPVPLobby;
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
		_0024ct = new Random(m_compBasicCtx._0024HDC());
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024iOA();
		return true;
	}

	public override void _0024KUC(BattleEvent _1)
	{
		base._0024KUC(_1);
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024JOA(battleEventOnBattleTurnStart.Turn);
			}
		}
		else if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnEnd && _1 is BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd)
		{
			_0024kOA(battleEventOnBattleTurnEnd.Turn);
		}
	}

	private void _0024iOA()
	{
		BattleRecord battleRecord = m_compRecord._0024XAd();
		_0024dt = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
	}

	protected override void _0024gYC()
	{
		base._0024gYC();
		if (m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer)
		{
			_0024mOA();
			if (battleTeamPlayer._0024LIA())
			{
				battleTeamPlayer._0024nIA(_0024IOA());
			}
			if (battleTeamPlayer._0024LIA() || battleTeamPlayer._0024JIA())
			{
				_0024LOA(battleTeamPlayer._0024EIA());
			}
			m_isInPublicInputTimeout = false;
		}
	}

	private uint _0024IOA()
	{
		List<int> peakArenaRobotActionTime = ConfigDataLoader.Instance.GetPeakArenaRobotActionTime();
		if (peakArenaRobotActionTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024ct.Next(peakArenaRobotActionTime.get_Item(0), peakArenaRobotActionTime.get_Item(1)) * 1000);
	}

	protected override void _0024uyC(uint _1)
	{
		if (!(m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer))
		{
			return;
		}
		if (battleTeamPlayer._0024NIA(_1))
		{
			EventOnTeamInputTimeOut(battleTeamPlayer);
			return;
		}
		ControllerId controllerId = m_currInTurnTeam._0024oHA();
		if (m_compController._0024tDC(controllerId) == 0)
		{
			base._0024uyC(_1);
		}
		else
		{
			if (m_playerTeamInputDuration <= m_playerTeamInputTimeout)
			{
				return;
			}
			bool flag = false;
			if (!m_compController._0024QDC(controllerId))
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
				base._0024uyC(_1);
				return;
			}
			m_isInPublicInputTimeout = true;
			m_compController._0024th(controllerId, _1);
		}
	}

	protected override uint _0024UyC()
	{
		ControllerId controllerId = m_currInTurnTeam._0024oHA();
		if (!m_compController._0024QDC(controllerId))
		{
			return m_playerTeamInputTimeout;
		}
		return base._0024UyC();
	}

	protected override void _0024GYC(BattleTeamType? _1)
	{
		base._0024GYC(_1);
		_0024KOA();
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

	private void _0024jOA(ControllerId _1, bool _1)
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

	private void _0024JOA(int _1)
	{
		_0024Dt = _1 + 1;
		_0024et = false;
		_0024Ft.Clear();
	}

	private void _0024kOA(int _1)
	{
		_0024lOA();
		_0024Dt = 0;
		_0024et = false;
		_0024Ft.Clear();
	}

	private void _0024KOA()
	{
		_0024lOA();
	}

	private void _0024lOA()
	{
		if (_0024Dt == 0 || _0024dt == null)
		{
			return;
		}
		_0024mOA();
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				string text = battleTeamPlayer._0024EIA();
				BiPVPGradeInfo biPVPGradeInfo = _0024dt._0024hEb(text);
				BiPVPRoudInfo biPVPRoudInfo = new BiPVPRoudInfo();
				biPVPGradeInfo.BiRoundInfos.Add(biPVPRoudInfo);
				biPVPRoudInfo.Round = _0024Dt;
				biPVPRoudInfo.RoundTime = (int)(m_currTime - m_battleTurnStartTime) / 1000;
				uint value = 0u;
				_0024Ft.TryGetValue(text, out value);
				biPVPRoudInfo.AutoFight = value != 0;
				biPVPRoudInfo.AutoTime = (int)value / 1000;
				int num = biPVPGradeInfo._0024iEb(_0024Dt);
				biPVPRoudInfo.RoundHurt = _0024MOA(text) - num;
				int num2 = biPVPGradeInfo._0024IEb(_0024Dt);
				biPVPRoudInfo.RoundDamage = _0024nOA(text) - num2;
			}
		}
	}

	private void _0024LOA(string _1)
	{
		_0024et = true;
		_0024Et = m_currTime;
		_0024ft = _1;
		if (!_0024Ft.ContainsKey(_1))
		{
			_0024Ft.set_Item(_1, 0u);
		}
	}

	private void _0024mOA()
	{
		if (_0024et)
		{
			uint value = 0u;
			_0024Ft.TryGetValue(_0024ft, out value);
			value += m_currTime - _0024Et;
			_0024Ft.set_Item(_0024ft, value);
			_0024et = false;
		}
	}

	private int _0024MOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024Ct._0024zgd().TryGetValue(_1, out value))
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

	private int _0024nOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024Ct._0024zgd().TryGetValue(_1, out value))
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
