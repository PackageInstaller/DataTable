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
	private Action<BattleCamp, bool> _0024eu;

	[CompilerGenerated]
	private Action<ControllerId, bool> _0024Eu;

	[CompilerGenerated]
	private Action<ControllerId, GiveUpType> _0024fu;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompRecord m_compRecord;

	private IBattleCompFormationSetupBase _0024Fu;

	protected BattleCompFightBase m_compFight;

	protected BattleTeamType? m_winTeamType;

	private readonly HashSet<ControllerId> _0024gu = new HashSet<ControllerId>();

	private bool _0024Gu;

	private bool _0024hu;

	protected readonly List<BattleWinCondGroup> m_attackWinCondGroups = new List<BattleWinCondGroup>();

	private readonly List<BattleWinConditionState> _0024Hu = new List<BattleWinConditionState>();

	protected readonly List<BattleWinCondGroup> m_defendWinCondGroups = new List<BattleWinCondGroup>();

	private readonly List<BattleWinConditionState> _0024iu = new List<BattleWinConditionState>();

	private string _0024Iu;

	private string _0024ju;

	protected DateTime m_maxBattleEndTime = DateTime.MaxValue;

	private Func<BattleActorChar, bool> _0024Ju = (BattleActorChar battleActorChar) =>
	{
		if (battleActorChar == null)
		{
			return false;
		}
		return battleActorChar._0024ZfC() == BattleActorSourceType.Init || battleActorChar._0024ZfC() == BattleActorSourceType.Formation;
	};

	public event Action<BattleCamp, bool> EventOnBattleCampGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<BattleCamp, bool> action = _0024eu;
			Action<BattleCamp, bool> action2;
			do
			{
				action2 = action;
				Action<BattleCamp, bool> value2 = (Action<BattleCamp, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleCamp, bool> action = _0024eu;
			Action<BattleCamp, bool> action2;
			do
			{
				action2 = action;
				Action<BattleCamp, bool> value2 = (Action<BattleCamp, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, bool> EventOnControllerGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, bool> action = _0024Eu;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Eu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, bool> action = _0024Eu;
			Action<ControllerId, bool> action2;
			do
			{
				action2 = action;
				Action<ControllerId, bool> value2 = (Action<ControllerId, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Eu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerId, GiveUpType> EventOnRaiseControllerGiveUp
	{
		[CompilerGenerated]
		add
		{
			Action<ControllerId, GiveUpType> action = _0024fu;
			Action<ControllerId, GiveUpType> action2;
			do
			{
				action2 = action;
				Action<ControllerId, GiveUpType> value2 = (Action<ControllerId, GiveUpType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ControllerId, GiveUpType> action = _0024fu;
			Action<ControllerId, GiveUpType> action2;
			do
			{
				action2 = action;
				Action<ControllerId, GiveUpType> value2 = (Action<ControllerId, GiveUpType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compActorContainer = m_owner._0024rCd();
		_0024Fu = m_owner._0024RCd();
		m_compRecord = m_owner._0024vCd();
		m_compFight = m_owner._0024TCd() as BattleCompFightBase;
		_0024nrA(BattleCamp.Attack, _0024kad());
		_0024nrA(BattleCamp.Defend, _0024Kad());
		_0024Iu = ConfigDataUtils._0024MGb(m_compBasicCtx._0024dDC().AttackWinDescStrKey);
		_0024ju = ConfigDataUtils._0024MGb(m_compBasicCtx._0024dDC().DefendLoseDescStrKey);
		_0024MrA();
		return true;
	}

	private void _0024MrA()
	{
	}

	public override void _0024CDC(uint _1)
	{
	}

	private void _0024nrA(BattleCamp _1, IEnumerable<ConfigDataWinCondAndGroupInfo> _1)
	{
		List<BattleWinCondGroup> list;
		List<BattleWinConditionState> list2;
		switch (_1)
		{
		case BattleCamp.Attack:
			list = m_attackWinCondGroups;
			list2 = _0024Hu;
			break;
		case BattleCamp.Defend:
			list = m_defendWinCondGroups;
			list2 = _0024iu;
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
				battleWinCondGroup._0024HRA(value);
			}
			list.Add(battleWinCondGroup);
		}
	}

	protected virtual IEnumerable<ConfigDataWinCondAndGroupInfo> _0024kad()
	{
		return m_compBasicCtx._0024dDC().AttackWinCondGroups;
	}

	protected virtual IEnumerable<ConfigDataWinCondAndGroupInfo> _0024Kad()
	{
		return m_compBasicCtx._0024dDC().DefendWinCondGroups;
	}

	public bool _0024lad()
	{
		return m_winTeamType.HasValue;
	}

	public BattleTeamType? _0024Lad()
	{
		return m_winTeamType;
	}

	public void _0024mad(BattleTeamType _1)
	{
		if (_1 != BattleTeamType.Invalid && _1 != BattleTeamType.Env)
		{
			m_winTeamType = _1;
		}
	}

	public void _0024Mad(bool _1)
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

	public void _0024nad(ControllerId _1, GiveUpType _1, bool _1)
	{
		BattleCamp battleCamp = ControllerIdHelper._0024deb(_1);
		if (battleCamp == BattleCamp.Attack && _0024RrA())
		{
			m_winTeamType = BattleTeamType.TeamA;
			m_compRecord._0024XAd().m_winTeam = m_winTeamType;
			m_compFight._0024FQA(_1, _1);
			_0024gu.Add(_1);
			_0024prA(ControllerIdHelper._0024deb(_1));
			return;
		}
		if (_1 == GiveUpType.MaxTurn || _1 == GiveUpType.MaxBattleTime)
		{
			m_winTeamType = BattleCampHelper._0024beb(battleCamp);
			m_compRecord._0024XAd().m_winTeam = m_winTeamType;
			m_compRecord._0024XAd().m_isAllAlive = true;
			return;
		}
		_0024gu.Add(_1);
		_0024prA(ControllerIdHelper._0024deb(_1));
		if (_0024Oad(battleCamp))
		{
			m_winTeamType = BattleCampHelper._0024beb(battleCamp);
			_0024orA(battleCamp, _1);
			m_compRecord._0024XAd().m_winTeam = m_winTeamType;
			m_compRecord._0024XAd().m_isGiveUp = true;
			m_compRecord._0024XAd().m_battleCampOfGiveUp = battleCamp;
		}
		if (_1)
		{
			m_compRecord._0024XAd().m_battleState = 4;
		}
		_0024NrA(_1, _1);
	}

	private void _0024NrA(ControllerId _1, bool _1)
	{
		if (_0024Eu != null)
		{
			_0024Eu(_1, _1);
		}
	}

	private void _0024orA(BattleCamp _1, bool _1)
	{
		if (_0024eu != null)
		{
			_0024eu(_1, _1);
		}
	}

	protected void _0024OrA(ControllerId _1, GiveUpType _1)
	{
		if (_0024fu != null)
		{
			_0024fu(_1, _1);
		}
	}

	public bool _0024Nad(ControllerId _1)
	{
		return _0024gu.Contains(_1);
	}

	public bool _0024oad()
	{
		if (!_0024Gu)
		{
			return _0024hu;
		}
		return true;
	}

	public bool _0024Oad(BattleCamp _1)
	{
		return _1 switch
		{
			BattleCamp.Attack => _0024Gu, 
			BattleCamp.Defend => _0024hu, 
			_ => false, 
		};
	}

	private void _0024prA(BattleCamp _1)
	{
		IEnumerable<ControllerId> enumerable = _0024Fu._0024bXC(_1);
		if (!enumerable.Any())
		{
			return;
		}
		foreach (ControllerId item in enumerable)
		{
			if (!_0024gu.Contains(item))
			{
				return;
			}
		}
		switch (_1)
		{
		case BattleCamp.Attack:
			_0024Gu = true;
			break;
		case BattleCamp.Defend:
			_0024hu = true;
			break;
		}
	}

	public bool _0024pad()
	{
		return _0024lad();
	}

	public void _0024KUC(BattleEvent _1)
	{
		if (_0024lad())
		{
			return;
		}
		foreach (BattleWinConditionState item in _0024Hu)
		{
			_0024PrA(item, _1);
		}
		foreach (BattleWinConditionState item2 in _0024iu)
		{
			_0024PrA(item2, _1);
		}
		_0024jad(_1);
	}

	public virtual string _0024Pad()
	{
		return _0024Iu;
	}

	public virtual List<ConfigDataBattleWinConditionInfo> _0024qad()
	{
		List<ConfigDataBattleWinConditionInfo> infos = new List<ConfigDataBattleWinConditionInfo>();
		_0024Hu.ForEach((BattleWinConditionState battleWinConditionState) =>
		{
			infos.Add(battleWinConditionState.m_confInfo);
		});
		return infos;
	}

	public virtual string _0024Qad()
	{
		return _0024ju;
	}

	public virtual List<ConfigDataBattleWinConditionInfo> _0024rad()
	{
		List<ConfigDataBattleWinConditionInfo> infos = new List<ConfigDataBattleWinConditionInfo>();
		_0024iu.ForEach((BattleWinConditionState battleWinConditionState) =>
		{
			infos.Add(battleWinConditionState.m_confInfo);
		});
		return infos;
	}

	public void _0024Rad(BattleCamp _1, ConfigDataWinCondAndDesc _1)
	{
		_0024nrA(_1, _1.WinCondGroups);
		switch (_1)
		{
		case BattleCamp.Attack:
			_0024Iu = ConfigDataUtils._0024MGb(_1.WinDescStrKey);
			break;
		case BattleCamp.Defend:
			_0024ju = ConfigDataUtils._0024MGb(_1.WinDescStrKey);
			break;
		}
	}

	public virtual int _0024Jad()
	{
		return m_compBasicCtx._0024dDC().TurnMax;
	}

	private void _0024PrA(BattleWinConditionState _1, BattleEvent _1)
	{
		if (_1.m_isMatch && !_0024dRA(_1))
		{
			return;
		}
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnEnd:
		{
			int turn = (_1 as BattleEventOnBattleTurnEnd).Turn;
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_Turn)
			{
				_0024srA(_1, turn);
			}
			if (turn + 1 >= _0024Jad())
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
				_0024VrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024XrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024wrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024yrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_SceneActionCompleteTime)
			{
				_0024BRA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CharFlagCountGreaterEqual)
			{
				_0024cRA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CharFlagCountLessEqual)
			{
				_0024cRA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorFlagCountGreaterEqual)
			{
				_0024CRA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorFlagCountLessEqual)
			{
				_0024CRA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024WrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024xrA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
		case BattleEventType.BattleEventType_OnActorOnHeal:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpLessPercent)
			{
				_0024SrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpGreaterPercent)
			{
				_0024trA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorHpGreaterEqualPercent)
			{
				_0024TrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_RelicActorDamageGreaterEqual)
			{
				_0024urA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorDie:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_KillActor)
			{
				BattleEventOnActorDie obj = _1 as BattleEventOnActorDie;
				int num = obj.DeadActor._0024AFC();
				int num2 = obj.AttackActor._0024AFC();
				_0024UrA(_1, num, num2);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorDead)
			{
				int num3 = (_1 as BattleEventOnActorDie).DeadActor._0024AFC();
				_0024vrA(_1, num3);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024VrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024XrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024wrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024yrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountGreaterEqual)
			{
				_0024bRA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountLessEqual)
			{
				_0024bRA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorDeadCountGreaterEqual)
			{
				_0024YrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorDeadCountLessEqual)
			{
				_0024YrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual)
			{
				_0024zrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual)
			{
				_0024zrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_MonsterRefinerDead)
			{
				BattleActorChar deadActor = (_1 as BattleEventOnActorDie).DeadActor;
				_0024eRA(_1, deadActor);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_SceneActionCompleteTime)
			{
				_0024BRA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024WrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024xrA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual)
			{
				_0024VrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual)
			{
				_0024XrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual)
			{
				_0024wrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual)
			{
				_0024yrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual)
			{
				_0024zrA(_1, _1: true);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual)
			{
				_0024zrA(_1, _1: false);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual)
			{
				_0024WrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual)
			{
				_0024xrA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorMove:
			if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorReachZone)
			{
				_0024ZrA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorReachZone)
			{
				_0024aRA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_ActorReachActor)
			{
				_0024ARA(_1);
			}
			else if (_1.m_confInfo.WinConditionType == BattleWinConditionType.BattleWinConditionType_TeamActorAllInZone)
			{
				_0024DRA(_1);
			}
			break;
		}
	}

	private void _0024qrA(IEnumerable<BattleWinConditionState> _1)
	{
		foreach (BattleWinConditionState item in _1)
		{
			if (_0024dRA(item))
			{
				switch (item.m_confInfo.WinConditionType)
				{
				case BattleWinConditionType.BattleWinConditionType_TeamActorReachZone:
					_0024ZrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorCountGreaterEqual:
					_0024VrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorCountLessEqual:
					_0024wrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpGreaterPercent:
					_0024trA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpGreaterEqualPercent:
					_0024TrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorHpLessPercent:
					_0024SrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorReachZone:
					_0024aRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_ActorReachActor:
					_0024ARA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountGreaterEqual:
					_0024bRA(item, _1: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorDeadCountLessEqual:
					_0024bRA(item, _1: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamIDActorCountGreaterEqual:
					_0024XrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamIDActorCountLessEqual:
					_0024yrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorDeadCountGreaterEqual:
					_0024YrA(item, _1: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorDeadCountLessEqual:
					_0024YrA(item, _1: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorCountGreaterEqual:
					_0024zrA(item, _1: true);
					break;
				case BattleWinConditionType.BattleWinConditionType_CampActorCountLessEqual:
					_0024zrA(item, _1: false);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamActorAllInZone:
					_0024DRA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamCharacterCountGreaterEqual:
					_0024WrA(item);
					break;
				case BattleWinConditionType.BattleWinConditionType_TeamCharacterCountLessEqual:
					_0024xrA(item);
					break;
				}
			}
		}
	}

	protected virtual void _0024jad(BattleEvent _1)
	{
		bool flag = false;
		bool flag2 = false;
		if (_0024QrA())
		{
			m_winTeamType = BattleTeamType.TeamA;
			flag = true;
		}
		if (_0024rrA() || (m_isReachTurnMax && !flag))
		{
			if (_0024RrA())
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
			m_winTeamType = _0024sad();
		}
		if (m_winTeamType.HasValue)
		{
			m_compRecord._0024XAd().m_winTeam = m_winTeamType;
		}
	}

	private bool _0024QrA()
	{
		foreach (BattleWinCondGroup attackWinCondGroup in m_attackWinCondGroups)
		{
			if (attackWinCondGroup._0024IRA())
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024rrA()
	{
		foreach (BattleWinCondGroup defendWinCondGroup in m_defendWinCondGroups)
		{
			if (defendWinCondGroup._0024iRA())
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024RrA()
	{
		foreach (BattleWinCondGroup attackWinCondGroup in m_attackWinCondGroups)
		{
			if (attackWinCondGroup._0024jRA())
			{
				return true;
			}
		}
		return false;
	}

	protected virtual BattleTeamType _0024sad()
	{
		return BattleTeamType.TeamC;
	}

	private void _0024srA(BattleWinConditionState _1, int _1)
	{
		if (_1.m_confInfo.Param1 == _1)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024SrA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024oUC(_1.m_confInfo.Param1);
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

	private void _0024trA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024oUC(_1.m_confInfo.Param1);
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

	private void _0024TrA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024oUC(_1.m_confInfo.Param1);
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

	private void _0024urA(BattleWinConditionState _1)
	{
		if (m_owner is Battle4Relic battle4Relic)
		{
			int param = _1.m_confInfo.Param1;
			battle4Relic._0024bFd(out var _2, out var _);
			if (_2 >= param)
			{
				_1.m_isMatch = true;
			}
		}
	}

	private void _0024UrA(BattleWinConditionState _1, int _1, int _1)
	{
		if (_1.m_confInfo.Param1 == _1 && _1.m_confInfo.Param2 == _1)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024vrA(BattleWinConditionState _1, int _1)
	{
		if (_1.m_confInfo.Param1 == _1)
		{
			_1.m_isMatch = true;
		}
	}

	private void _0024VrA(BattleWinConditionState _1)
	{
		if (!m_owner._0024VCd().HasAction)
		{
			bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
			if (m_compActorContainer._0024wUC((BattleTeamType)_1.m_confInfo.Param1, flag) >= _1.m_confInfo.Param2)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024wrA(BattleWinConditionState _1)
	{
		if (!m_owner._0024VCd().HasAction)
		{
			bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
			if (m_compActorContainer._0024wUC((BattleTeamType)_1.m_confInfo.Param1, flag) <= _1.m_confInfo.Param2)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024WrA(BattleWinConditionState _1)
	{
		if (m_owner._0024VCd().HasAction)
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
		if (m_compActorContainer._0024WUC((BattleTeamType)_1.m_confInfo.Param1, list, flag) >= _1.m_confInfo.Param2)
		{
			_1.m_isMatch = true;
		}
		else
		{
			_1.m_isMatch = false;
		}
	}

	private void _0024xrA(BattleWinConditionState _1)
	{
		if (m_owner._0024VCd().HasAction)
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
		if (m_compActorContainer._0024WUC((BattleTeamType)_1.m_confInfo.Param1, list, flag) <= _1.m_confInfo.Param2)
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
		if (!m_owner._0024VCd().HasAction)
		{
			if (m_compActorContainer._0024XUC(_1.m_confInfo.Param1) >= _1.m_confInfo.Param2)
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
		if (!m_owner._0024VCd().HasAction)
		{
			if (m_compActorContainer._0024XUC(_1.m_confInfo.Param1) <= _1.m_confInfo.Param2)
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
		BattleCamp param = (BattleCamp)_1.m_confInfo.Param1;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_owner._0024ZCd()._0024Rgd(param, flag);
		_1.m_isMatch = (_1 ? (num >= _1.m_confInfo.Param2) : (num <= _1.m_confInfo.Param2));
	}

	private void _0024zrA(BattleWinConditionState _1, bool _1)
	{
		BattleCamp param = (BattleCamp)_1.m_confInfo.Param1;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_compActorContainer._0024xUC(param, flag);
		_1.m_isMatch = (_1 ? (num >= _1.m_confInfo.Param2) : (num <= _1.m_confInfo.Param2));
	}

	private void _0024ZrA(BattleWinConditionState _1)
	{
		IEnumerable<BattleActorChar> enumerable = m_compActorContainer._0024pUC((BattleTeamType)_1.m_confInfo.Param1);
		RepeatedField<GridPosition> param = _1.m_confInfo.Param3;
		int num = 0;
		foreach (BattleActorChar actor in enumerable)
		{
			if (param.Exists((GridPosition gridPosition) => actor._0024lFC().m_x == gridPosition.X && actor._0024lFC().m_y == gridPosition.Y))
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

	private void _0024aRA(BattleWinConditionState _1)
	{
		BattleActorBase actor = m_compActorContainer._0024oUC(_1.m_confInfo.Param1);
		if (actor != null)
		{
			if (_1.m_confInfo.Param3.Exists((GridPosition gridPosition) => actor._0024lFC().m_x == gridPosition.X && actor._0024lFC().m_y == gridPosition.Y))
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024ARA(BattleWinConditionState _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024oUC(_1.m_confInfo.Param1);
		BattleActorBase battleActorBase2 = m_compActorContainer._0024oUC(_1.m_confInfo.Param2);
		if (battleActorBase != null && battleActorBase2 != null)
		{
			if (Grid2D._0024afb(battleActorBase._0024lFC(), battleActorBase2._0024lFC()) == 1)
			{
				_1.m_isMatch = true;
			}
			else
			{
				_1.m_isMatch = false;
			}
		}
	}

	private void _0024bRA(BattleWinConditionState _1, bool _1)
	{
		BattleTeamType param = (BattleTeamType)_1.m_confInfo.Param1;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		int num = m_owner._0024ZCd()._0024Qgd(param, flag);
		_1.m_isMatch = (_1 ? (num >= _1.m_confInfo.Param2) : (num <= _1.m_confInfo.Param2));
	}

	private void _0024BRA(BattleWinConditionState _1)
	{
		_1.m_isMatch = m_owner._0024ZCd()._0024Ugd(_1.m_confInfo.Param4, _1.m_confInfo.Param2);
	}

	private void _0024cRA(BattleWinConditionState _1, bool _1)
	{
		int num = 0;
		if (_1.m_confInfo.Param4.Count == 0)
		{
			num += m_owner._0024ZCd()._0024Wgd(0, _1.m_confInfo.Param1);
		}
		else
		{
			for (int i = 0; i < _1.m_confInfo.Param4.Count; i++)
			{
				num += m_owner._0024ZCd()._0024Wgd(_1.m_confInfo.Param4.get_Item(i), _1.m_confInfo.Param1);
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

	private void _0024CRA(BattleWinConditionState _1, bool _1)
	{
		int num = 0;
		for (int i = 0; i < _1.m_confInfo.Param4.Count; i++)
		{
			num += m_owner._0024ZCd()._0024Xgd(_1.m_confInfo.Param4.get_Item(i), _1.m_confInfo.Param1);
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

	private bool _0024dRA(BattleWinConditionState _1)
	{
		BattleWinConditionType winConditionType = _1.m_confInfo.WinConditionType;
		if ((uint)(winConditionType - 11) <= 2u || winConditionType == BattleWinConditionType.BattleWinConditionType_MonsterRefinerDead)
		{
			return false;
		}
		return true;
	}

	private void _0024DRA(BattleWinConditionState _1)
	{
		IEnumerable<BattleActorChar> enumerable = m_compActorContainer._0024pUC((BattleTeamType)_1.m_confInfo.Param1);
		RepeatedField<GridPosition> param = _1.m_confInfo.Param3;
		bool flag = _1.m_confInfo.Param4.Count > 0 && _1.m_confInfo.Param4.get_Item(0) == 1;
		bool isMatch = true;
		int num = 0;
		foreach (BattleActorChar actor in enumerable)
		{
			if (flag || (actor._0024ZfC() != BattleActorSourceType.Summon && actor._0024ZfC() != BattleActorSourceType.Event))
			{
				if (!param.Exists((GridPosition gridPosition) => actor._0024lFC().m_x == gridPosition.X && actor._0024lFC().m_y == gridPosition.Y))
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

	private void _0024eRA(BattleWinConditionState _1, BattleActorChar _1)
	{
		ControllerId controllerId = _1._0024UJC();
		if (m_compActorContainer._0024eUC(controllerId) == _1)
		{
			int num = (int)_1._0024gFC();
			if (_1.m_confInfo.Param1 == num)
			{
				_1.m_isMatch = true;
			}
		}
	}
}
