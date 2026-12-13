using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4PeakArena : BattleCompFight4PVP
{
	protected new BattleCompControllerPeakArena m_compController;

	protected uint m_firstTurnInputDelayTime;

	protected uint m_disconnectWaitingTime;

	protected bool m_isInPublicInputTimeout;

	private bool _0024Ct;

	protected Dictionary<ControllerId, uint> m_disconnectTimes = new Dictionary<ControllerId, uint>();

	private Random _0024dt;

	private IBattleCompStat _0024Dt;

	private BattleRecordPVPGradeExtraInfo _0024et;

	private int _0024Et;

	private bool _0024ft;

	private uint _0024Ft;

	private string _0024gt = "";

	private Dictionary<string, uint> _0024Gt = new Dictionary<string, uint>();

	public BattleCompFight4PeakArena(IBattleCompOwner _1, uint _1)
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
		_0024Dt = m_owner._0024XyC();
		m_compController = m_owner._0024NyC() as BattleCompControllerPeakArena;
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
		_0024dt = new Random(m_compBasicCtx._0024Lzc());
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024mOA();
		return true;
	}

	protected override void _0024huC()
	{
		base._0024huC();
		if (_0024Ct)
		{
			m_playerTeamInputDelayTime += (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000);
		}
		_0024Ct = true;
	}

	public override void _0024iqC(BattleEvent _1)
	{
		base._0024iqC(_1);
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024NOA(battleEventOnBattleTurnStart.Turn);
			}
		}
		else if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnEnd && _1 is BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd)
		{
			_0024oOA(battleEventOnBattleTurnEnd.Turn);
		}
	}

	private void _0024mOA()
	{
		BattleRecord battleRecord = m_compRecord._0024VwC();
		_0024et = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
	}

	protected override void _0024euC()
	{
		base._0024euC();
		if (m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer)
		{
			_0024qOA();
			if (battleTeamPlayer._0024PIA())
			{
				battleTeamPlayer._0024rIA(_0024MOA());
			}
			if (battleTeamPlayer._0024PIA() || battleTeamPlayer._0024NIA())
			{
				_0024POA(battleTeamPlayer._0024IIA());
			}
			m_isInPublicInputTimeout = false;
		}
	}

	private uint _0024MOA()
	{
		List<int> peakArenaRobotActionTime = ConfigDataLoader.Instance.GetPeakArenaRobotActionTime();
		if (peakArenaRobotActionTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024dt.Next(peakArenaRobotActionTime.get_Item(0), peakArenaRobotActionTime.get_Item(1)) * 1000);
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
		_0024OOA();
	}

	protected override uint _0024HuC()
	{
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000 * 2);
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

	private void _0024nOA(ControllerId _1, bool _1)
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

	private void _0024NOA(int _1)
	{
		_0024Et = _1 + 1;
		_0024ft = false;
		_0024Gt.Clear();
	}

	private void _0024oOA(int _1)
	{
		_0024pOA();
		_0024Et = 0;
		_0024ft = false;
		_0024Gt.Clear();
	}

	private void _0024OOA()
	{
		_0024pOA();
	}

	private void _0024pOA()
	{
		if (_0024Et == 0 || _0024et == null)
		{
			return;
		}
		_0024qOA();
		foreach (BattleTeamBase item in m_compActorContainer._0024hqC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				string text = battleTeamPlayer._0024IIA();
				BiPVPGradeInfo biPVPGradeInfo = _0024et._0024FEb(text);
				BiPVPRoudInfo biPVPRoudInfo = new BiPVPRoudInfo();
				biPVPGradeInfo.BiRoundInfos.Add(biPVPRoudInfo);
				biPVPRoudInfo.Round = _0024Et;
				biPVPRoudInfo.RoundTime = (int)(m_currTime - m_battleTurnStartTime) / 1000;
				uint value = 0u;
				_0024Gt.TryGetValue(text, out value);
				biPVPRoudInfo.AutoFight = value != 0;
				biPVPRoudInfo.AutoTime = (int)value / 1000;
				int num = biPVPGradeInfo._0024GEb(_0024Et);
				biPVPRoudInfo.RoundHurt = _0024QOA(text) - num;
				int num2 = biPVPGradeInfo._0024hEb(_0024Et);
				biPVPRoudInfo.RoundDamage = _0024rOA(text) - num2;
			}
		}
	}

	private void _0024POA(string _1)
	{
		_0024ft = true;
		_0024Ft = m_currTime;
		_0024gt = _1;
		if (!_0024Gt.ContainsKey(_1))
		{
			_0024Gt.set_Item(_1, 0u);
		}
	}

	private void _0024qOA()
	{
		if (_0024ft)
		{
			uint value = 0u;
			_0024Gt.TryGetValue(_0024gt, out value);
			value += m_currTime - _0024Ft;
			_0024Gt.set_Item(_0024gt, value);
			_0024ft = false;
		}
	}

	private int _0024QOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024Dt._0024xBd().TryGetValue(_1, out value))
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

	private int _0024rOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024Dt._0024xBd().TryGetValue(_1, out value))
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
