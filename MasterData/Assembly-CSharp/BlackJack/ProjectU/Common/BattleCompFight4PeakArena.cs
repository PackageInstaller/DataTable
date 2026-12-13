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

	private bool _0024Gt;

	protected Dictionary<ControllerId, uint> m_disconnectTimes = new Dictionary<ControllerId, uint>();

	private Random _0024ht;

	private IBattleCompStat _0024Ht;

	private BattleRecordPVPGradeExtraInfo _0024it;

	private int _0024It;

	private bool _0024jt;

	private uint _0024Jt;

	private string _0024kt = "";

	private Dictionary<string, uint> _0024Kt = new Dictionary<string, uint>();

	public BattleCompFight4PeakArena(IBattleCompOwner _1, uint _1)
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
		_0024Ht = m_owner._0024ZCd();
		m_compController = m_owner._0024PCd() as BattleCompControllerPeakArena;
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
		_0024ht = new Random(m_compBasicCtx._0024HDC());
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024OOA();
		return true;
	}

	protected override void _0024jYC()
	{
		base._0024jYC();
		if (_0024Gt)
		{
			m_playerTeamInputDelayTime += (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000);
		}
		_0024Gt = true;
	}

	public override void _0024KUC(BattleEvent _1)
	{
		base._0024KUC(_1);
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			if (_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart)
			{
				_0024qOA(battleEventOnBattleTurnStart.Turn);
			}
		}
		else if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnEnd && _1 is BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd)
		{
			_0024QOA(battleEventOnBattleTurnEnd.Turn);
		}
	}

	private void _0024OOA()
	{
		BattleRecord battleRecord = m_compRecord._0024XAd();
		_0024it = battleRecord.m_extraInfo as BattleRecordPVPGradeExtraInfo;
	}

	protected override void _0024gYC()
	{
		base._0024gYC();
		if (m_currInTurnTeam is BattleTeamPlayer battleTeamPlayer)
		{
			_0024SOA();
			if (battleTeamPlayer._0024LIA())
			{
				battleTeamPlayer._0024nIA(_0024pOA());
			}
			if (battleTeamPlayer._0024LIA() || battleTeamPlayer._0024JIA())
			{
				_0024sOA(battleTeamPlayer._0024EIA());
			}
			m_isInPublicInputTimeout = false;
		}
	}

	private uint _0024pOA()
	{
		List<int> peakArenaRobotActionTime = ConfigDataLoader.Instance.GetPeakArenaRobotActionTime();
		if (peakArenaRobotActionTime.Count < 2)
		{
			return 0u;
		}
		return (uint)(_0024ht.Next(peakArenaRobotActionTime.get_Item(0), peakArenaRobotActionTime.get_Item(1)) * 1000);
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
		_0024rOA();
	}

	protected override uint _0024JYC()
	{
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000 * 2);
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

	private void _0024POA(ControllerId _1, bool _1)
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

	private void _0024qOA(int _1)
	{
		_0024It = _1 + 1;
		_0024jt = false;
		_0024Kt.Clear();
	}

	private void _0024QOA(int _1)
	{
		_0024ROA();
		_0024It = 0;
		_0024jt = false;
		_0024Kt.Clear();
	}

	private void _0024rOA()
	{
		_0024ROA();
	}

	private void _0024ROA()
	{
		if (_0024It == 0 || _0024it == null)
		{
			return;
		}
		_0024SOA();
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				string text = battleTeamPlayer._0024EIA();
				BiPVPGradeInfo biPVPGradeInfo = _0024it._0024hEb(text);
				BiPVPRoudInfo biPVPRoudInfo = new BiPVPRoudInfo();
				biPVPGradeInfo.BiRoundInfos.Add(biPVPRoudInfo);
				biPVPRoudInfo.Round = _0024It;
				biPVPRoudInfo.RoundTime = (int)(m_currTime - m_battleTurnStartTime) / 1000;
				uint value = 0u;
				_0024Kt.TryGetValue(text, out value);
				biPVPRoudInfo.AutoFight = value != 0;
				biPVPRoudInfo.AutoTime = (int)value / 1000;
				int num = biPVPGradeInfo._0024iEb(_0024It);
				biPVPRoudInfo.RoundHurt = _0024tOA(text) - num;
				int num2 = biPVPGradeInfo._0024IEb(_0024It);
				biPVPRoudInfo.RoundDamage = _0024TOA(text) - num2;
			}
		}
	}

	private void _0024sOA(string _1)
	{
		_0024jt = true;
		_0024Jt = m_currTime;
		_0024kt = _1;
		if (!_0024Kt.ContainsKey(_1))
		{
			_0024Kt.set_Item(_1, 0u);
		}
	}

	private void _0024SOA()
	{
		if (_0024jt)
		{
			uint value = 0u;
			_0024Kt.TryGetValue(_0024kt, out value);
			value += m_currTime - _0024Jt;
			_0024Kt.set_Item(_0024kt, value);
			_0024jt = false;
		}
	}

	private int _0024tOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024Ht._0024zgd().TryGetValue(_1, out value))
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

	private int _0024TOA(string _1)
	{
		PlayerBattleStatistics value = null;
		if (!_0024Ht._0024zgd().TryGetValue(_1, out value))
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
