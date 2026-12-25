using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompReferee(IBattleCompOwner p1) : BattleCompBase(p1), IBattleCompReferee, IBattleCompBase, IBattleEventProcessor
{
	protected bool m_isReachTurnMax;

	[CompilerGenerated]
	private Action<BattleCamp, bool> _0024pu;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024Pu;

	[CompilerGenerated]
	private Action<ControllerId, GiveUpType> _0024qu;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompRecord m_compRecord;

	private IBattleCompFormationSetupBase _0024Qu;

	protected BattleCompFightBase m_compFight;

	protected BattleTeamType? m_winTeamType;

	private readonly HashSet<ControllerId> _0024ru = new HashSet<ControllerId>();

	private bool _0024Ru;

	private bool _0024su;

	protected readonly List<BattleWinCondGroup> m_attackWinCondGroups = new List<BattleWinCondGroup>();

	private readonly List<BattleWinConditionState> _0024Su = new List<BattleWinConditionState>();

	protected readonly List<BattleWinCondGroup> m_defendWinCondGroups = new List<BattleWinCondGroup>();

	private readonly List<BattleWinConditionState> _0024tu = new List<BattleWinConditionState>();

	private string _0024Tu;

	private string _0024uu;

	protected DateTime m_maxBattleEndTime = DateTime.MaxValue;

	private Func<BattleActorChar, bool> _0024Uu = (BattleActorChar battleActorChar) =>
	{
		if (battleActorChar == null)
		{
			return false;
		}
		return battleActorChar._0024vgC() == BattleActorSourceType.Init || battleActorChar._0024vgC() == BattleActorSourceType.Formation;
	};

	public event Action<BattleCamp, bool> EventOnBattleCampGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<BattleCamp, bool> action = _0024pu;
			Action<BattleCamp, bool> action2;
			do
			{
				action2 = action;
				Action<BattleCamp, bool> value2 = (Action<BattleCamp, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleCamp, bool> action = _0024pu;
			Action<BattleCamp, bool> action2;
			do
			{
				action2 = action;
				Action<BattleCamp, bool> value2 = (Action<BattleCamp, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnControllerGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024Pu;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024Pu;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Pu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, GiveUpType> EventOnRaiseControllerGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, GiveUpType> action = _0024qu;
			Action<ControllerId, GiveUpType> action2;
			do
			{
				action2 = action;
				Action<ControllerId, GiveUpType> value2 = (Action<ControllerId, GiveUpType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024qu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, GiveUpType> action = _0024qu;
			Action<ControllerId, GiveUpType> action2;
			do
			{
				action2 = action;
				Action<ControllerId, GiveUpType> value2 = (Action<ControllerId, GiveUpType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024qu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024tDd();
		_0024Qu = m_owner._0024TDd();
		m_compRecord = m_owner._0024xDd();
		m_compFight = m_owner._0024VDd() as BattleCompFightBase;
		_0024gRA(BattleCamp.Attack, _0024lbd());
		_0024gRA(BattleCamp.Defend, _0024Lbd());
		_0024Tu = ConfigDataUtils._0024Shb(m_compBasicCtx._0024yeC().AttackWinDescStrKey);
		_0024uu = ConfigDataUtils._0024Shb(m_compBasicCtx._0024yeC().DefendLoseDescStrKey);
		_0024FRA();
		return true;
	}

	private void _0024FRA()
	{
	}

	public override void _0024XeC(uint p1)
	{
	}

	private void _0024gRA(BattleCamp p1, IEnumerable<ConfigDataWinCondAndGroupInfo> p2)
	{
		List<BattleWinCondGroup> list;
		List<BattleWinConditionState> list2;
		switch (p1)
		{
		case BattleCamp.Attack:
			list = m_attackWinCondGroups;
			list2 = _0024Su;
			break;
		case BattleCamp.Defend:
			list = m_defendWinCondGroups;
			list2 = _0024tu;
			break;
		default:
			return;
		}
		list.Clear();
		list2.Clear();
		Dictionary<int, BattleWinConditionState> dictionary = new Dictionary<int, BattleWinConditionState>();
		foreach (ConfigDataWinCondAndGroupInfo item in p2)
		{
			BattleWinCondGroup battleWinCondGroup = new BattleWinCondGroup();
			foreach (ConfigDataBattleWinConditionInfo winConditionInfo in item.WinConditionInfoList)
			{
				if (!dictionary.TryGetValue(winConditionInfo.ID, out var value))
				{
					value = new BattleWinConditionState(winConditionInfo);
					list2.Add(value);
					dictionary.Add(winConditionInfo.ID, value);
				}
				battleWinCondGroup._0024AsA(value);
			}
			list.Add(battleWinCondGroup);
		}
	}

	protected virtual IEnumerable<ConfigDataWinCondAndGroupInfo> _0024lbd()
	{
		return m_compBasicCtx._0024yeC().AttackWinCondGroups;
	}

	protected virtual IEnumerable<ConfigDataWinCondAndGroupInfo> _0024Lbd()
	{
		return m_compBasicCtx._0024yeC().DefendWinCondGroups;
	}

	public bool _0024mbd()
	{
		return m_winTeamType.HasValue;
	}

	public BattleTeamType? _0024Mbd()
	{
		return m_winTeamType;
	}

	public void _0024nbd(BattleTeamType p1)
	{
		if (p1 != BattleTeamType.Invalid && p1 != BattleTeamType.Env)
		{
			m_winTeamType = p1;
		}
	}

	public void _0024Nbd(bool p1)
	{
		if (p1)
		{
			m_winTeamType = BattleTeamType.TeamA;
		}
		else
		{
			m_winTeamType = BattleTeamType.TeamB;
		}
	}

	public void _0024obd(ControllerId p1, GiveUpType p2, bool p3)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024IEb(p1);
		if (battleCamp == BattleCamp.Attack && _0024KRA())
		{
			m_winTeamType = BattleTeamType.TeamA;
			m_compRecord._0024YBd().m_winTeam = m_winTeamType;
			m_compFight._0024YQA(p1, p2);
			_0024ru.Add(p1);
			_0024iRA(ControllerIdHelper._0024IEb(p1));
			return;
		}
		if (p2 == GiveUpType.MaxTurn || p2 == GiveUpType.MaxBattleTime)
		{
			m_winTeamType = BattleCampHelper._0024GEb(battleCamp);
			m_compRecord._0024YBd().m_winTeam = m_winTeamType;
			m_compRecord._0024YBd().m_isAllAlive = true;
			return;
		}
		_0024ru.Add(p1);
		_0024iRA(ControllerIdHelper._0024IEb(p1));
		if (_0024Pbd(battleCamp))
		{
			m_winTeamType = BattleCampHelper._0024GEb(battleCamp);
			_0024hRA(battleCamp, p3);
			m_compRecord._0024YBd().m_winTeam = m_winTeamType;
			m_compRecord._0024YBd().m_isGiveUp = true;
			m_compRecord._0024YBd().m_battleCampOfGiveUp = battleCamp;
		}
		if (p3)
		{
			m_compRecord._0024YBd().m_battleState = 4;
		}
		_0024GRA(p1, p3);
	}

	private void _0024GRA(ControllerId p1, bool p2)
	{
		if (_0024Pu != null)
		{
			_0024Pu(p1, p2);
		}
	}

	private void _0024hRA(BattleCamp p1, bool p2)
	{
		if (_0024pu != null)
		{
			_0024pu(p1, p2);
		}
	}

	protected void _0024HRA(ControllerId p1, GiveUpType p2)
	{
		if (_0024qu != null)
		{
			_0024qu(p1, p2);
		}
	}

	public bool _0024Obd(ControllerId p1)
	{
		return _0024ru.Contains(p1);
	}

	public bool _0024pbd()
	{
		if (!_0024Ru)
		{
			return _0024su;
		}
		return true;
	}

	public bool _0024Pbd(BattleCamp p1)
	{
		return p1 switch
		{
			BattleCamp.Attack => _0024Ru, 
			BattleCamp.Defend => _0024su, 
			_ => false, 
		};
	}

	private void _0024iRA(BattleCamp p1)
	{
		IEnumerable<ControllerId> enumerable = _0024Qu._0024BYC(p1);
		if (!enumerable.Any())
		{
			return;
		}
		foreach (ControllerId item in enumerable)
		{
			if (!_0024ru.Contains(item))
			{
				return;
			}
		}
		switch (p1)
		{
		case BattleCamp.Attack:
			_0024Ru = true;
			break;
		case BattleCamp.Defend:
			_0024su = true;
			break;
		}
	}

	public bool _0024qbd()
	{
		return _0024mbd();
	}

	public void _0024lVC(BattleEvent p1)
	{
		if (_0024mbd())
		{
			return;
		}
		foreach (BattleWinConditionState item in _0024Su)
		{
			_0024IRA(item, p1);
		}
		foreach (BattleWinConditionState item2 in _0024tu)
		{
			_0024IRA(item2, p1);
		}
		_0024kbd(p1);
	}

	public virtual string _0024Qbd()
	{
		return _0024Tu;
	}

	public virtual List<ConfigDataBattleWinConditionInfo> _0024rbd()
	{
		List<ConfigDataBattleWinConditionInfo> infos = new List<ConfigDataBattleWinConditionInfo>();
		_0024Su.ForEach((BattleWinConditionState p1) =>
		{
			infos.Add(p1.m_confInfo);
		});
		return infos;
	}

	public virtual string _0024Rbd()
	{
		return _0024uu;
	}

	public virtual List<ConfigDataBattleWinConditionInfo> _0024sbd()
	{
		List<ConfigDataBattleWinConditionInfo> infos = new List<ConfigDataBattleWinConditionInfo>();
		_0024tu.ForEach((BattleWinConditionState p1) =>
		{
			infos.Add(p1.m_confInfo);
		});
		return infos;
	}

	public void _0024Sbd(BattleCamp p1, ConfigDataWinCondAndDesc p2)
	{
		_0024gRA(p1, p2.WinCondGroups);
		switch (p1)
		{
		case BattleCamp.Attack:
			_0024Tu = ConfigDataUtils._0024Shb(p2.WinDescStrKey);
			break;
		case BattleCamp.Defend:
			_0024uu = ConfigDataUtils._0024Shb(p2.WinDescStrKey);
			break;
		}
	}

	public virtual int _0024Kbd()
	{
		return m_compBasicCtx._0024yeC().TurnMax;
	}

	private void _0024IRA(BattleWinConditionState p1, BattleEvent p2)
	{
		if (p1.m_isMatch && !_0024wRA(p1))
		{
			return;
		}
		switch (p2._0024bzA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnEnd:
		{
			int turn = (p2 as BattleEventOnBattleTurnEnd).Turn;
			if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_Turn)
			{
				_0024lRA(p1, turn);
			}
			if (turn + 1 >= _0024Kbd())
			{
				m_isReachTurnMax = true;
			}
			break;
		}
		case BattleEventType.BattleEventType_OnBattleCampStart:
		case BattleEventType.BattleEventType_OnActorActionEnd:
		case BattleEventType.BattleEventType_SceneActionEnd:
			if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024ORA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024QRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024pRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024rRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_SceneActionCompleteTime)
			{
				_0024URA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CharFlagCountGreaterEqual)
			{
				_0024vRA(p1, p2: true);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CharFlagCountLessEqual)
			{
				_0024vRA(p1, p2: false);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorFlagCountGreaterEqual)
			{
				_0024VRA(p1, p2: true);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorFlagCountLessEqual)
			{
				_0024VRA(p1, p2: false);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024PRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024qRA(p1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
		case BattleEventType.BattleEventType_OnActorOnHeal:
			if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpLessPercent)
			{
				_0024LRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpGreaterPercent)
			{
				_0024mRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpGreaterEqualPercent)
			{
				_0024MRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_RelicActorDamageGreaterEqual)
			{
				_0024nRA(p1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_KillActor)
			{
				BattleEventOnActorDie obj = p2 as BattleEventOnActorDie;
				int p3 = obj.DeadActor._0024wgC();
				int p4 = obj.AttackActor._0024wgC();
				_0024NRA(p1, p3, p4);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorDead)
			{
				int p5 = (p2 as BattleEventOnActorDie).DeadActor._0024wgC();
				_0024oRA(p1, p5);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024ORA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024QRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024pRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024rRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountGreaterEqual)
			{
				_0024uRA(p1, p2: true);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountLessEqual)
			{
				_0024uRA(p1, p2: false);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorDeadCountGreaterEqual)
			{
				_0024RRA(p1, p2: true);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorDeadCountLessEqual)
			{
				_0024RRA(p1, p2: false);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual)
			{
				_0024sRA(p1, p2: true);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual)
			{
				_0024sRA(p1, p2: false);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_MonsterRefinerDead)
			{
				BattleActorChar deadActor = (p2 as BattleEventOnActorDie).DeadActor;
				_0024xRA(p1, deadActor);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_SceneActionCompleteTime)
			{
				_0024URA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024PRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024qRA(p1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024ORA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024QRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024pRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024rRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual)
			{
				_0024sRA(p1, p2: true);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual)
			{
				_0024sRA(p1, p2: false);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024PRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024qRA(p1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorMove:
			if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorReachZone)
			{
				_0024SRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorReachZone)
			{
				_0024tRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorReachActor)
			{
				_0024TRA(p1);
			}
			else if (p1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorAllInZone)
			{
				_0024WRA(p1);
			}
			break;
		}
	}

	private void _0024jRA(IEnumerable<BattleWinConditionState> p1)
	{
		foreach (BattleWinConditionState item in p1)
		{
			if (_0024wRA(item))
			{
				switch (item.m_confInfo.WinConditionType)
				{
				case BattleWinConditionType.BattleWinConditionType_TeamActorReachZone:
					_0024SRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual:
					_0024ORA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual:
					_0024pRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpGreaterPercent:
					_0024mRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpGreaterEqualPercent:
					_0024MRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpLessPercent:
					_0024LRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorReachZone:
					_0024tRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorReachActor:
					_0024TRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountGreaterEqual:
					_0024uRA(item, p2: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountLessEqual:
					_0024uRA(item, p2: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual:
					_0024QRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual:
					_0024rRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorDeadCountGreaterEqual:
					_0024RRA(item, p2: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorDeadCountLessEqual:
					_0024RRA(item, p2: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual:
					_0024sRA(item, p2: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual:
					_0024sRA(item, p2: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorAllInZone:
					_0024WRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual:
					_0024PRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual:
					_0024qRA(item);
					break;
				}
			}
		}
	}

	protected virtual void _0024kbd(BattleEvent p1)
	{
		bool flag = false;
		bool flag2 = false;
		if (_0024JRA())
		{
			m_winTeamType = BattleTeamType.TeamA;
			flag = true;
		}
		if (_0024kRA() || (m_isReachTurnMax && !flag))
		{
			if (_0024KRA())
			{
				m_winTeamType = BattleTeamType.TeamA;
				flag = true;
			}
			else
			{
				m_winTeamType = BattleTeamType.TeamB;
				flag2 = true;
			}
		}
		if (flag & flag2)
		{
			m_winTeamType = _0024tbd();
		}
		if (m_winTeamType.HasValue)
		{
			m_compRecord._0024YBd().m_winTeam = m_winTeamType;
		}
	}

	private bool _0024JRA()
	{
		foreach (BattleWinCondGroup attackWinCondGroup in m_attackWinCondGroups)
		{
			if (attackWinCondGroup._0024BsA())
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024kRA()
	{
		foreach (BattleWinCondGroup defendWinCondGroup in m_defendWinCondGroups)
		{
			if (defendWinCondGroup._0024bsA())
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024KRA()
	{
		foreach (BattleWinCondGroup attackWinCondGroup in m_attackWinCondGroups)
		{
			if (attackWinCondGroup._0024csA())
			{
				return true;
			}
		}
		return false;
	}

	protected virtual BattleTeamType _0024tbd()
	{
		return BattleTeamType.TeamC;
	}

	private void _0024lRA(BattleWinConditionState p1, int p2)
	{
		if (p1.m_confInfo.Param1 == p2)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024LRA(BattleWinConditionState p1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p1.m_confInfo.Param1);
		if (battleActorBase != null)
		{
			int param = p1.m_confInfo.Param2;
			if (battleActorBase.GetHpPercent() < param)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024mRA(BattleWinConditionState p1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p1.m_confInfo.Param1);
		if (battleActorBase != null)
		{
			int param = p1.m_confInfo.Param2;
			if (battleActorBase.GetHpPercent() > param)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024MRA(BattleWinConditionState p1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p1.m_confInfo.Param1);
		if (battleActorBase != null)
		{
			int param = p1.m_confInfo.Param2;
			if (battleActorBase.GetHpPercent() >= param)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024nRA(BattleWinConditionState p1)
	{
		if (m_owner is Battle4Relic battle4Relic)
		{
			int param = p1.m_confInfo.Param1;
			battle4Relic._0024dGd(out var p2, out var _);
			if (p2 >= param)
			{
				p1.m_isMatch = true;
			}
		}
	}

	private void _0024NRA(BattleWinConditionState p1, int p2, int p3)
	{
		if (p1.m_confInfo.Param1 == p2 && p1.m_confInfo.Param2 == p3)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024oRA(BattleWinConditionState p1, int p2)
	{
		if (p1.m_confInfo.Param1 == p2)
		{
			p1.m_isMatch = true;
		}
	}

	private void _0024ORA(BattleWinConditionState p1)
	{
		if (!m_owner._0024XDd().HasAction)
		{
			bool p2 = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
			if (m_compActorContainer._0024WVC((BattleTeamType)p1.m_confInfo.Param1, p2) >= p1.m_confInfo.Param2)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024pRA(BattleWinConditionState p1)
	{
		if (!m_owner._0024XDd().HasAction)
		{
			bool p2 = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
			if (m_compActorContainer._0024WVC((BattleTeamType)p1.m_confInfo.Param1, p2) <= p1.m_confInfo.Param2)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024PRA(BattleWinConditionState p1)
	{
		if (m_owner._0024XDd().HasAction)
		{
			return;
		}
		bool p2 = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
		List<int> list = new List<int>();
		foreach (GridPosition item in p1.m_confInfo.Param3)
		{
			if (item.X > 0)
			{
				list.Add(item.X);
			}
			if (item.Y > 0)
			{
				list.Add(item.Y);
			}
		}
		if (m_compActorContainer._0024xVC((BattleTeamType)p1.m_confInfo.Param1, list, p2) >= p1.m_confInfo.Param2)
		{
			p1.m_isMatch = true;
		}
		else
		{
			p1.m_isMatch = false;
		}
	}

	private void _0024qRA(BattleWinConditionState p1)
	{
		if (m_owner._0024XDd().HasAction)
		{
			return;
		}
		bool p2 = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
		List<int> list = new List<int>();
		foreach (GridPosition item in p1.m_confInfo.Param3)
		{
			if (item.X > 0)
			{
				list.Add(item.X);
			}
			if (item.Y > 0)
			{
				list.Add(item.Y);
			}
		}
		if (m_compActorContainer._0024xVC((BattleTeamType)p1.m_confInfo.Param1, list, p2) <= p1.m_confInfo.Param2)
		{
			p1.m_isMatch = true;
		}
		else
		{
			p1.m_isMatch = false;
		}
	}

	private void _0024QRA(BattleWinConditionState p1)
	{
		if (!m_owner._0024XDd().HasAction)
		{
			if (m_compActorContainer._0024yVC(p1.m_confInfo.Param1) >= p1.m_confInfo.Param2)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024rRA(BattleWinConditionState p1)
	{
		if (!m_owner._0024XDd().HasAction)
		{
			if (m_compActorContainer._0024yVC(p1.m_confInfo.Param1) <= p1.m_confInfo.Param2)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024RRA(BattleWinConditionState p1, bool p2)
	{
		BattleCamp param = (BattleCamp)p1.m_confInfo.Param1;
		bool p3 = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_owner._0024Bed()._0024Thd(param, p3);
		p1.m_isMatch = (p2 ? (num >= p1.m_confInfo.Param2) : (num <= p1.m_confInfo.Param2));
	}

	private void _0024sRA(BattleWinConditionState p1, bool p2)
	{
		BattleCamp param = (BattleCamp)p1.m_confInfo.Param1;
		bool p3 = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_compActorContainer._0024XVC(param, p3);
		p1.m_isMatch = (p2 ? (num >= p1.m_confInfo.Param2) : (num <= p1.m_confInfo.Param2));
	}

	private void _0024SRA(BattleWinConditionState p1)
	{
		IEnumerable<BattleActorChar> enumerable = m_compActorContainer._0024PVC((BattleTeamType)p1.m_confInfo.Param1);
		RepeatedField<GridPosition> param = p1.m_confInfo.Param3;
		int num = 0;
		foreach (BattleActorChar actor in enumerable)
		{
			if (param.Exists((GridPosition gridPosition) => actor._0024GGC().m_x == gridPosition.X && actor._0024GGC().m_y == gridPosition.Y))
			{
				num++;
			}
		}
		if (num >= p1.m_confInfo.Param2)
		{
			p1.m_isMatch = true;
		}
		else
		{
			p1.m_isMatch = false;
		}
	}

	private void _0024tRA(BattleWinConditionState p1)
	{
		BattleActorBase actor = m_compActorContainer._0024OVC(p1.m_confInfo.Param1);
		if (actor != null)
		{
			if (p1.m_confInfo.Param3.Exists((GridPosition gridPosition) => actor._0024GGC().m_x == gridPosition.X && actor._0024GGC().m_y == gridPosition.Y))
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024TRA(BattleWinConditionState p1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024OVC(p1.m_confInfo.Param1);
		BattleActorBase battleActorBase2 = m_compActorContainer._0024OVC(p1.m_confInfo.Param2);
		if (battleActorBase != null && battleActorBase2 != null)
		{
			if (Grid2D._0024gFb(battleActorBase._0024GGC(), battleActorBase2._0024GGC()) == 1)
			{
				p1.m_isMatch = true;
			}
			else
			{
				p1.m_isMatch = false;
			}
		}
	}

	private void _0024uRA(BattleWinConditionState p1, bool p2)
	{
		BattleTeamType param = (BattleTeamType)p1.m_confInfo.Param1;
		bool p3 = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_owner._0024Bed()._0024Shd(param, p3);
		p1.m_isMatch = (p2 ? (num >= p1.m_confInfo.Param2) : (num <= p1.m_confInfo.Param2));
	}

	private void _0024URA(BattleWinConditionState p1)
	{
		p1.m_isMatch = m_owner._0024Bed()._0024Whd(p1.m_confInfo.Param4, p1.m_confInfo.Param2);
	}

	private void _0024vRA(BattleWinConditionState p1, bool p2)
	{
		int num = 0;
		if (p1.m_confInfo.Param4.Count == 0)
		{
			num += m_owner._0024Bed()._0024Yhd(0, p1.m_confInfo.Param1);
		}
		else
		{
			for (int i = 0; i < p1.m_confInfo.Param4.Count; i++)
			{
				num += m_owner._0024Bed()._0024Yhd(p1.m_confInfo.Param4.get_Item(i), p1.m_confInfo.Param1);
			}
		}
		if (p2)
		{
			p1.m_isMatch = num >= p1.m_confInfo.Param2;
		}
		else
		{
			p1.m_isMatch = num <= p1.m_confInfo.Param2;
		}
	}

	private void _0024VRA(BattleWinConditionState p1, bool p2)
	{
		int num = 0;
		for (int i = 0; i < p1.m_confInfo.Param4.Count; i++)
		{
			num += m_owner._0024Bed()._0024Zhd(p1.m_confInfo.Param4.get_Item(i), p1.m_confInfo.Param1);
		}
		if (p2)
		{
			p1.m_isMatch = num >= p1.m_confInfo.Param2;
		}
		else
		{
			p1.m_isMatch = num <= p1.m_confInfo.Param2;
		}
	}

	private bool _0024wRA(BattleWinConditionState p1)
	{
		BattleWinConditionType winConditionType = p1.m_confInfo.WinConditionType;
		if ((uint)(winConditionType - 11) <= 2u || winConditionType == BattleWinConditionType.BattleWinConditionType_MonsterRefinerDead)
		{
			return false;
		}
		return true;
	}

	private void _0024WRA(BattleWinConditionState p1)
	{
		IEnumerable<BattleActorChar> enumerable = m_compActorContainer._0024PVC((BattleTeamType)p1.m_confInfo.Param1);
		RepeatedField<GridPosition> param = p1.m_confInfo.Param3;
		bool flag = p1.m_confInfo.Param4.Count > 0 && p1.m_confInfo.Param4.get_Item(0) == 1;
		bool isMatch = true;
		int num = 0;
		foreach (BattleActorChar actor in enumerable)
		{
			if (flag || (actor._0024vgC() != BattleActorSourceType.Summon && actor._0024vgC() != BattleActorSourceType.Event))
			{
				if (!param.Exists((GridPosition gridPosition) => actor._0024GGC().m_x == gridPosition.X && actor._0024GGC().m_y == gridPosition.Y))
				{
					isMatch = false;
					break;
				}
				num++;
			}
		}
		if (num <= 0)
		{
			isMatch = false;
		}
		p1.m_isMatch = isMatch;
	}

	private void _0024xRA(BattleWinConditionState p1, BattleActorChar p2)
	{
		ControllerId p3 = p2._0024sKC();
		if (m_compActorContainer._0024EVC(p3) == p2)
		{
			int num = (int)p2._0024BGC();
			if (p1.m_confInfo.Param1 == num)
			{
				p1.m_isMatch = true;
			}
		}
	}
}
