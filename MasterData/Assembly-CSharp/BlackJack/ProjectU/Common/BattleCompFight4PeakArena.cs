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

	private bool _0024rt;

	protected Dictionary<ControllerId, uint> m_disconnectTimes = new Dictionary<ControllerId, uint>();

	private Random _0024Rt;

	private IBattleCompStat _0024st;

	private BattleRecordPVPGradeExtraInfo _0024St;

	private int _0024tt;

	private bool _0024Tt;

	private uint _0024ut;

	private string _0024Ut = "";

	private Dictionary<string, uint> _0024vt = new Dictionary<string, uint>();

	public BattleCompFight4PeakArena(IBattleCompOwner p1, uint p2)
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
		_0024st = m_owner._0024Bed();
		m_compController = m_owner._0024RDd() as BattleCompControllerPeakArena;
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
		_0024Rt = new Random(m_compBasicCtx._0024CEC());
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024GpA();
		return true;
	}

	protected override void _0024kZC()
	{
		base._0024kZC();
		if (_0024rt)
		{
			m_playerTeamInputDelayTime += (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000);
		}
		_0024rt = true;
	}

	public override void _0024lVC(BattleEvent p1)
	{
		base._0024lVC(p1);
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (p1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024ipA(battleEventOnBattleTurnStart.Turn);
			}
		}
		else if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnEnd && p1 is BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd)
		{
			_0024IpA(battleEventOnBattleTurnEnd.Turn);
		}
	}

	private void _0024GpA()
	{
		BattleRecord battleRecord = m_compRecord._0024YBd();
		_0024St = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
	}

	protected override void _0024hZC()
	{
		base._0024hZC();
		if (m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer)
		{
			_0024KpA();
			if (battleTeamPlayer._0024bjA())
			{
				battleTeamPlayer._0024CjA(_0024hpA());
			}
			if (battleTeamPlayer._0024bjA() || battleTeamPlayer._0024zIA())
			{
				_0024kpA(battleTeamPlayer._0024uIA());
			}
			m_isInPublicInputTimeout = false;
		}
	}

	private uint _0024hpA()
	{
		List<int> peakArenaRobotActionTime = ConfigDataLoader.Instance.GetPeakArenaRobotActionTime();
		if (peakArenaRobotActionTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024Rt.Next(peakArenaRobotActionTime.get_Item(0), peakArenaRobotActionTime.get_Item(1)) * 1000);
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
		_0024jpA();
	}

	protected override uint _0024KZC()
	{
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000 * 2);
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

	private void _0024HpA(ControllerId p1, bool p2)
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

	private void _0024ipA(int p1)
	{
		_0024tt = p1 + 1;
		_0024Tt = false;
		_0024vt.Clear();
	}

	private void _0024IpA(int p1)
	{
		_0024JpA();
		_0024tt = 0;
		_0024Tt = false;
		_0024vt.Clear();
	}

	private void _0024jpA()
	{
		_0024JpA();
	}

	private void _0024JpA()
	{
		if (_0024tt == 0 || _0024St == null)
		{
			return;
		}
		_0024KpA();
		foreach (BattleTeamBase item in m_compActorContainer._0024kVC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				string text = battleTeamPlayer._0024uIA();
				BiPVPGradeInfo biPVPGradeInfo = _0024St._0024nfb(text);
				BiPVPRoudInfo biPVPRoudInfo = new BiPVPRoudInfo();
				biPVPGradeInfo.BiRoundInfos.Add(biPVPRoudInfo);
				biPVPRoudInfo.Round = _0024tt;
				biPVPRoudInfo.RoundTime = (int)(m_currTime - m_battleTurnStartTime) / 1000;
				uint value = 0u;
				_0024vt.TryGetValue(text, out value);
				biPVPRoudInfo.AutoFight = value != 0;
				biPVPRoudInfo.AutoTime = (int)value / 1000;
				int num = biPVPGradeInfo._0024ofb(_0024tt);
				biPVPRoudInfo.RoundHurt = _0024lpA(text) - num;
				int num2 = biPVPGradeInfo._0024Ofb(_0024tt);
				biPVPRoudInfo.RoundDamage = _0024LpA(text) - num2;
			}
		}
	}

	private void _0024kpA(string p1)
	{
		_0024Tt = true;
		_0024ut = m_currTime;
		_0024Ut = p1;
		if (!_0024vt.ContainsKey(p1))
		{
			_0024vt.set_Item(p1, 0u);
		}
	}

	private void _0024KpA()
	{
		if (_0024Tt)
		{
			uint value = 0u;
			_0024vt.TryGetValue(_0024Ut, out value);
			value += m_currTime - _0024ut;
			_0024vt.set_Item(_0024Ut, value);
			_0024Tt = false;
		}
	}

	private int _0024lpA(string p1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024st._0024bHd().TryGetValue(p1, out value))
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

	private int _0024LpA(string p1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024st._0024bHd().TryGetValue(p1, out value))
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
