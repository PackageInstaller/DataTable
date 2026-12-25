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

	private Random _0024Mt;

	private IBattleCompStat _0024nt;

	private BattleRecordPVPGradeExtraInfo _0024Nt;

	private int _0024ot;

	private bool _0024Ot;

	private uint _0024pt;

	private string _0024Pt = "";

	private Dictionary<string, uint> _0024qt = new Dictionary<string, uint>();

	public BattleCompFight4PVPLobby(IBattleCompOwner p1, uint p2)
		: base(p1, p2)
	{
		m_firstTurnInputDelayTime = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaFirstTurnExtraTime) * 1000);
		m_disconnectWaitingTime = (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_PeakArenaDisconnectWaitingTime) * 1000);
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024nt = m_owner._0024Bed();
		m_compController = m_owner._0024RDd() as BattleCompControllerPVPLobby;
		m_compController.EventOnControllerConnectStatusUpdate += (ControllerId p1, bool p2) =>
		{
			if (p2)
			{
				m_disconnectTimes.set_Item(p1, 0u);
			}
			else
			{
				m_disconnectTimes.set_Item(p1, m_disconnectWaitingTime);
			}
		};
		_0024Mt = new Random(m_compBasicCtx._0024CEC());
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024apA();
		return true;
	}

	public override void _0024lVC(BattleEvent p1)
	{
		base._0024lVC(p1);
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (p1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024BpA(battleEventOnBattleTurnStart.Turn);
			}
		}
		else if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnEnd && p1 is BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd)
		{
			_0024cpA(battleEventOnBattleTurnEnd.Turn);
		}
	}

	private void _0024apA()
	{
		BattleRecord battleRecord = m_compRecord._0024YBd();
		_0024Nt = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
	}

	protected override void _0024hZC()
	{
		base._0024hZC();
		if (m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer)
		{
			_0024epA();
			if (battleTeamPlayer._0024bjA())
			{
				battleTeamPlayer._0024CjA(_0024ApA());
			}
			if (battleTeamPlayer._0024bjA() || battleTeamPlayer._0024zIA())
			{
				_0024DpA(battleTeamPlayer._0024uIA());
			}
			m_isInPublicInputTimeout = false;
		}
	}

	private uint _0024ApA()
	{
		List<int> peakArenaRobotActionTime = ConfigDataLoader.Instance.GetPeakArenaRobotActionTime();
		if (peakArenaRobotActionTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024Mt.Next(peakArenaRobotActionTime.get_Item(0), peakArenaRobotActionTime.get_Item(1)) * 1000);
	}

	protected override void _0024vzC(uint p1)
	{
		if (!(m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer))
		{
			return;
		}
		if (battleTeamPlayer._0024djA(p1))
		{
			EventOnTeamInputTimeOut(battleTeamPlayer);
			return;
		}
		ControllerId controllerId = m_currInTurnTeam._0024CiA();
		if (m_compController._0024oEC(controllerId) == 0)
		{
			base._0024vzC(p1);
		}
		else
		{
			if (m_playerTeamInputDuration <= m_playerTeamInputTimeout)
			{
				return;
			}
			bool flag = false;
			if (!m_compController._0024LEC(controllerId))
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
					else if (value > p1)
					{
						m_disconnectTimes.set_Item(controllerId, value - p1);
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
				base._0024vzC(p1);
				return;
			}
			m_isInPublicInputTimeout = true;
			m_compController._0024th(controllerId, p1);
		}
	}

	protected override uint _0024VzC()
	{
		ControllerId p = m_currInTurnTeam._0024CiA();
		if (!m_compController._0024LEC(p))
		{
			return m_playerTeamInputTimeout;
		}
		return base._0024VzC();
	}

	protected override void _0024HZC(BattleTeamType? p1)
	{
		base._0024HZC(p1);
		_0024CpA();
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

	private void _0024bpA(ControllerId p1, bool p2)
	{
		if (p2)
		{
			m_disconnectTimes.set_Item(p1, 0u);
		}
		else
		{
			m_disconnectTimes.set_Item(p1, m_disconnectWaitingTime);
		}
	}

	private void _0024BpA(int p1)
	{
		_0024ot = p1 + 1;
		_0024Ot = false;
		_0024qt.Clear();
	}

	private void _0024cpA(int p1)
	{
		_0024dpA();
		_0024ot = 0;
		_0024Ot = false;
		_0024qt.Clear();
	}

	private void _0024CpA()
	{
		_0024dpA();
	}

	private void _0024dpA()
	{
		if (_0024ot == 0 || _0024Nt == null)
		{
			return;
		}
		_0024epA();
		foreach (BattleTeamBase item in m_compActorContainer._0024kVC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				string text = battleTeamPlayer._0024uIA();
				BiPVPGradeInfo biPVPGradeInfo = _0024Nt._0024nfb(text);
				BiPVPRoudInfo biPVPRoudInfo = new BiPVPRoudInfo();
				biPVPGradeInfo.BiRoundInfos.Add(biPVPRoudInfo);
				biPVPRoudInfo.Round = _0024ot;
				biPVPRoudInfo.RoundTime = (int)(m_currTime - m_battleTurnStartTime) / 1000;
				uint value = 0u;
				_0024qt.TryGetValue(text, out value);
				biPVPRoudInfo.AutoFight = value != 0;
				biPVPRoudInfo.AutoTime = (int)value / 1000;
				int num = biPVPGradeInfo._0024ofb(_0024ot);
				biPVPRoudInfo.RoundHurt = _0024EpA(text) - num;
				int num2 = biPVPGradeInfo._0024Ofb(_0024ot);
				biPVPRoudInfo.RoundDamage = _0024fpA(text) - num2;
			}
		}
	}

	private void _0024DpA(string p1)
	{
		_0024Ot = true;
		_0024pt = m_currTime;
		_0024Pt = p1;
		if (!_0024qt.ContainsKey(p1))
		{
			_0024qt.set_Item(p1, 0u);
		}
	}

	private void _0024epA()
	{
		if (_0024Ot)
		{
			uint value = 0u;
			_0024qt.TryGetValue(_0024Pt, out value);
			value += m_currTime - _0024pt;
			_0024qt.set_Item(_0024Pt, value);
			_0024Ot = false;
		}
	}

	private int _0024EpA(string p1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024nt._0024bHd().TryGetValue(p1, out value))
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

	private int _0024fpA(string p1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024nt._0024bHd().TryGetValue(p1, out value))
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
