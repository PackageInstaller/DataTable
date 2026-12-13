using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventTrigger : BattleCompBase, IBattleCompEventTrigger, IBattleCompBase, IBattleEventProcessor
{
	private IBattleCompSceneActionHandler _0024oS;

	private IBattleCompEventPipe _0024OS;

	private IBattleCompStat _0024pS;

	private IBattleCompActorContainer _0024PS;

	private List<int> _0024qS = new List<int>();

	private readonly List<BattleEventTrigger> _0024QS = new List<BattleEventTrigger>();

	private readonly List<BattleEventTrigger> _0024rS = new List<BattleEventTrigger>();

	private readonly List<BattleEventTrigger> _0024RS = new List<BattleEventTrigger>();

	private Dictionary<int, bool> _0024sS = new Dictionary<int, bool>();

	private readonly Dictionary<int, int> _0024SS = new Dictionary<int, int>();

	public BattleCompEventTrigger(IBattleCompOwner _1, List<int> _1)
		: base(_1)
	{
		if (_1.Count > 0)
		{
			_0024qS.AddRange(_1);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		_0024oS = m_owner._0024TyC();
		_0024OS = m_owner._0024ryC();
		_0024pS = m_owner._0024XyC();
		_0024PS = m_owner._0024pyC();
		_0024sS.Clear();
		foreach (int item in _0024qS)
		{
			_0024ONA(item);
		}
		foreach (int battleEventTriggerInfo in m_compBasicCtx._0024hzc().BattleEventTriggerInfos)
		{
			_0024ONA(battleEventTriggerInfo);
		}
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_owner._0024tyC()._0024VwC().m_eventTriggerIds.AddRange(_0024qS);
		return true;
	}

	private void _0024ONA(int _1)
	{
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(_1);
		if (configDataBattleEventTriggerInfo != null)
		{
			BattleEventTrigger item = new BattleEventTrigger(configDataBattleEventTriggerInfo);
			_0024QS.Add(item);
		}
		else
		{
			DebugUtility._0024Pdb("BattleCompEventTrigger::AddEventTrigger fail eventTriggerInfo not exist triggerId:{0}", _1);
		}
	}

	private void _0024pNA(BattleEventTrigger _1)
	{
		m_owner._0024XyC()._0024sBd(_1._0024BYA());
		ConfigDataSceneActionGroup configDataSceneActionGroup = _1._0024pad(_0024sS, m_owner._0024nyC());
		if (configDataSceneActionGroup != null)
		{
			foreach (ConfigDataBattleSceneActionInfo triggerSceneAction in configDataSceneActionGroup.TriggerSceneActionList)
			{
				_0024oS._0024TwC(triggerSceneAction);
			}
			for (int i = 0; i < configDataSceneActionGroup.ConfigSceneActionGroup.ExcludeID.Count; i++)
			{
				if (!_0024sS.ContainsKey(configDataSceneActionGroup.ConfigSceneActionGroup.ExcludeID.get_Item(i)))
				{
					_0024sS.Add(configDataSceneActionGroup.ConfigSceneActionGroup.ExcludeID.get_Item(i), value: true);
				}
			}
		}
		_0024PNA(_1);
	}

	public void _0024iqC(BattleEvent _1)
	{
		bool flag = false;
		foreach (BattleEventTrigger item in _0024QS)
		{
			if (_0024rNA(item, _1))
			{
				_0024pNA(item);
				flag = true;
			}
		}
		foreach (BattleEventTrigger item2 in _0024rS)
		{
			if (_0024rNA(item2, _1))
			{
				_0024pNA(item2);
				flag = true;
			}
			else
			{
				_0024QS.Add(item2);
			}
		}
		_0024rS.Clear();
		if (flag)
		{
			foreach (BattleEventTrigger item3 in _0024QS)
			{
				if (_0024sNA(item3))
				{
					_0024pNA(item3);
				}
			}
		}
		_0024QNA();
	}

	public void _0024MTC(int _1)
	{
		foreach (BattleEventTrigger item in _0024QS)
		{
			if (item._0024BYA() == _1)
			{
				_0024pNA(item);
			}
		}
	}

	public void _0024nTC(BattleEventTrigger _1, bool _1 = true)
	{
		if (!_1)
		{
			_0024RS.Add(_1);
		}
		else if (!_0024RS.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1._0024BYA()) && !_0024QS.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1._0024BYA()))
		{
			_0024RS.Add(_1);
		}
	}

	public void _0024NTC(BattleEventTrigger _1, bool _1 = true)
	{
		if (!_1)
		{
			_0024rS.Add(_1);
		}
		else if (!_0024rS.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1._0024BYA()) && !_0024QS.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1._0024BYA()))
		{
			_0024rS.Add(_1);
		}
	}

	public void _0024oTC(int _1, bool _1)
	{
		List<BattleEventTrigger>[] array = new List<BattleEventTrigger>[3] { _0024QS, _0024rS, _0024RS };
		foreach (List<BattleEventTrigger> list in array)
		{
			if (_1)
			{
				list.RemoveAll((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1);
				continue;
			}
			int num = list.FindIndex((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1);
			if (num >= 0)
			{
				list.RemoveAt(num);
				break;
			}
		}
	}

	public void _0024OTC(int _1, BattleEventTriggerStatus _1)
	{
		_0024QS.Find((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1)?._0024eYA(_1);
	}

	public bool _0024pTC(int _1)
	{
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(_1);
		if (configDataBattleEventTriggerInfo == null)
		{
			DebugUtility._0024Pdb("CreateTriggerAndTriggerImm fail triggerInfo is null triggerId:{0}", _1);
			return false;
		}
		BattleEventTrigger battleEventTrigger = new BattleEventTrigger(configDataBattleEventTriggerInfo);
		_0024pNA(battleEventTrigger);
		return true;
	}

	public bool _0024PTC(int _1)
	{
		foreach (BattleEventTrigger item in _0024QS)
		{
			if (item != null && item._0024BYA() == _1 && item._0024bYA() == BattleEventTriggerStatus.Success)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024qTC(int _1)
	{
		_0024QS.Find((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024BYA() == _1)?._0024DYA();
	}

	private void _0024PNA(BattleEventTrigger _1)
	{
		_1._0024CYA();
		_0024qNA(_1._0024BYA());
		foreach (BattleActorChar item in _0024PS._0024NqC())
		{
			item._0024fEC(null, $"OnTriggerBeTriggered triggerId={_1._0024BYA()}");
		}
		if (BattleLogSetting._0024Ceb())
		{
			m_owner._0024RyC()._0024ZUC(_1._0024KYA());
		}
	}

	private void _0024qNA(int _1)
	{
		BattleEventTriggerBeTriggered battleEventTriggerBeTriggered = new BattleEventTriggerBeTriggered(_1);
		_0024EyA(battleEventTriggerBeTriggered);
	}

	private void _0024QNA()
	{
		if (_0024RS.Count > 0)
		{
			_0024QS.AddRange(_0024RS);
			_0024RS.Clear();
		}
	}

	private bool _0024rNA(BattleEventTrigger _1, BattleEvent _1)
	{
		if (_1._0024bYA() == BattleEventTriggerStatus.Fail)
		{
			return false;
		}
		if (_1._0024bYA() == BattleEventTriggerStatus.Success && !_1.m_triggerInfo.CanRepeat)
		{
			return false;
		}
		ConfigDataBattleEventTriggerInfo triggerInfo = _1.m_triggerInfo;
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnStart:
		{
			BattleEventOnBattleTurnStart battleEventOnBattleTurnStart = _1 as BattleEventOnBattleTurnStart;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TurnCount)
			{
				return _0024tNA(_1, battleEventOnBattleTurnStart.Turn);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleTurnStart)
			{
				return _0024tNA(_1, battleEventOnBattleTurnStart.Turn);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Delay)
			{
				return _0024RNA(_1, battleEventOnBattleTurnStart.Turn, 0);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024noA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountGreaterThan)
			{
				return _0024MoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneBattleCampCountGreaterThan && _1.m_triggerInfo.Param5.Count > 0 && _1.m_triggerInfo.Param5.Contains(1))
			{
				return _0024KoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThan)
			{
				return _0024FoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThan)
			{
				return _0024ioA(_1);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnBattleCampStart:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleCampStart)
			{
				BattleEventOnBattleCampStart battleEventOnBattleCampStart = _1 as BattleEventOnBattleCampStart;
				return _0024TNA(_1, battleEventOnBattleCampStart.Turn, battleEventOnBattleCampStart.Camp);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Delay)
			{
				BattleEventOnBattleCampStart battleEventOnBattleCampStart2 = _1 as BattleEventOnBattleCampStart;
				if (battleEventOnBattleCampStart2.Camp == BattleCamp.Attack)
				{
					return _0024RNA(_1, battleEventOnBattleCampStart2.Turn, 1);
				}
				if (battleEventOnBattleCampStart2.Camp == BattleCamp.Defend)
				{
					return _0024RNA(_1, battleEventOnBattleCampStart2.Turn, 2);
				}
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThanDefendTurn && (_1 as BattleEventOnBattleCampStart).Camp == BattleCamp.Defend)
			{
				return _0024FoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThanDefendTurn && (_1 as BattleEventOnBattleCampStart).Camp == BattleCamp.Defend)
			{
				return _0024ioA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_FacilityState)
			{
				return _0024toA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnBattleTurnEnd:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleTurnEnd)
			{
				BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd = _1 as BattleEventOnBattleTurnEnd;
				return _0024yNA(_1, battleEventOnBattleTurnEnd.Turn);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Delay)
			{
				BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd2 = _1 as BattleEventOnBattleTurnEnd;
				return _0024RNA(_1, battleEventOnBattleTurnEnd2.Turn, 3);
			}
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024noA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountGreaterThan)
			{
				return _0024MoA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
		{
			BattleEventOnActorOnHit obj2 = _1 as BattleEventOnActorOnHit;
			BattleActorChar actor2 = obj2.Actor;
			DamageInfo damageInfo = obj2.DamageInfo;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpLess)
			{
				return _0024uNA(_1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpPercentBetween)
			{
				return _0024vNA(_1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CriticalAttack)
			{
				return _0024VNA(_1, damageInfo);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterGetAttack)
			{
				return _0024wNA(_1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorGetAttack)
			{
				return _0024WNA(_1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorDamageGreaterThan)
			{
				return _0024xNA(_1, damageInfo);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnHeal:
		{
			BattleActorChar actor = (_1 as BattleEventOnActorOnHeal).Actor;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpPercentGreaterThan)
			{
				return _0024UNA(_1, actor);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpPercentBetween)
			{
				return _0024vNA(_1, actor);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = _1 as BattleEventOnActorDie;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorDie)
			{
				BattleActorChar deadActor = battleEventOnActorDie.DeadActor;
				return _0024YNA(_1, deadActor._0024EbC());
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorDieCount)
			{
				BattleActorChar deadActor2 = battleEventOnActorDie.DeadActor;
				return _0024zNA(_1, deadActor2._0024EbC());
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterKilledByCampCount)
			{
				BattleActorChar deadActor3 = battleEventOnActorDie.DeadActor;
				BattleActorChar attackActor = battleEventOnActorDie.AttackActor;
				return _0024ZNA(_1, deadActor3, attackActor);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamDie)
			{
				BattleActorChar deadActor4 = battleEventOnActorDie.DeadActor;
				return _0024aoA(_1, deadActor4._0024JbC());
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorKillActor)
			{
				if (battleEventOnActorDie.AttackActor == null)
				{
					return false;
				}
				int num2 = battleEventOnActorDie.DeadActor._0024EbC();
				int num3 = battleEventOnActorDie.AttackActor._0024EbC();
				return _0024AoA(_1, num2, num3);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorSkillByCamp)
			{
				int num4 = battleEventOnActorDie.DeadActor._0024EbC();
				BattleActorChar attackActor2 = battleEventOnActorDie.AttackActor;
				return _0024boA(_1, num4, attackActor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_KillCount)
			{
				return _0024LoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorCountLess)
			{
				return _0024moA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024noA(_1);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorMove:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_MultiActorReachPosition)
			{
				return _0024coA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorReachPosition)
			{
				if (triggerInfo.Param1.Count > 0)
				{
					int num = triggerInfo.Param1.get_Item(0);
					return _0024BoA(_1, num);
				}
				BattleTeamType battleTeamType = (BattleTeamType)triggerInfo.Param2.get_Item(0);
				return _0024CoA(_1, battleTeamType);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorNeighbor)
			{
				return _0024doA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_EnemyNear)
			{
				return _0024DoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountGreaterThan)
			{
				return _0024EoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountLessThan)
			{
				return _0024foA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneBattleCampCountGreaterThan && (_1.m_triggerInfo.Param5.Count == 0 || (_1.m_triggerInfo.Param5.Count > 0 && _1.m_triggerInfo.Param5.Contains(0))))
			{
				return _0024KoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_EnterAlertRange)
			{
				BattleEventOnActorMove battleEventOnActorMove = _1 as BattleEventOnActorMove;
				return _0024eoA(_1, battleEventOnActorMove.Actor);
			}
			break;
		case BattleEventType.BattleEventType_OnWin:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Win)
			{
				return _1._0024FYA() == BattleEventType.BattleEventType_OnWin;
			}
			break;
		case BattleEventType.BattleEventType_OnLose:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Lose)
			{
				return _1._0024FYA() == BattleEventType.BattleEventType_OnLose;
			}
			break;
		case BattleEventType.BattleEventType_FacilitieTrigger:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_FacilitieTrigger)
			{
				BattleEventFacilitieTrigger obj = _1 as BattleEventFacilitieTrigger;
				int actorId = obj.ActorId;
				int state = obj.State;
				return _0024loA(_1, actorId, state);
			}
			if (_0024GoA(_1) && _1 is BattleEventFacilitieTrigger { State: >0 } battleEventFacilitieTrigger)
			{
				return _0024goA(_1, _0024PS._0024LqC(battleEventFacilitieTrigger.ActorId));
			}
			break;
		case BattleEventType.BattleEventType_ChooseDialogConfirm:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_DialogChooseConfirm)
			{
				int chooseItemId = (_1 as BattleEventChooseDialogConfirm).ChooseItemId;
				return _0024ooA(_1, chooseItemId);
			}
			break;
		case BattleEventType.BattleEventType_SceneActionEnd:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorCountLess)
			{
				return _0024moA(_1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountGreaterThan)
			{
				return _0024EoA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountGreaterThan)
			{
				return _0024MoA(_1);
			}
			if (_0024GoA(_1))
			{
				return _0024goA(_1, (_1 as BattleEventOnActorEnterBattle)?.Actor, _1: true);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountLessThan)
			{
				return _0024foA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024noA(_1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_WeatherBufEnd)
			{
				BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle = _1 as BattleEventOnActorLeaveBattle;
				return _0024NoA(_1, battleEventOnActorLeaveBattle.Actor);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorCountLess && _1.m_triggerInfo.Param4.Count > 0 && _1.m_triggerInfo.Param4.get_Item(0) > 0)
			{
				return _0024moA(_1);
			}
			if (_0024GoA(_1))
			{
				return _0024goA(_1, (_1 as BattleEventOnActorLeaveBattle)?.Actor);
			}
			break;
		case BattleEventType.BattleEventType_UseSkill:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorUseSkill)
			{
				return _0024OoA(_1, _1 as BattleEventOnActorUseSkill);
			}
			break;
		case BattleEventType.BattleEventType_BufAttach:
			if (!(_1 is BattleEventBufAttach battleEventBufAttach))
			{
				return false;
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorGetBuff)
			{
				return _0024poA(_1, battleEventBufAttach.ActorId, battleEventBufAttach.BufId);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamTypeGetBuff)
			{
				return _0024PoA(_1, battleEventBufAttach.ActorId, battleEventBufAttach.BufId);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamTypeGetBuffAccumu)
			{
				return _0024qoA(_1, battleEventBufAttach);
			}
			break;
		case BattleEventType.BattleEventType_BufDetach:
			if (!(_1 is BattleEventBufDetach battleEventBufDetach))
			{
				return false;
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorGetBuff)
			{
				return _0024QoA(_1, battleEventBufDetach.ActorId, battleEventBufDetach.BufId);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamTypeGetBuff)
			{
				return _0024roA(_1, battleEventBufDetach.ActorId, battleEventBufDetach.BufId);
			}
			break;
		case BattleEventType.BattleEventType_OnActorChangeCamp:
			if (_0024GoA(_1))
			{
				return _0024goA(_1, (_1 as BattleEventOnActorChangeCamp)?.Actor);
			}
			break;
		case BattleEventType.BattleEventType_OnBattleCtxTempParamSet:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleCtxTempParamCompare)
			{
				return _0024RoA(_1, _1 as BattleEventOnBattleCtxTempParamSet);
			}
			break;
		case BattleEventType.BattleEventType_OnBossLoseHpPoint:
			return triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BossLoseHpPoint;
		case BattleEventType.BattleEventType_ChangeMoralePoint:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_MoralePointCompare)
			{
				return _0024soA(_1, _1 as BattleEventChangeMoralePoint);
			}
			break;
		}
		return false;
	}

	private bool _0024RNA(BattleEventTrigger _1, int _1, int _1)
	{
		if (!(_1 is DelayBattleEventTrigger delayBattleEventTrigger))
		{
			return false;
		}
		if (delayBattleEventTrigger.TriggerTurn != _1)
		{
			return false;
		}
		if (_1 != delayBattleEventTrigger.TriggerTimePoint)
		{
			return false;
		}
		return true;
	}

	private bool _0024sNA(BattleEventTrigger _1)
	{
		if (_1._0024bYA() == BattleEventTriggerStatus.Fail)
		{
			return false;
		}
		if (_1._0024bYA() == BattleEventTriggerStatus.Success && !_1.m_triggerInfo.CanRepeat)
		{
			return false;
		}
		if (_1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_MultiTrigger)
		{
			return _0024SNA(_1);
		}
		return false;
	}

	private bool _0024SNA(BattleEventTrigger _1)
	{
		if (_1.m_triggerInfo.Param2.Count == 0 || _1.m_triggerInfo.Param2.get_Item(0) == 0)
		{
			foreach (int item in _1.m_triggerInfo.Param1)
			{
				if (m_owner._0024XyC()._0024tBd(item) <= 0)
				{
					return false;
				}
			}
		}
		else
		{
			int num = 0;
			foreach (int item2 in _1.m_triggerInfo.Param1)
			{
				if (m_owner._0024XyC()._0024tBd(item2) > 0)
				{
					num++;
				}
			}
			if (num < _1.m_triggerInfo.Param2.get_Item(0))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024tNA(BattleEventTrigger _1, int _1)
	{
		return _1.m_triggerInfo.Param1.get_Item(0) == _1;
	}

	private bool _0024TNA(BattleEventTrigger _1, int _1, BattleCamp _1)
	{
		if (_1.m_triggerInfo.Param1.get_Item(0) == _1)
		{
			return _1.m_triggerInfo.Param2.get_Item(0) == (int)_1;
		}
		return false;
	}

	private bool _0024uNA(BattleEventTrigger _1, BattleActorChar _1)
	{
		if (_1.m_triggerInfo.Param1.Count > 0)
		{
			int num = _1.m_triggerInfo.Param1.get_Item(0);
			if (num == _1._0024EbC())
			{
				if (_1.m_triggerInfo.Param5.Count > 0 && _1.m_triggerInfo.Param5.get_Item(0) == 1 && _0024PS._0024LqC(num) != _1)
				{
					return false;
				}
				return _1.GetHpPercent() <= _1.m_triggerInfo.Param2.get_Item(0);
			}
		}
		else if (_1.m_triggerInfo.Param4.Count > 0)
		{
			RepeatedField<int> param = _1.m_triggerInfo.Param4;
			if (_1 != null && param.Count > 0)
			{
				bool flag = false;
				foreach (ActorBufBase item in _1._0024uBC())
				{
					if (param.Contains(item._0024wK()))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return _1.GetHpPercent() <= _1.m_triggerInfo.Param2.get_Item(0);
				}
			}
		}
		return false;
	}

	private bool _0024UNA(BattleEventTrigger _1, BattleActorChar _1)
	{
		if (_1.m_triggerInfo.Param1.Count > 0)
		{
			int num = _1.m_triggerInfo.Param1.get_Item(0);
			if (num == _1._0024EbC())
			{
				BattleActorBase battleActorBase = m_owner._0024pyC()._0024LqC(num);
				if (battleActorBase != null)
				{
					return battleActorBase.GetHpPercent() >= _1.m_triggerInfo.Param2.get_Item(0);
				}
			}
		}
		return false;
	}

	private bool _0024vNA(BattleEventTrigger _1, BattleActorChar _1)
	{
		if (_1.m_triggerInfo.Param1.Count > 0)
		{
			int num = _1.m_triggerInfo.Param1.get_Item(0);
			if (num == _1._0024EbC())
			{
				BattleActorBase battleActorBase = m_owner._0024pyC()._0024LqC(num);
				if (battleActorBase != null)
				{
					if (battleActorBase.GetHpPercent() >= _1.m_triggerInfo.Param2.get_Item(0))
					{
						return battleActorBase.GetHpPercent() <= _1.m_triggerInfo.Param4.get_Item(0);
					}
					return false;
				}
			}
		}
		return false;
	}

	private bool _0024VNA(BattleEventTrigger _1, DamageInfo _1)
	{
		if ((_1.m_damageFlag & 1) == 0)
		{
			return false;
		}
		if (!(_1.m_srcActor is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (_1.m_triggerInfo.Param1.Contains(battleActorChar._0024EbC()))
		{
			return true;
		}
		if (_1.m_triggerInfo.Param2.Contains(battleActorChar._0024JbC()))
		{
			return true;
		}
		return false;
	}

	private bool _0024wNA(BattleEventTrigger _1, BattleActorChar _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param2;
		int num = _1.m_triggerInfo.Param4.get_Item(0);
		if (num == 0)
		{
			return false;
		}
		if (!param.Contains(_1._0024UbC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorOnHitInfo item in _0024pS._0024Fcd())
		{
			DamageInfo damageInfo = item.m_damageInfo;
			BattleActorBase destActor = damageInfo.m_destActor;
			if (!param.Contains(destActor._0024UbC()))
			{
				continue;
			}
			BattleActorBase srcActor = damageInfo.m_srcActor;
			if (param2.Count <= 0 || param2.Contains(srcActor._0024UbC()))
			{
				if (_0024XNA(damageInfo))
				{
					num2++;
				}
				if (num2 >= num)
				{
					return true;
				}
			}
		}
		return num2 >= num;
	}

	private bool _0024WNA(BattleEventTrigger _1, BattleActorChar _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param2;
		int num = _1.m_triggerInfo.Param4.get_Item(0);
		if (num == 0)
		{
			return false;
		}
		if (!param.Contains(_1._0024EbC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorOnHitInfo item in _0024pS._0024Fcd())
		{
			DamageInfo damageInfo = item.m_damageInfo;
			BattleActorBase destActor = damageInfo.m_destActor;
			if (!param.Contains(destActor._0024EbC()))
			{
				continue;
			}
			BattleActorBase srcActor = damageInfo.m_srcActor;
			if (param2.Count <= 0 || param2.Contains(srcActor._0024EbC()))
			{
				if (_0024XNA(damageInfo))
				{
					num2++;
				}
				if (num2 >= num)
				{
					return true;
				}
			}
		}
		return num2 >= num;
	}

	private bool _0024xNA(BattleEventTrigger _1, DamageInfo _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param2;
		if (param.Count == 0 || param.get_Item(0) <= 0)
		{
			return false;
		}
		if (_1.m_destActor == null)
		{
			return false;
		}
		bool flag = false;
		foreach (int item in param)
		{
			if (_1.m_destActor._0024QBC(item) != null)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		RepeatedField<int> param2 = _1.m_triggerInfo.Param1;
		if (param2.Count > 0 && param.get_Item(0) > 0)
		{
			if (_1.m_srcActor == null)
			{
				return false;
			}
			bool flag2 = false;
			foreach (int item2 in param2)
			{
				if (_1.m_srcActor._0024QBC(item2) != null)
				{
					flag2 = true;
					break;
				}
			}
			if (!flag2)
			{
				return false;
			}
		}
		RepeatedField<int> param3 = _1.m_triggerInfo.Param4;
		if (param3.Count == 0)
		{
			return true;
		}
		int num = param3.get_Item(0);
		int key = _1._0024BYA();
		int value = 0;
		_0024SS.TryGetValue(key, out value);
		value += _1.AllDamage;
		_0024SS.set_Item(key, value);
		return value >= num;
	}

	private bool _0024XNA(DamageInfo _1)
	{
		if (_1.m_isFromGuardAttack)
		{
			return true;
		}
		if (_1.m_isFromCooperate)
		{
			return true;
		}
		if (!_1.m_isFromActiveSkill)
		{
			return false;
		}
		if ((_1.m_damageFlag & 2) != 0 || (_1.m_damageFlag & 4) != 0 || (_1.m_damageFlag & 0x20) == 0)
		{
			return false;
		}
		return true;
	}

	private bool _0024yNA(BattleEventTrigger _1, int _1)
	{
		return _1.m_triggerInfo.Param1.get_Item(0) == _1;
	}

	private bool _0024YNA(BattleEventTrigger _1, int _1)
	{
		return _1.m_triggerInfo.Param1.get_Item(0) == _1;
	}

	private bool _0024zNA(BattleEventTrigger _1, int _1)
	{
		int num = 0;
		foreach (int item in _1.m_triggerInfo.Param1)
		{
			if (_0024pS._0024rBd(item))
			{
				num++;
				if (num >= _1.m_triggerInfo.Param2.get_Item(0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024ZNA(BattleEventTrigger _1, BattleActorChar _1, BattleActorChar _1)
	{
		if (_1 == null || _1 is BattleActorGroundBuf || _1 is BattleActorWeatherBuf || _1 is BattleActorEnclosureBuf || _1 is BattleActorFacilitie)
		{
			return false;
		}
		return _0024pS._0024NBd(_1.m_triggerInfo.Param1.get_Item(0), _1.m_triggerInfo.Param2) >= _1.m_triggerInfo.Param4.get_Item(0);
	}

	private bool _0024aoA(BattleEventTrigger _1, int _1)
	{
		if (_1.m_triggerInfo.Param1.get_Item(0) != _1)
		{
			return false;
		}
		BattleTeamBase battleTeamBase = m_owner._0024pyC()._0024JqC(_1);
		if (battleTeamBase == null)
		{
			return true;
		}
		foreach (BattleActorBase item in battleTeamBase._0024MHA())
		{
			if (item._0024ebC() != BattleActorType.Facilitie && item._0024ebC() != BattleActorType.FaBao && !item._0024QbC())
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024AoA(BattleEventTrigger _1, int _1, int _1)
	{
		if (_1.m_triggerInfo.Param1.get_Item(0) == _1)
		{
			return _1.m_triggerInfo.Param2.get_Item(0) == _1;
		}
		return false;
	}

	private bool _0024boA(BattleEventTrigger _1, int _1, BattleActorChar _1)
	{
		if (_1 == null || _1 is BattleActorGroundBuf || _1 is BattleActorWeatherBuf || _1 is BattleActorEnclosureBuf || _1 is BattleActorFacilitie)
		{
			return false;
		}
		if (_1.m_triggerInfo.Param1.get_Item(0) == _1)
		{
			return _1.m_triggerInfo.Param2.get_Item(0) == (int)BattleCampHelper._0024zDb(_1._0024kbC());
		}
		return false;
	}

	private bool _0024BoA(BattleEventTrigger _1, int _1)
	{
		RepeatedField<GridPosition> param = _1.m_triggerInfo.Param3;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param4;
		BattleActorBase actor = m_owner._0024pyC()._0024LqC(_1);
		if (actor != null)
		{
			if (param2.Count > 0)
			{
				bool flag = false;
				foreach (ActorBufBase item in actor._0024uBC())
				{
					if (param2.Contains(item._0024wK()))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					return false;
				}
			}
			return param.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024pbC().m_x && gridPosition.Y == actor._0024pbC().m_y);
		}
		return false;
	}

	private bool _0024coA(BattleEventTrigger _1)
	{
		ConfigDataBattleEventTriggerInfo triggerInfo = _1.m_triggerInfo;
		if (triggerInfo.Param5.Count != 2)
		{
			return false;
		}
		int num = 0;
		if (triggerInfo.Param1.Count > 0)
		{
			foreach (int item in triggerInfo.Param1.Distinct())
			{
				if (_0024BoA(_1, item))
				{
					num++;
				}
			}
		}
		else
		{
			if (triggerInfo.Param2.Count != 1)
			{
				return false;
			}
			if (!Enum.IsDefined(typeof(BattleTeamType), triggerInfo.Param2.get_Item(0)))
			{
				return false;
			}
			IEnumerable<BattleActorChar> enumerable = _0024PS._0024MqC((BattleTeamType)triggerInfo.Param2.get_Item(0));
			if (enumerable != null)
			{
				foreach (BattleActorChar item2 in enumerable)
				{
					if (_0024BoA(_1, item2._0024EbC()))
					{
						num++;
					}
				}
			}
		}
		return _0024SoA(triggerInfo.Param5.get_Item(0), num, triggerInfo.Param5.get_Item(1));
	}

	private bool _0024CoA(BattleEventTrigger _1, BattleTeamType _1)
	{
		IEnumerable<BattleActorChar> enumerable = m_owner._0024pyC()._0024MqC(_1);
		if (enumerable != null)
		{
			foreach (BattleActorChar item in enumerable)
			{
				if (_0024BoA(_1, item._0024EbC()))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024doA(BattleEventTrigger _1)
	{
		if (_1.m_triggerInfo.Param1.Count <= 0 || _1.m_triggerInfo.Param2.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < _1.m_triggerInfo.Param1.Count; i++)
		{
			int num = _1.m_triggerInfo.Param1.get_Item(i);
			BattleActorBase battleActorBase = m_owner._0024pyC()._0024LqC(num);
			if (battleActorBase == null)
			{
				continue;
			}
			for (int j = 0; j < _1.m_triggerInfo.Param2.Count; j++)
			{
				int num2 = _1.m_triggerInfo.Param2.get_Item(j);
				BattleActorBase battleActorBase2 = m_owner._0024pyC()._0024LqC(num2);
				if (battleActorBase2 != null && Grid2D._0024YEb(battleActorBase._0024pbC(), battleActorBase2._0024pbC()) == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024DoA(BattleEventTrigger _1)
	{
		int num = _1.m_triggerInfo.Param1.get_Item(0);
		int num2 = _1.m_triggerInfo.Param2.get_Item(0);
		BattleActorBase battleActorBase = _0024PS._0024LqC(num);
		if (battleActorBase == null)
		{
			return false;
		}
		foreach (BattleActorChar item in _0024PS._0024NqC())
		{
			if (!BattleTeamTypeRelationship._0024FyA(item, battleActorBase) && Grid2D._0024YEb(item._0024pbC(), battleActorBase._0024pbC()) <= num2)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024eoA(BattleEventTrigger _1, BattleActorChar _1)
	{
		if (_1._0024QbC())
		{
			return false;
		}
		RepeatedField<int> param = _1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param2;
		RepeatedField<int> param3 = _1.m_triggerInfo.Param4;
		RepeatedField<int> param4 = _1.m_triggerInfo.Param5;
		bool flag = false;
		if (param.Count > 0)
		{
			flag = param.Contains(_1._0024EbC());
		}
		else if (param2.Count > 0)
		{
			flag = param2.Contains(_1._0024JbC());
		}
		if (flag && _1._0024MbC())
		{
			return false;
		}
		bool flag2 = false;
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (param3.Count > 0)
		{
			flag2 = param3.Contains(_1._0024EbC());
			foreach (int item in param3)
			{
				BattleActorChar battleActorChar = _0024PS._0024mqC(item);
				if (battleActorChar != null && !battleActorChar._0024QbC())
				{
					list.Add(battleActorChar);
				}
			}
		}
		else if (param4.Count > 0)
		{
			flag2 = param4.Contains(_1._0024JbC());
			foreach (int item2 in param4)
			{
				BattleTeamBase battleTeamBase = _0024PS._0024JqC(item2);
				if (battleTeamBase == null)
				{
					continue;
				}
				foreach (BattleActorBase item3 in battleTeamBase._0024MHA())
				{
					if (item3 is BattleActorChar battleActorChar2 && !battleActorChar2._0024QbC())
					{
						list.Add(battleActorChar2);
					}
				}
			}
		}
		if (flag)
		{
			foreach (BattleActorChar item4 in list)
			{
				foreach (BattleGridInfo4Attack item5 in item4._0024mEC())
				{
					if (item5.m_attackable && item5.m_battleGrid._0024jH()._0024EbC() == _1._0024EbC())
					{
						return true;
					}
				}
			}
		}
		else if (flag2)
		{
			foreach (BattleGridInfo4Attack item6 in _1._0024mEC())
			{
				if (item6.m_attackable)
				{
					BattleActorChar battleActorChar3 = item6.m_battleGrid._0024jH();
					if (param.Count > 0)
					{
						return param.Contains(battleActorChar3._0024EbC());
					}
					if (param2.Count > 0)
					{
						return param2.Contains(battleActorChar3._0024JbC());
					}
				}
			}
		}
		return false;
	}

	private bool _0024EoA(BattleEventTrigger _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param2;
		RepeatedField<GridPosition> param2 = _1.m_triggerInfo.Param3;
		int num = 0;
		if (param.Count > 0)
		{
			foreach (int item in param)
			{
				BattleActorChar actor = _0024PS._0024mqC(item);
				if (actor != null && !actor._0024QbC() && !actor._0024sEC() && param2.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024pbC().m_x && gridPosition.Y == actor._0024pbC().m_y))
				{
					num++;
					if (num >= _1.m_triggerInfo.Param1.get_Item(0))
					{
						return true;
					}
				}
			}
		}
		else
		{
			BattleCamp battleCamp = BattleCamp.Attack;
			if (_1.m_triggerInfo.Param4.Count > 0)
			{
				battleCamp = (BattleCamp)_1.m_triggerInfo.Param4.get_Item(0);
			}
			foreach (GridPosition item2 in param2)
			{
				BattleActorChar battleActorChar = _0024PS._0024RqC(new Grid2D(item2.X, item2.Y));
				if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC() && ((battleActorChar._0024kbC()._0024GyA() && battleCamp == BattleCamp.Attack) || (battleActorChar._0024kbC()._0024hyA() && battleCamp == BattleCamp.Defend) || battleCamp == BattleCamp.All))
				{
					num++;
					if (num >= _1.m_triggerInfo.Param1.get_Item(0))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool _0024foA(BattleEventTrigger _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param2;
		RepeatedField<GridPosition> param2 = _1.m_triggerInfo.Param3;
		int num = 0;
		if (param.Count != 0)
		{
			foreach (int item in param)
			{
				BattleActorChar actor = _0024PS._0024mqC(item);
				if (actor != null && !actor._0024QbC() && !actor._0024sEC() && param2.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024pbC().m_x && gridPosition.Y == actor._0024pbC().m_y))
				{
					num++;
				}
			}
		}
		else
		{
			BattleCamp battleCamp = BattleCamp.Attack;
			if (_1.m_triggerInfo.Param4.Count > 0)
			{
				battleCamp = (BattleCamp)_1.m_triggerInfo.Param4.get_Item(0);
			}
			foreach (GridPosition item2 in param2)
			{
				BattleActorChar battleActorChar = _0024PS._0024RqC(new Grid2D(item2.X, item2.Y));
				if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC() && ((battleActorChar._0024kbC()._0024GyA() && battleCamp == BattleCamp.Attack) || (battleActorChar._0024kbC()._0024hyA() && battleCamp == BattleCamp.Defend) || battleCamp == BattleCamp.All))
				{
					num++;
				}
			}
		}
		return num <= _1.m_triggerInfo.Param1.get_Item(0);
	}

	private bool _0024FoA(BattleEventTrigger _1)
	{
		return _0024IoA(_1.m_triggerInfo.Param2, _1.m_triggerInfo.Param3, _1.m_triggerInfo.Param4, _1.m_triggerInfo.Param5.get_Item(0)) >= _1.m_triggerInfo.Param1.get_Item(0);
	}

	private bool _0024goA(BattleEventTrigger _1, BattleActorBase _1, bool _1 = false)
	{
		if (!_0024GoA(_1))
		{
			return false;
		}
		if (!_0024hoA(_1, _1))
		{
			return false;
		}
		if (_1 && _0024HoA(_1))
		{
			return false;
		}
		if (_1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThanV2)
		{
			return _0024FoA(_1);
		}
		if (_1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThanV2)
		{
			return _0024ioA(_1);
		}
		return false;
	}

	private bool _0024GoA(BattleEventTrigger _1)
	{
		if (_1.m_triggerInfo.TriggerType != BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThanV2)
		{
			return _1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThanV2;
		}
		return true;
	}

	private bool _0024hoA(BattleEventTrigger _1, BattleActorBase _1)
	{
		if (_1 == null || _1.m_triggerInfo.Param5.Count == 0)
		{
			return false;
		}
		return _1.m_triggerInfo.Param5.get_Item(0) switch
		{
			1 => _1 is BattleActorGroundBuf, 
			2 => _1 is BattleActorFacilitie, 
			_ => false, 
		};
	}

	private bool _0024HoA(BattleActorBase _1)
	{
		BattleActorSourceType battleActorSourceType = _1._0024DbC();
		if (battleActorSourceType != BattleActorSourceType.Init)
		{
			return battleActorSourceType == BattleActorSourceType.Formation;
		}
		return true;
	}

	private bool _0024ioA(BattleEventTrigger _1)
	{
		return _0024IoA(_1.m_triggerInfo.Param2, _1.m_triggerInfo.Param3, _1.m_triggerInfo.Param4, _1.m_triggerInfo.Param5.get_Item(0)) <= _1.m_triggerInfo.Param1.get_Item(0);
	}

	private int _0024IoA(List<int> _1, List<GridPosition> _1, List<int> _1, int _1)
	{
		int result = 0;
		int count = _1.Count;
		int count2 = _1.Count;
		if (count == 0 && count2 == 0)
		{
			result = _0024koA(_1, _1);
		}
		else if (count > 0 && count2 == 0)
		{
			result = _0024joA(_1, _1, _1);
		}
		else if (count == 0 && count2 > 0)
		{
			result = _0024JoA(_1, _1, _1);
		}
		return result;
	}

	private int _0024joA(List<int> _1, List<GridPosition> _1, int _1)
	{
		int num = 0;
		foreach (BattleActorChar item in _0024PS._0024oqC())
		{
			BattleActorBase actor = null;
			switch (_1)
			{
			case 1:
			{
				actor = item as BattleActorGroundBuf;
				if (actor == null)
				{
					continue;
				}
				int iD2 = (item as BattleActorGroundBuf).Config.ID;
				if (!_1.Contains(iD2))
				{
					continue;
				}
				break;
			}
			case 2:
			{
				actor = item as BattleActorFacilitie;
				if (actor == null)
				{
					continue;
				}
				int iD = (item as BattleActorFacilitie).Config.ID;
				if (!_1.Contains(iD))
				{
					continue;
				}
				break;
			}
			}
			if (actor != null)
			{
				if (_1.Count == 0)
				{
					num++;
				}
				else if (_1.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024pbC().m_x && gridPosition.Y == actor._0024pbC().m_y))
				{
					num++;
				}
			}
		}
		return num;
	}

	private int _0024JoA(List<int> _1, List<GridPosition> _1, int _1)
	{
		int num = 0;
		BattleCamp battleCamp = BattleCamp.Attack;
		if (_1.Count > 0)
		{
			battleCamp = (BattleCamp)_1.get_Item(0);
		}
		foreach (BattleActorChar item in _0024PS._0024oqC())
		{
			if ((battleCamp == BattleCamp.Attack && !item._0024kbC()._0024GyA()) || (battleCamp == BattleCamp.Defend && !item._0024kbC()._0024hyA()))
			{
				continue;
			}
			BattleActorBase actor = null;
			switch (_1)
			{
			case 1:
				actor = item as BattleActorGroundBuf;
				break;
			case 2:
				actor = item as BattleActorFacilitie;
				break;
			}
			if (actor != null)
			{
				if (_1.Count == 0)
				{
					num++;
				}
				else if (_1.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024pbC().m_x && gridPosition.Y == actor._0024pbC().m_y))
				{
					num++;
				}
			}
		}
		return num;
	}

	private int _0024koA(List<GridPosition> _1, int _1)
	{
		int num = 0;
		foreach (BattleActorChar item in _0024PS._0024oqC())
		{
			BattleActorBase actor = null;
			switch (_1)
			{
			case 1:
				actor = item as BattleActorGroundBuf;
				if (actor == null)
				{
					continue;
				}
				break;
			case 2:
				actor = item as BattleActorFacilitie;
				if (actor == null)
				{
					continue;
				}
				break;
			}
			if (actor != null)
			{
				if (_1.Count == 0)
				{
					num++;
				}
				else if (_1.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024pbC().m_x && gridPosition.Y == actor._0024pbC().m_y))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024KoA(BattleEventTrigger _1)
	{
		if (_1.m_triggerInfo.Param1.Count == 0)
		{
			return false;
		}
		if (_1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		BattleCamp battleCamp = (BattleCamp)_1.m_triggerInfo.Param1.get_Item(0);
		BattleCamp battleCamp2 = (BattleCamp)_1.m_triggerInfo.Param2.get_Item(0);
		RepeatedField<GridPosition> param = _1.m_triggerInfo.Param3;
		int num = 0;
		int num2 = 0;
		foreach (GridPosition item in param)
		{
			BattleActorChar battleActorChar = _0024PS._0024RqC(new Grid2D(item.X, item.Y));
			if (battleActorChar != null)
			{
				if (battleActorChar._0024KbC()._0024QHA() == battleCamp)
				{
					num++;
				}
				else if (battleActorChar._0024KbC()._0024QHA() == battleCamp2)
				{
					num2++;
				}
			}
		}
		return num > num2;
	}

	private bool _0024loA(BattleEventTrigger _1, int _1, int _1)
	{
		if (_1.m_triggerInfo.Param1.Count == 0)
		{
			return false;
		}
		if (_1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		if (_1 == _1.m_triggerInfo.Param1.get_Item(0))
		{
			return _1 == _1.m_triggerInfo.Param2.get_Item(0);
		}
		return false;
	}

	private bool _0024LoA(BattleEventTrigger _1)
	{
		if (_1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		int num = _1.m_triggerInfo.Param2.get_Item(0);
		bool flag = false;
		if (_1.m_triggerInfo.Param2.Count > 1)
		{
			flag = _1.m_triggerInfo.Param2.get_Item(1) != 0;
		}
		return m_owner._0024XyC()._0024WBd(_1.m_triggerInfo.Param1.ToList(), flag) >= num;
	}

	private bool _0024moA(BattleEventTrigger _1)
	{
		if (_1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		int num = _1.m_triggerInfo.Param2.get_Item(0);
		if (_1.m_triggerInfo.Param1.Count == 0)
		{
			return m_owner._0024pyC()._0024MqC(BattleTeamType.TeamB).Count((BattleActorChar battleActorChar2) => !battleActorChar2._0024QbC() && !battleActorChar2._0024sEC()) + m_owner._0024pyC()._0024MqC(BattleTeamType.TeamBNpc).Count((BattleActorChar battleActorChar2) => !battleActorChar2._0024QbC() && !battleActorChar2._0024sEC()) < num;
		}
		int num2 = 0;
		for (int num3 = 0; num3 < _1.m_triggerInfo.Param1.Count; num3++)
		{
			BattleActorChar battleActorChar = m_owner._0024pyC()._0024mqC(_1.m_triggerInfo.Param1.get_Item(num3));
			if (battleActorChar != null && !battleActorChar._0024QbC() && !battleActorChar._0024sEC())
			{
				num2++;
			}
		}
		return num2 < num;
	}

	private bool _0024MoA(BattleEventTrigger _1)
	{
		int num = _1.m_triggerInfo.Param1.get_Item(0);
		RepeatedField<int> param = _1.m_triggerInfo.Param2;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param4;
		int num2 = 0;
		foreach (BattleActorChar item in _0024PS._0024NqC())
		{
			if (!item._0024QbC() && !item._0024sEC() && param.Contains(item._0024QeC()) && param2.Contains((int)item._0024kbC()))
			{
				num2++;
			}
		}
		return num2 >= num;
	}

	private bool _0024noA(BattleEventTrigger _1)
	{
		int num = _1.m_triggerInfo.Param1.get_Item(0);
		RepeatedField<int> param = _1.m_triggerInfo.Param2;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param4;
		int num2 = 0;
		foreach (BattleActorChar item in _0024PS._0024NqC())
		{
			if (!item._0024QbC() && !item._0024sEC() && param.Contains(item._0024QeC()) && param2.Contains((int)item._0024kbC()))
			{
				num2++;
			}
		}
		return num2 <= num;
	}

	private bool _0024NoA(BattleEventTrigger _1, BattleActorChar _1)
	{
		if (!(_1 is BattleActorWeatherBuf battleActorWeatherBuf))
		{
			return false;
		}
		if (!_1.m_triggerInfo.Param1.Contains(battleActorWeatherBuf.Config.ID))
		{
			return false;
		}
		if (_1.m_triggerInfo.Param2.Count > 0 && !_1.m_triggerInfo.Param2.Contains((int)_1._0024kbC()))
		{
			return false;
		}
		return true;
	}

	private bool _0024ooA(BattleEventTrigger _1, int _1)
	{
		return _1.m_triggerInfo.Param1.get_Item(0) == _1;
	}

	private bool _0024OoA(BattleEventTrigger _1, BattleEventOnActorUseSkill _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = 0;
		BattleTeamType battleTeamType = BattleTeamType.Invalid;
		if (_1.m_triggerInfo.Param1.Count > 0)
		{
			num = _1.m_triggerInfo.Param1.get_Item(0);
		}
		if (_1.m_triggerInfo.Param2.Count > 0)
		{
			battleTeamType = (BattleTeamType)_1.m_triggerInfo.Param2.get_Item(0);
		}
		int num2 = 0;
		if (_1.m_triggerInfo.Param4.Count > 0)
		{
			num2 = _1.m_triggerInfo.Param4.get_Item(0);
		}
		if (num > 0)
		{
			if (_1.Actor == null)
			{
				return false;
			}
			if (_1.Actor._0024EbC() != num)
			{
				return false;
			}
		}
		else if (battleTeamType != BattleTeamType.Invalid)
		{
			if (_1.Actor == null)
			{
				return false;
			}
			if (_1.Actor._0024kbC() != battleTeamType)
			{
				return false;
			}
		}
		if (num2 <= 0)
		{
			return true;
		}
		return num2 == _1.SkillId;
	}

	private bool _0024poA(BattleEventTrigger _1, int _1, int _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param2;
		int num = _1.m_triggerInfo.Param4.get_Item(0);
		int count = _1.m_triggerInfo.Param5.Count;
		foreach (int item in _1.m_triggerInfo.Param5)
		{
			if (item == 0)
			{
				return false;
			}
		}
		if (!param2.Contains(_1))
		{
			return false;
		}
		if (!param.Contains(_1))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024PS._0024oqC())
		{
			if (!param.Contains(item2._0024EbC()) || item2._0024QbC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int num3 = param2.get_Item(i);
				ActorBufBase actorBufBase = item2._0024QBC(num3);
				if (actorBufBase == null)
				{
					flag = false;
					break;
				}
				if (i < count)
				{
					int num4 = _1.m_triggerInfo.Param5.get_Item(i);
					if (actorBufBase._0024xK() < num4)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				num2++;
			}
		}
		return num2 >= num;
	}

	private bool _0024PoA(BattleEventTrigger _1, int _1, int _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param2;
		int num = _1.m_triggerInfo.Param4.get_Item(0);
		int count = _1.m_triggerInfo.Param5.Count;
		foreach (int item in _1.m_triggerInfo.Param5)
		{
			if (item == 0)
			{
				return false;
			}
		}
		if (!param2.Contains(_1))
		{
			return false;
		}
		BattleActorBase battleActorBase = _0024PS._0024LqC(_1);
		if (battleActorBase == null)
		{
			return false;
		}
		if (battleActorBase._0024QbC())
		{
			return false;
		}
		if (!param.Contains((int)battleActorBase._0024kbC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024PS._0024NqC())
		{
			if (!param.Contains((int)item2._0024kbC()) || item2._0024QbC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int num3 = param2.get_Item(i);
				ActorBufBase actorBufBase = item2._0024QBC(num3);
				if (actorBufBase == null)
				{
					flag = false;
					break;
				}
				if (i < count)
				{
					int num4 = _1.m_triggerInfo.Param5.get_Item(i);
					if (actorBufBase._0024xK() < num4)
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				num2++;
			}
		}
		return num2 >= num;
	}

	private bool _0024qoA(BattleEventTrigger _1, BattleEventBufAttach _1)
	{
		ConfigDataBattleEventTriggerInfo triggerInfo = _1.m_triggerInfo;
		if (!triggerInfo.Param2.Contains(_1.BufId))
		{
			return false;
		}
		BattleActorBase battleActorBase = _0024PS._0024LqC(_1.ActorId);
		if (battleActorBase == null || !triggerInfo.Param1.Contains((int)battleActorBase._0024kbC()))
		{
			return false;
		}
		for (int i = 0; i < triggerInfo.Param2.Count; i++)
		{
			int num = triggerInfo.Param2.get_Item(i);
			int num2 = ((i >= triggerInfo.Param5.Count) ? 1 : triggerInfo.Param5.get_Item(i));
			if (num2 <= 0)
			{
				return false;
			}
			int num3;
			if (num == _1.BufId)
			{
				num3 = _1.NewLevel;
			}
			else
			{
				ActorBufBase actorBufBase = battleActorBase._0024QBC(num);
				if (actorBufBase == null)
				{
					return false;
				}
				num3 = actorBufBase._0024xK();
			}
			if (num3 < num2)
			{
				return false;
			}
		}
		bool flag = triggerInfo.Param3.Count > 0 && triggerInfo.Param3.get_Item(0).X == 1;
		return _1._0024dYA(_1.ActorId, flag, triggerInfo.Param4.get_Item(0));
	}

	private bool _0024QoA(BattleEventTrigger _1, int _1, int _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param2;
		int num = _1.m_triggerInfo.Param4.get_Item(0);
		if (_1.m_triggerInfo.Param5.Count == 0)
		{
			return false;
		}
		foreach (int item in _1.m_triggerInfo.Param5)
		{
			if (item > 0)
			{
				return false;
			}
		}
		if (!param2.Contains(_1))
		{
			return false;
		}
		if (!param.Contains(_1))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024PS._0024oqC())
		{
			if (item2._0024EbC() != _1 || !param.Contains(item2._0024EbC()) || item2._0024QbC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int num3 = param2.get_Item(i);
				if (item2._0024QBC(num3) != null)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num2++;
			}
		}
		return num2 >= num;
	}

	private bool _0024roA(BattleEventTrigger _1, int _1, int _1)
	{
		RepeatedField<int> param = _1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = _1.m_triggerInfo.Param2;
		int num = _1.m_triggerInfo.Param4.get_Item(0);
		if (_1.m_triggerInfo.Param5.Count == 0)
		{
			return false;
		}
		foreach (int item in _1.m_triggerInfo.Param5)
		{
			if (item > 0)
			{
				return false;
			}
		}
		if (!param2.Contains(_1))
		{
			return false;
		}
		BattleActorBase battleActorBase = _0024PS._0024LqC(_1);
		if (battleActorBase == null)
		{
			return false;
		}
		if (battleActorBase._0024QbC())
		{
			return false;
		}
		if (!param.Contains((int)battleActorBase._0024kbC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024PS._0024NqC())
		{
			if (item2._0024EbC() != _1 || !param.Contains((int)item2._0024kbC()) || item2._0024QbC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int num3 = param2.get_Item(i);
				if (item2._0024QBC(num3) != null)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num2++;
			}
		}
		return num2 >= num;
	}

	private bool _0024RoA(BattleEventTrigger _1, BattleEventOnBattleCtxTempParamSet _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = _1.m_triggerInfo.Param1.get_Item(0);
		int num2 = _1.m_triggerInfo.Param2.get_Item(0);
		int num3 = _1.m_triggerInfo.Param4.get_Item(0);
		int num4 = m_compBasicCtx._0024Tzc(num);
		return num2 switch
		{
			0 => num4 == num3, 
			1 => num4 > num3, 
			2 => num4 >= num3, 
			3 => num4 < num3, 
			4 => num4 <= num3, 
			5 => num4 != num3, 
			_ => false, 
		};
	}

	private bool _0024soA(BattleEventTrigger _1, BattleEventChangeMoralePoint _1)
	{
		if (_1 == null)
		{
			return false;
		}
		int num = _1.m_triggerInfo.Param1.get_Item(0);
		int num2 = _1.m_triggerInfo.Param2.get_Item(0);
		int newValue = _1.NewValue;
		bool flag = _0024SoA(num, newValue, num2);
		if (!flag)
		{
			return false;
		}
		if (_1.m_triggerInfo.Param4.Count > 0 && _1.m_triggerInfo.Param5.Count > 0)
		{
			int num3 = _1.m_triggerInfo.Param4.get_Item(0);
			int num4 = _1.m_triggerInfo.Param5.get_Item(0);
			flag = _0024SoA(num3, newValue, num4);
		}
		return flag;
	}

	private static bool _0024SoA(int _1, int _1, int _1)
	{
		return _1 switch
		{
			0 => _1 == _1, 
			1 => _1 > _1, 
			2 => _1 >= _1, 
			3 => _1 < _1, 
			4 => _1 <= _1, 
			5 => _1 != _1, 
			_ => false, 
		};
	}

	private bool _0024toA(BattleEventTrigger _1)
	{
		int num = _1.m_triggerInfo.Param2.get_Item(0);
		foreach (int item in _1.m_triggerInfo.Param1)
		{
			if (!(_0024PS._0024LqC(item, _1: true) is BattleActorFacilitie battleActorFacilitie))
			{
				return false;
			}
			if (battleActorFacilitie.CurrentState.Config.ID != num)
			{
				return false;
			}
		}
		return true;
	}
}
