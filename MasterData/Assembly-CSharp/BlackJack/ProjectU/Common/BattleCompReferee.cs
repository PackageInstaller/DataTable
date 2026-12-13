using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompReferee(IBattleCompOwner _1) : BattleCompBase(_1), IBattleCompReferee, IBattleCompBase, IBattleEventProcessor
{
	protected bool m_isReachTurnMax;

	[CompilerGenerated]
	private Action<BattleCamp, bool> _0024au;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024Au;

	[CompilerGenerated]
	private Action<ControllerId, GiveUpType> _0024bu;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompRecord m_compRecord;

	private IBattleCompFormationSetupBase _0024Bu;

	protected BattleCompFightBase m_compFight;

	protected BattleTeamType? m_winTeamType;

	private readonly HashSet<ControllerId> _0024cu = new HashSet<ControllerId>();

	private bool _0024Cu;

	private bool _0024du;

	protected readonly List<BattleWinCondGroup> m_attackWinCondGroups = new List<BattleWinCondGroup>();

	private readonly List<BattleWinConditionState> _0024Du = new List<BattleWinConditionState>();

	protected readonly List<BattleWinCondGroup> m_defendWinCondGroups = new List<BattleWinCondGroup>();

	private readonly List<BattleWinConditionState> _0024eu = new List<BattleWinConditionState>();

	private string _0024Eu;

	private string _0024fu;

	protected DateTime m_maxBattleEndTime = DateTime.MaxValue;

	private Func<BattleActorChar, bool> _0024Fu = (BattleActorChar battleActorChar) =>
	{
		if (battleActorChar == null)
		{
			return false;
		}
		return battleActorChar._0024DbC() == BattleActorSourceType.Init || battleActorChar._0024DbC() == BattleActorSourceType.Formation;
	};

	public event Action<BattleCamp, bool> EventOnBattleCampGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<BattleCamp, bool> action = _0024au;
			Action<BattleCamp, bool> action2;
			do
			{
				action2 = action;
				Action<BattleCamp, bool> value2 = (Action<BattleCamp, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024au, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleCamp, bool> action = _0024au;
			Action<BattleCamp, bool> action2;
			do
			{
				action2 = action;
				Action<BattleCamp, bool> value2 = (Action<BattleCamp, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024au, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnControllerGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024Au;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Au, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024Au;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Au, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, GiveUpType> EventOnRaiseControllerGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, GiveUpType> action = _0024bu;
			Action<ControllerId, GiveUpType> action2;
			do
			{
				action2 = action;
				Action<ControllerId, GiveUpType> value2 = (Action<ControllerId, GiveUpType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, GiveUpType> action = _0024bu;
			Action<ControllerId, GiveUpType> action2;
			do
			{
				action2 = action;
				Action<ControllerId, GiveUpType> value2 = (Action<ControllerId, GiveUpType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024pyC();
		_0024Bu = m_owner._0024PyC();
		m_compRecord = m_owner._0024tyC();
		m_compFight = m_owner._0024RyC() as BattleCompFightBase;
		_0024KrA(BattleCamp.Attack, _0024iVC());
		_0024KrA(BattleCamp.Defend, _0024IVC());
		_0024Eu = ConfigDataUtils._0024kGb(m_compBasicCtx._0024hzc().AttackWinDescStrKey);
		_0024fu = ConfigDataUtils._0024kGb(m_compBasicCtx._0024hzc().DefendLoseDescStrKey);
		_0024krA();
		return true;
	}

	private void _0024krA()
	{
	}

	public override void _0024Gzc(uint _1)
	{
	}

	private void _0024KrA(BattleCamp _1, IEnumerable<ConfigDataWinCondAndGroupInfo> _1)
	{
		List<BattleWinCondGroup> list;
		List<BattleWinConditionState> list2;
		switch (_1)
		{
		case BattleCamp.Attack:
			list = m_attackWinCondGroups;
			list2 = _0024Du;
			break;
		case BattleCamp.Defend:
			list = m_defendWinCondGroups;
			list2 = _0024eu;
			break;
		default:
			return;
		}
		list.Clear();
		list2.Clear();
		Dictionary<int, BattleWinConditionState> dictionary = new Dictionary<int, BattleWinConditionState>();
		foreach (ConfigDataWinCondAndGroupInfo item in _1)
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
				battleWinCondGroup._0024fRA(value);
			}
			list.Add(battleWinCondGroup);
		}
	}

	protected virtual IEnumerable<ConfigDataWinCondAndGroupInfo> _0024iVC()
	{
		return m_compBasicCtx._0024hzc().AttackWinCondGroups;
	}

	protected virtual IEnumerable<ConfigDataWinCondAndGroupInfo> _0024IVC()
	{
		return m_compBasicCtx._0024hzc().DefendWinCondGroups;
	}

	public bool _0024jVC()
	{
		return m_winTeamType.HasValue;
	}

	public BattleTeamType? _0024JVC()
	{
		return m_winTeamType;
	}

	public void _0024kVC(BattleTeamType _1)
	{
		if (_1 != BattleTeamType.Invalid && _1 != BattleTeamType.Env)
		{
			m_winTeamType = _1;
		}
	}

	public void _0024KVC(bool _1)
	{
		if (_1)
		{
			m_winTeamType = BattleTeamType.TeamA;
		}
		else
		{
			m_winTeamType = BattleTeamType.TeamB;
		}
	}

	public void _0024lVC(ControllerId _1, GiveUpType _1, bool _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024Beb(_1);
		if (battleCamp == BattleCamp.Attack && _0024prA())
		{
			m_winTeamType = BattleTeamType.TeamA;
			m_compRecord._0024VwC().m_winTeam = m_winTeamType;
			m_compFight._0024dQA(_1, _1);
			_0024cu.Add(_1);
			_0024MrA(ControllerIdHelper._0024Beb(_1));
			return;
		}
		if (_1 == GiveUpType.MaxTurn || _1 == GiveUpType.MaxBattleTime)
		{
			m_winTeamType = BattleCampHelper._0024ZDb(battleCamp);
			m_compRecord._0024VwC().m_winTeam = m_winTeamType;
			m_compRecord._0024VwC().m_isAllAlive = true;
			return;
		}
		_0024cu.Add(_1);
		_0024MrA(ControllerIdHelper._0024Beb(_1));
		if (_0024MVC(battleCamp))
		{
			m_winTeamType = BattleCampHelper._0024ZDb(battleCamp);
			_0024LrA(battleCamp, _1);
			m_compRecord._0024VwC().m_winTeam = m_winTeamType;
			m_compRecord._0024VwC().m_isGiveUp = true;
			m_compRecord._0024VwC().m_battleCampOfGiveUp = battleCamp;
		}
		if (_1)
		{
			m_compRecord._0024VwC().m_battleState = 4;
		}
		_0024lrA(_1, _1);
	}

	private void _0024lrA(ControllerId _1, bool _1)
	{
		if (_0024Au != null)
		{
			_0024Au(_1, _1);
		}
	}

	private void _0024LrA(BattleCamp _1, bool _1)
	{
		if (_0024au != null)
		{
			_0024au(_1, _1);
		}
	}

	protected void _0024mrA(ControllerId _1, GiveUpType _1)
	{
		if (_0024bu != null)
		{
			_0024bu(_1, _1);
		}
	}

	public bool _0024LVC(ControllerId _1)
	{
		return _0024cu.Contains(_1);
	}

	public bool _0024mVC()
	{
		if (!_0024Cu)
		{
			return _0024du;
		}
		return true;
	}

	public bool _0024MVC(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => _0024Cu, 
			BattleCamp.Defend => _0024du, 
			_ => false, 
		};
	}

	private void _0024MrA(BattleCamp _1)
	{
		IEnumerable<ControllerId> enumerable = _0024Bu._0024YSC(_1);
		if (!enumerable.Any())
		{
			return;
		}
		foreach (ControllerId item in enumerable)
		{
			if (!_0024cu.Contains(item))
			{
				return;
			}
		}
		switch (_1)
		{
		case BattleCamp.Attack:
			_0024Cu = true;
			break;
		case BattleCamp.Defend:
			_0024du = true;
			break;
		}
	}

	public bool _0024nVC()
	{
		return _0024jVC();
	}

	public void _0024iqC(BattleEvent _1)
	{
		if (_0024jVC())
		{
			return;
		}
		foreach (BattleWinConditionState item in _0024Du)
		{
			_0024nrA(item, _1);
		}
		foreach (BattleWinConditionState item2 in _0024eu)
		{
			_0024nrA(item2, _1);
		}
		_0024hVC(_1);
	}

	public virtual string _0024NVC()
	{
		return _0024Eu;
	}

	public virtual List<ConfigDataBattleWinConditionInfo> _0024oVC()
	{
		List<ConfigDataBattleWinConditionInfo> infos = new List<ConfigDataBattleWinConditionInfo>();
		_0024Du.ForEach((BattleWinConditionState battleWinConditionState) =>
		{
			infos.Add(battleWinConditionState.m_confInfo);
		});
		return infos;
	}

	public virtual string _0024OVC()
	{
		return _0024fu;
	}

	public virtual List<ConfigDataBattleWinConditionInfo> _0024pVC()
	{
		List<ConfigDataBattleWinConditionInfo> infos = new List<ConfigDataBattleWinConditionInfo>();
		_0024eu.ForEach((BattleWinConditionState battleWinConditionState) =>
		{
			infos.Add(battleWinConditionState.m_confInfo);
		});
		return infos;
	}

	public void _0024PVC(BattleCamp _1, ConfigDataWinCondAndDesc _1)
	{
		_0024KrA(_1, _1.WinCondGroups);
		switch (_1)
		{
		case BattleCamp.Attack:
			_0024Eu = ConfigDataUtils._0024kGb(_1.WinDescStrKey);
			break;
		case BattleCamp.Defend:
			_0024fu = ConfigDataUtils._0024kGb(_1.WinDescStrKey);
			break;
		}
	}

	public virtual int _0024HVC()
	{
		return m_compBasicCtx._0024hzc().TurnMax;
	}

	private void _0024nrA(BattleWinConditionState _1, BattleEvent _1)
	{
		if (_1.m_isMatch && !_0024ARA(_1))
		{
			return;
		}
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnEnd:
		{
			int turn = (_1 as BattleEventOnBattleTurnEnd).Turn;
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_Turn)
			{
				_0024PrA(_1, turn);
			}
			if (turn + 1 >= _0024HVC())
			{
				m_isReachTurnMax = true;
			}
			break;
		}
		case BattleEventType.BattleEventType_OnBattleCampStart:
		case BattleEventType.BattleEventType_OnActorActionEnd:
		case BattleEventType.BattleEventType_SceneActionEnd:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024trA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024vrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024TrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024VrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_SceneActionCompleteTime)
			{
				_0024zrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CharFlagCountGreaterEqual)
			{
				_0024ZrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CharFlagCountLessEqual)
			{
				_0024ZrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorFlagCountGreaterEqual)
			{
				_0024aRA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorFlagCountLessEqual)
			{
				_0024aRA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024urA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024UrA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
		case BattleEventType.BattleEventType_OnActorOnHeal:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpLessPercent)
			{
				_0024qrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpGreaterPercent)
			{
				_0024QrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpGreaterEqualPercent)
			{
				_0024rrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_RelicActorDamageGreaterEqual)
			{
				_0024RrA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_KillActor)
			{
				BattleEventOnActorDie obj = _1 as BattleEventOnActorDie;
				int num = obj.DeadActor._0024EbC();
				int num2 = obj.AttackActor._0024EbC();
				_0024srA(_1, num, num2);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorDead)
			{
				int num3 = (_1 as BattleEventOnActorDie).DeadActor._0024EbC();
				_0024SrA(_1, num3);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024trA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024vrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024TrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024VrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountGreaterEqual)
			{
				_0024YrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountLessEqual)
			{
				_0024YrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorDeadCountGreaterEqual)
			{
				_0024wrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorDeadCountLessEqual)
			{
				_0024wrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual)
			{
				_0024WrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual)
			{
				_0024WrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_MonsterRefinerDead)
			{
				BattleActorChar deadActor = (_1 as BattleEventOnActorDie).DeadActor;
				_0024BRA(_1, deadActor);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_SceneActionCompleteTime)
			{
				_0024zrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024urA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024UrA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024trA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024vrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024TrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024VrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual)
			{
				_0024WrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual)
			{
				_0024WrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024urA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024UrA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorMove:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorReachZone)
			{
				_0024xrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorReachZone)
			{
				_0024XrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorReachActor)
			{
				_0024yrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorAllInZone)
			{
				_0024bRA(_1);
			}
			break;
		}
	}

	private void _0024NrA(IEnumerable<BattleWinConditionState> _1)
	{
		foreach (BattleWinConditionState item in _1)
		{
			if (_0024ARA(item))
			{
				switch (item.m_confInfo.WinConditionType)
				{
				case BattleWinConditionType.BattleWinConditionType_TeamActorReachZone:
					_0024xrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual:
					_0024trA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual:
					_0024TrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpGreaterPercent:
					_0024QrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpGreaterEqualPercent:
					_0024rrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpLessPercent:
					_0024qrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorReachZone:
					_0024XrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorReachActor:
					_0024yrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountGreaterEqual:
					_0024YrA(item, _1: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountLessEqual:
					_0024YrA(item, _1: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual:
					_0024vrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual:
					_0024VrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorDeadCountGreaterEqual:
					_0024wrA(item, _1: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorDeadCountLessEqual:
					_0024wrA(item, _1: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual:
					_0024WrA(item, _1: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual:
					_0024WrA(item, _1: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorAllInZone:
					_0024bRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual:
					_0024urA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual:
					_0024UrA(item);
					break;
				}
			}
		}
	}

	protected virtual void _0024hVC(BattleEvent _1)
	{
		bool flag = false;
		bool flag2 = false;
		if (_0024orA())
		{
			m_winTeamType = BattleTeamType.TeamA;
			flag = true;
		}
		if (_0024OrA() || (m_isReachTurnMax && !flag))
		{
			if (_0024prA())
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
			m_winTeamType = _0024qVC();
		}
		if (m_winTeamType.HasValue)
		{
			m_compRecord._0024VwC().m_winTeam = m_winTeamType;
		}
	}

	private bool _0024orA()
	{
		foreach (BattleWinCondGroup attackWinCondGroup in m_attackWinCondGroups)
		{
			if (attackWinCondGroup._0024gRA())
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024OrA()
	{
		foreach (BattleWinCondGroup defendWinCondGroup in m_defendWinCondGroups)
		{
			if (defendWinCondGroup._0024FRA())
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024prA()
	{
		foreach (BattleWinCondGroup attackWinCondGroup in m_attackWinCondGroups)
		{
			if (attackWinCondGroup._0024GRA())
			{
				return true;
			}
		}
		return false;
	}

	protected virtual BattleTeamType _0024qVC()
	{
		return BattleTeamType.TeamC;
	}

	private void _0024PrA(BattleWinConditionState _1, int _1)
	{
		if (_1.m_confInfo.Param1 == _1)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024qrA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(_1.m_confInfo.Param1);
		if (battleActorBase != null)
		{
			int param = _1.m_confInfo.Param2;
			if (battleActorBase.GetHpPercent() < param)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024QrA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(_1.m_confInfo.Param1);
		if (battleActorBase != null)
		{
			int param = _1.m_confInfo.Param2;
			if (battleActorBase.GetHpPercent() > param)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024rrA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(_1.m_confInfo.Param1);
		if (battleActorBase != null)
		{
			int param = _1.m_confInfo.Param2;
			if (battleActorBase.GetHpPercent() >= param)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024RrA(BattleWinConditionState _1)
	{
		if (m_owner is Battle4Relic battle4Relic)
		{
			int param = _1.m_confInfo.Param1;
			battle4Relic._0024zAd(out var _2, out var _);
			if (_2 >= param)
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024srA(BattleWinConditionState _1, int _1, int _1)
	{
		if (_1.m_confInfo.Param1 == _1 && _1.m_confInfo.Param2 == _1)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024SrA(BattleWinConditionState _1, int _1)
	{
		if (_1.m_confInfo.Param1 == _1)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024trA(BattleWinConditionState _1)
	{
		if (!m_owner._0024TyC().HasAction)
		{
			bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
			if (m_compActorContainer._0024TqC((BattleTeamType)_1.m_confInfo.Param1, flag) >= _1.m_confInfo.Param2)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024TrA(BattleWinConditionState _1)
	{
		if (!m_owner._0024TyC().HasAction)
		{
			bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
			if (m_compActorContainer._0024TqC((BattleTeamType)_1.m_confInfo.Param1, flag) <= _1.m_confInfo.Param2)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024urA(BattleWinConditionState _1)
	{
		if (m_owner._0024TyC().HasAction)
		{
			return;
		}
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		List<int> list = new List<int>();
		foreach (GridPosition item in _1.m_confInfo.Param3)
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
		if (m_compActorContainer._0024uqC((BattleTeamType)_1.m_confInfo.Param1, list, flag) >= _1.m_confInfo.Param2)
		{
			_1.m_isMatch = true;
		}
		else
		{
			_1.m_isMatch = false;
		}
	}

	private void _0024UrA(BattleWinConditionState _1)
	{
		if (m_owner._0024TyC().HasAction)
		{
			return;
		}
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		List<int> list = new List<int>();
		foreach (GridPosition item in _1.m_confInfo.Param3)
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
		if (m_compActorContainer._0024uqC((BattleTeamType)_1.m_confInfo.Param1, list, flag) <= _1.m_confInfo.Param2)
		{
			_1.m_isMatch = true;
		}
		else
		{
			_1.m_isMatch = false;
		}
	}

	private void _0024vrA(BattleWinConditionState _1)
	{
		if (!m_owner._0024TyC().HasAction)
		{
			if (m_compActorContainer._0024vqC(_1.m_confInfo.Param1) >= _1.m_confInfo.Param2)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024VrA(BattleWinConditionState _1)
	{
		if (!m_owner._0024TyC().HasAction)
		{
			if (m_compActorContainer._0024vqC(_1.m_confInfo.Param1) <= _1.m_confInfo.Param2)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024wrA(BattleWinConditionState _1, bool _1)
	{
		BattleCamp param = (BattleCamp)_1.m_confInfo.Param1;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_owner._0024XyC()._0024PBd(param, flag);
		_1.m_isMatch = (_1 ? (num >= _1.m_confInfo.Param2) : (num <= _1.m_confInfo.Param2));
	}

	private void _0024WrA(BattleWinConditionState _1, bool _1)
	{
		BattleCamp param = (BattleCamp)_1.m_confInfo.Param1;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_compActorContainer._0024UqC(param, flag);
		_1.m_isMatch = (_1 ? (num >= _1.m_confInfo.Param2) : (num <= _1.m_confInfo.Param2));
	}

	private void _0024xrA(BattleWinConditionState _1)
	{
		IEnumerable<BattleActorChar> enumerable = m_compActorContainer._0024MqC((BattleTeamType)_1.m_confInfo.Param1);
		RepeatedField<GridPosition> param = _1.m_confInfo.Param3;
		int num = 0;
		foreach (BattleActorChar actor in enumerable)
		{
			if (param.Exists((GridPosition gridPosition) => actor._0024pbC().m_x == gridPosition.X && actor._0024pbC().m_y == gridPosition.Y))
			{
				num++;
			}
		}
		if (num >= _1.m_confInfo.Param2)
		{
			_1.m_isMatch = true;
		}
		else
		{
			_1.m_isMatch = false;
		}
	}

	private void _0024XrA(BattleWinConditionState _1)
	{
		BattleActorBase actor = m_compActorContainer._0024LqC(_1.m_confInfo.Param1);
		if (actor != null)
		{
			if (_1.m_confInfo.Param3.Exists((GridPosition gridPosition) => actor._0024pbC().m_x == gridPosition.X && actor._0024pbC().m_y == gridPosition.Y))
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024yrA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024LqC(_1.m_confInfo.Param1);
		BattleActorBase battleActorBase2 = m_compActorContainer._0024LqC(_1.m_confInfo.Param2);
		if (battleActorBase != null && battleActorBase2 != null)
		{
			if (Grid2D._0024YEb(battleActorBase._0024pbC(), battleActorBase2._0024pbC()) == 1)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024YrA(BattleWinConditionState _1, bool _1)
	{
		BattleTeamType param = (BattleTeamType)_1.m_confInfo.Param1;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_owner._0024XyC()._0024OBd(param, flag);
		_1.m_isMatch = (_1 ? (num >= _1.m_confInfo.Param2) : (num <= _1.m_confInfo.Param2));
	}

	private void _0024zrA(BattleWinConditionState _1)
	{
		_1.m_isMatch = m_owner._0024XyC()._0024SBd(_1.m_confInfo.Param4, _1.m_confInfo.Param2);
	}

	private void _0024ZrA(BattleWinConditionState _1, bool _1)
	{
		int num = 0;
		if (_1.m_confInfo.Param4.Count == 0)
		{
			num += m_owner._0024XyC()._0024UBd(0, _1.m_confInfo.Param1);
		}
		else
		{
			for (int i = 0; i < _1.m_confInfo.Param4.Count; i++)
			{
				num += m_owner._0024XyC()._0024UBd(_1.m_confInfo.Param4.get_Item(i), _1.m_confInfo.Param1);
			}
		}
		if (_1)
		{
			_1.m_isMatch = num >= _1.m_confInfo.Param2;
		}
		else
		{
			_1.m_isMatch = num <= _1.m_confInfo.Param2;
		}
	}

	private void _0024aRA(BattleWinConditionState _1, bool _1)
	{
		int num = 0;
		for (int i = 0; i < _1.m_confInfo.Param4.Count; i++)
		{
			num += m_owner._0024XyC()._0024VBd(_1.m_confInfo.Param4.get_Item(i), _1.m_confInfo.Param1);
		}
		if (_1)
		{
			_1.m_isMatch = num >= _1.m_confInfo.Param2;
		}
		else
		{
			_1.m_isMatch = num <= _1.m_confInfo.Param2;
		}
	}

	private bool _0024ARA(BattleWinConditionState _1)
	{
		BattleWinConditionType winConditionType = _1.m_confInfo.WinConditionType;
		if ((uint)(winConditionType - 11) <= 2u || winConditionType == BattleWinConditionType.BattleWinConditionType_MonsterRefinerDead)
		{
			return false;
		}
		return true;
	}

	private void _0024bRA(BattleWinConditionState _1)
	{
		IEnumerable<BattleActorChar> enumerable = m_compActorContainer._0024MqC((BattleTeamType)_1.m_confInfo.Param1);
		RepeatedField<GridPosition> param = _1.m_confInfo.Param3;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		bool isMatch = true;
		int num = 0;
		foreach (BattleActorChar actor in enumerable)
		{
			if (flag || (actor._0024DbC() != BattleActorSourceType.Summon && actor._0024DbC() != BattleActorSourceType.Event))
			{
				if (!param.Exists((GridPosition gridPosition) => actor._0024pbC().m_x == gridPosition.X && actor._0024pbC().m_y == gridPosition.Y))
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
		_1.m_isMatch = isMatch;
	}

	private void _0024BRA(BattleWinConditionState _1, BattleActorChar _1)
	{
		ControllerId controllerId = _1._0024yfC();
		if (m_compActorContainer._0024BqC(controllerId) == _1)
		{
			int num = (int)_1._0024kbC();
			if (_1.m_confInfo.Param1 == num)
			{
				_1.m_isMatch = true;
			}
		}
	}
}
