using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class BattleCompEventTrigger : BattleCompBase, IBattleCompEventTrigger, IBattleCompBase, IBattleEventProcessor
{
	private IBattleCompSceneActionHandler _0024ct;

	private IBattleCompEventPipe _0024Ct;

	private IBattleCompStat _0024dt;

	private IBattleCompActorContainer _0024Dt;

	private List<int> _0024et = new List<int>();

	private readonly List<BattleEventTrigger> _0024Et = new List<BattleEventTrigger>();

	private readonly List<BattleEventTrigger> _0024ft = new List<BattleEventTrigger>();

	private readonly List<BattleEventTrigger> _0024Ft = new List<BattleEventTrigger>();

	private Dictionary<int, bool> _0024gt = new Dictionary<int, bool>();

	private readonly Dictionary<int, int> _0024Gt = new Dictionary<int, int>();

	public BattleCompEventTrigger(IBattleCompOwner p1, List<int> p2)
		: base(p1)
	{
		if (p2.Count > 0)
		{
			_0024et.AddRange(p2);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		_0024ct = m_owner._0024XDd();
		_0024Ct = m_owner._0024vDd();
		_0024dt = m_owner._0024Bed();
		_0024Dt = m_owner._0024tDd();
		_0024gt.Clear();
		foreach (int item in _0024et)
		{
			_0024joA(item);
		}
		foreach (int battleEventTriggerInfo in m_compBasicCtx._0024yeC().BattleEventTriggerInfos)
		{
			_0024joA(battleEventTriggerInfo);
		}
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_owner._0024xDd()._0024YBd().m_eventTriggerIds.AddRange(_0024et);
		return true;
	}

	private void _0024joA(int p1)
	{
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(p1);
		if (configDataBattleEventTriggerInfo != null)
		{
			BattleEventTrigger item = new BattleEventTrigger(configDataBattleEventTriggerInfo);
			_0024Et.Add(item);
		}
		else
		{
			DebugUtility._0024WDb("BattleCompEventTrigger::AddEventTrigger fail eventTriggerInfo not exist triggerId:{0}", p1);
		}
	}

	private void _0024JoA(BattleEventTrigger p1)
	{
		m_owner._0024Bed()._0024whd(p1._0024xYA());
		ConfigDataSceneActionGroup configDataSceneActionGroup = p1._0024tFd(_0024gt, m_owner._0024rDd());
		if (configDataSceneActionGroup != null)
		{
			foreach (ConfigDataBattleSceneActionInfo triggerSceneAction in configDataSceneActionGroup.TriggerSceneActionList)
			{
				_0024ct._0024WBd(triggerSceneAction);
			}
			for (int i = 0; i < configDataSceneActionGroup.ConfigSceneActionGroup.ExcludeID.Count; i++)
			{
				if (!_0024gt.ContainsKey(configDataSceneActionGroup.ConfigSceneActionGroup.ExcludeID.get_Item(i)))
				{
					_0024gt.Add(configDataSceneActionGroup.ConfigSceneActionGroup.ExcludeID.get_Item(i), value: true);
				}
			}
		}
		_0024koA(p1);
	}

	public void _0024lVC(BattleEvent p1)
	{
		bool flag = false;
		foreach (BattleEventTrigger item in _0024Et)
		{
			if (_0024LoA(item, p1))
			{
				_0024JoA(item);
				flag = true;
			}
		}
		foreach (BattleEventTrigger item2 in _0024ft)
		{
			if (_0024LoA(item2, p1))
			{
				_0024JoA(item2);
				flag = true;
			}
			else
			{
				_0024Et.Add(item2);
			}
		}
		_0024ft.Clear();
		if (flag)
		{
			foreach (BattleEventTrigger item3 in _0024Et)
			{
				if (_0024MoA(item3))
				{
					_0024JoA(item3);
				}
			}
		}
		_0024loA();
	}

	public void _0024PzC(int p1)
	{
		foreach (BattleEventTrigger item in _0024Et)
		{
			if (item._0024xYA() == p1)
			{
				_0024JoA(item);
			}
		}
	}

	public void _0024qzC(BattleEventTrigger p1, bool p2 = true)
	{
		if (!p2)
		{
			_0024Ft.Add(p1);
		}
		else if (!_0024Ft.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1._0024xYA()) && !_0024Et.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1._0024xYA()))
		{
			_0024Ft.Add(p1);
		}
	}

	public void _0024QzC(BattleEventTrigger p1, bool p2 = true)
	{
		if (!p2)
		{
			_0024ft.Add(p1);
		}
		else if (!_0024ft.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1._0024xYA()) && !_0024Et.Exists((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1._0024xYA()))
		{
			_0024ft.Add(p1);
		}
	}

	public void _0024rzC(int p1, bool p2)
	{
		List<BattleEventTrigger>[] array = new List<BattleEventTrigger>[3] { _0024Et, _0024ft, _0024Ft };
		foreach (List<BattleEventTrigger> list in array)
		{
			if (p2)
			{
				list.RemoveAll((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1);
				continue;
			}
			int num = list.FindIndex((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1);
			if (num >= 0)
			{
				list.RemoveAt(num);
				break;
			}
		}
	}

	public void _0024RzC(int p1, BattleEventTriggerStatus p2)
	{
		_0024Et.Find((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1)?._0024ZYA(p2);
	}

	public bool _0024szC(int p1)
	{
		ConfigDataBattleEventTriggerInfo configDataBattleEventTriggerInfo = ConfigDataLoader.Instance.GetConfigDataBattleEventTriggerInfo(p1);
		if (configDataBattleEventTriggerInfo == null)
		{
			DebugUtility._0024WDb("CreateTriggerAndTriggerImm fail triggerInfo is null triggerId:{0}", p1);
			return false;
		}
		BattleEventTrigger p2 = new BattleEventTrigger(configDataBattleEventTriggerInfo);
		_0024JoA(p2);
		return true;
	}

	public bool _0024SzC(int p1)
	{
		foreach (BattleEventTrigger item in _0024Et)
		{
			if (item != null && item._0024xYA() == p1 && item._0024WYA() == BattleEventTriggerStatus.Success)
			{
				return true;
			}
		}
		return false;
	}

	public void _0024tzC(int p1)
	{
		_0024Et.Find((BattleEventTrigger battleEventTrigger) => battleEventTrigger._0024xYA() == p1)?._0024zYA();
	}

	private void _0024koA(BattleEventTrigger p1)
	{
		p1._0024yYA();
		_0024KoA(p1._0024xYA());
		foreach (BattleActorChar item in _0024Dt._0024QVC())
		{
			item._0024xJC(null, $"OnTriggerBeTriggered triggerId={p1._0024xYA()}");
		}
		if (BattleLogSetting._0024JEb())
		{
			m_owner._0024VDd()._0024CAd(p1._0024GzA());
		}
	}

	private void _0024KoA(int p1)
	{
		BattleEventTriggerBeTriggered p2 = new BattleEventTriggerBeTriggered(p1);
		_0024aYA(p2);
	}

	private void _0024loA()
	{
		if (_0024Ft.Count > 0)
		{
			_0024Et.AddRange(_0024Ft);
			_0024Ft.Clear();
		}
	}

	private bool _0024LoA(BattleEventTrigger p1, BattleEvent p2)
	{
		if (p1._0024WYA() == BattleEventTriggerStatus.Fail)
		{
			return false;
		}
		if (p1._0024WYA() == BattleEventTriggerStatus.Success && !p1.m_triggerInfo.CanRepeat)
		{
			return false;
		}
		ConfigDataBattleEventTriggerInfo triggerInfo = p1.m_triggerInfo;
		switch (p2._0024bzA())
		{
		case BattleEventType.BattleEventType_OnBattleTurnStart:
		{
			BattleEventOnBattleTurnStart battleEventOnBattleTurnStart = p2 as BattleEventOnBattleTurnStart;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TurnCount)
			{
				return _0024NoA(p1, battleEventOnBattleTurnStart.Turn);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleTurnStart)
			{
				return _0024NoA(p1, battleEventOnBattleTurnStart.Turn);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Delay)
			{
				return _0024moA(p1, battleEventOnBattleTurnStart.Turn, 0);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024HOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountGreaterThan)
			{
				return _0024hOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneBattleCampCountGreaterThan && p1.m_triggerInfo.Param5.Count > 0 && p1.m_triggerInfo.Param5.Contains(1))
			{
				return _0024fOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThan)
			{
				return _0024aOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThan)
			{
				return _0024COA(p1);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnBattleCampStart:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleCampStart)
			{
				BattleEventOnBattleCampStart battleEventOnBattleCampStart = p2 as BattleEventOnBattleCampStart;
				return _0024ooA(p1, battleEventOnBattleCampStart.Turn, battleEventOnBattleCampStart.Camp);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Delay)
			{
				BattleEventOnBattleCampStart battleEventOnBattleCampStart2 = p2 as BattleEventOnBattleCampStart;
				if (battleEventOnBattleCampStart2.Camp == BattleCamp.Attack)
				{
					return _0024moA(p1, battleEventOnBattleCampStart2.Turn, 1);
				}
				if (battleEventOnBattleCampStart2.Camp == BattleCamp.Defend)
				{
					return _0024moA(p1, battleEventOnBattleCampStart2.Turn, 2);
				}
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThanDefendTurn && (p2 as BattleEventOnBattleCampStart).Camp == BattleCamp.Defend)
			{
				return _0024aOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThanDefendTurn && (p2 as BattleEventOnBattleCampStart).Camp == BattleCamp.Defend)
			{
				return _0024COA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_FacilityState)
			{
				return _0024NOA(p1);
			}
			break;
		case BattleEventType.BattleEventType_OnBattleTurnEnd:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleTurnEnd)
			{
				BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd = p2 as BattleEventOnBattleTurnEnd;
				return _0024SoA(p1, battleEventOnBattleTurnEnd.Turn);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Delay)
			{
				BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd2 = p2 as BattleEventOnBattleTurnEnd;
				return _0024moA(p1, battleEventOnBattleTurnEnd2.Turn, 3);
			}
			break;
		case BattleEventType.BattleEventType_OnActorActionEnd:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024HOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountGreaterThan)
			{
				return _0024hOA(p1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnHit:
		{
			BattleEventOnActorOnHit obj2 = p2 as BattleEventOnActorOnHit;
			BattleActorChar actor2 = obj2.Actor;
			DamageInfo damageInfo = obj2.DamageInfo;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpLess)
			{
				return _0024OoA(p1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpPercentBetween)
			{
				return _0024PoA(p1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CriticalAttack)
			{
				return _0024qoA(p1, damageInfo);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterGetAttack)
			{
				return _0024QoA(p1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorGetAttack)
			{
				return _0024roA(p1, actor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorDamageGreaterThan)
			{
				return _0024RoA(p1, damageInfo);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnHeal:
		{
			BattleActorChar actor = (p2 as BattleEventOnActorOnHeal).Actor;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpPercentGreaterThan)
			{
				return _0024poA(p1, actor);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorHpPercentBetween)
			{
				return _0024PoA(p1, actor);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorDie:
		{
			BattleEventOnActorDie battleEventOnActorDie = p2 as BattleEventOnActorDie;
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorDie)
			{
				BattleActorChar deadActor = battleEventOnActorDie.DeadActor;
				return _0024toA(p1, deadActor._0024wgC());
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorDieCount)
			{
				BattleActorChar deadActor2 = battleEventOnActorDie.DeadActor;
				return _0024ToA(p1, deadActor2._0024wgC());
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterKilledByCampCount)
			{
				BattleActorChar deadActor3 = battleEventOnActorDie.DeadActor;
				BattleActorChar attackActor = battleEventOnActorDie.AttackActor;
				return _0024uoA(p1, deadActor3, attackActor);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamDie)
			{
				BattleActorChar deadActor4 = battleEventOnActorDie.DeadActor;
				return _0024UoA(p1, deadActor4._0024bGC());
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorKillActor)
			{
				if (battleEventOnActorDie.AttackActor == null)
				{
					return false;
				}
				int p5 = battleEventOnActorDie.DeadActor._0024wgC();
				int p6 = battleEventOnActorDie.AttackActor._0024wgC();
				return _0024voA(p1, p5, p6);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorSkillByCamp)
			{
				int p7 = battleEventOnActorDie.DeadActor._0024wgC();
				BattleActorChar attackActor2 = battleEventOnActorDie.AttackActor;
				return _0024VoA(p1, p7, attackActor2);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_KillCount)
			{
				return _0024gOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorCountLess)
			{
				return _0024GOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024HOA(p1);
			}
			break;
		}
		case BattleEventType.BattleEventType_OnActorMove:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_MultiActorReachPosition)
			{
				return _0024WoA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorReachPosition)
			{
				if (triggerInfo.Param1.Count > 0)
				{
					int p3 = triggerInfo.Param1.get_Item(0);
					return _0024woA(p1, p3);
				}
				BattleTeamType p4 = (BattleTeamType)triggerInfo.Param2.get_Item(0);
				return _0024xoA(p1, p4);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorNeighbor)
			{
				return _0024XoA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_EnemyNear)
			{
				return _0024yoA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountGreaterThan)
			{
				return _0024zoA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountLessThan)
			{
				return _0024ZoA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneBattleCampCountGreaterThan && (p1.m_triggerInfo.Param5.Count == 0 || (p1.m_triggerInfo.Param5.Count > 0 && p1.m_triggerInfo.Param5.Contains(0))))
			{
				return _0024fOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_EnterAlertRange)
			{
				BattleEventOnActorMove battleEventOnActorMove = p2 as BattleEventOnActorMove;
				return _0024YoA(p1, battleEventOnActorMove.Actor);
			}
			break;
		case BattleEventType.BattleEventType_OnWin:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Win)
			{
				return p2._0024bzA() == BattleEventType.BattleEventType_OnWin;
			}
			break;
		case BattleEventType.BattleEventType_OnLose:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_Lose)
			{
				return p2._0024bzA() == BattleEventType.BattleEventType_OnLose;
			}
			break;
		case BattleEventType.BattleEventType_FacilitieTrigger:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_FacilitieTrigger)
			{
				BattleEventFacilitieTrigger obj = p2 as BattleEventFacilitieTrigger;
				int actorId = obj.ActorId;
				int state = obj.State;
				return _0024FOA(p1, actorId, state);
			}
			if (_0024bOA(p1) && p2 is BattleEventFacilitieTrigger { State: >0 } battleEventFacilitieTrigger)
			{
				return _0024AOA(p1, _0024Dt._0024OVC(battleEventFacilitieTrigger.ActorId));
			}
			break;
		case BattleEventType.BattleEventType_ChooseDialogConfirm:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_DialogChooseConfirm)
			{
				int chooseItemId = (p2 as BattleEventChooseDialogConfirm).ChooseItemId;
				return _0024IOA(p1, chooseItemId);
			}
			break;
		case BattleEventType.BattleEventType_SceneActionEnd:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorCountLess)
			{
				return _0024GOA(p1);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountGreaterThan)
			{
				return _0024zoA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountGreaterThan)
			{
				return _0024hOA(p1);
			}
			if (_0024bOA(p1))
			{
				return _0024AOA(p1, (p2 as BattleEventOnActorEnterBattle)?.Actor, p3: true);
			}
			break;
		case BattleEventType.BattleEventType_OnActorOnLeaveBattle:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ZoneActorCountLessThan)
			{
				return _0024ZoA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_CharacterCountLessThan)
			{
				return _0024HOA(p1);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_WeatherBufEnd)
			{
				BattleEventOnActorLeaveBattle battleEventOnActorLeaveBattle = p2 as BattleEventOnActorLeaveBattle;
				return _0024iOA(p1, battleEventOnActorLeaveBattle.Actor);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorCountLess && p1.m_triggerInfo.Param4.Count > 0 && p1.m_triggerInfo.Param4.get_Item(0) > 0)
			{
				return _0024GOA(p1);
			}
			if (_0024bOA(p1))
			{
				return _0024AOA(p1, (p2 as BattleEventOnActorLeaveBattle)?.Actor);
			}
			break;
		case BattleEventType.BattleEventType_UseSkill:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorUseSkill)
			{
				return _0024jOA(p1, p2 as BattleEventOnActorUseSkill);
			}
			break;
		case BattleEventType.BattleEventType_BufAttach:
			if (!(p2 is BattleEventBufAttach battleEventBufAttach))
			{
				return false;
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorGetBuff)
			{
				return _0024JOA(p1, battleEventBufAttach.ActorId, battleEventBufAttach.BufId);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamTypeGetBuff)
			{
				return _0024kOA(p1, battleEventBufAttach.ActorId, battleEventBufAttach.BufId);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamTypeGetBuffAccumu)
			{
				return _0024KOA(p1, battleEventBufAttach);
			}
			break;
		case BattleEventType.BattleEventType_BufDetach:
			if (!(p2 is BattleEventBufDetach battleEventBufDetach))
			{
				return false;
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_ActorGetBuff)
			{
				return _0024lOA(p1, battleEventBufDetach.ActorId, battleEventBufDetach.BufId);
			}
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_TeamTypeGetBuff)
			{
				return _0024LOA(p1, battleEventBufDetach.ActorId, battleEventBufDetach.BufId);
			}
			break;
		case BattleEventType.BattleEventType_OnActorChangeCamp:
			if (_0024bOA(p1))
			{
				return _0024AOA(p1, (p2 as BattleEventOnActorChangeCamp)?.Actor);
			}
			break;
		case BattleEventType.BattleEventType_OnBattleCtxTempParamSet:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BattleCtxTempParamCompare)
			{
				return _0024mOA(p1, p2 as BattleEventOnBattleCtxTempParamSet);
			}
			break;
		case BattleEventType.BattleEventType_OnBossLoseHpPoint:
			return triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_BossLoseHpPoint;
		case BattleEventType.BattleEventType_ChangeMoralePoint:
			if (triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_MoralePointCompare)
			{
				return _0024MOA(p1, p2 as BattleEventChangeMoralePoint);
			}
			break;
		}
		return false;
	}

	private bool _0024moA(BattleEventTrigger p1, int p2, int p3)
	{
		if (!(p1 is DelayBattleEventTrigger delayBattleEventTrigger))
		{
			return false;
		}
		if (delayBattleEventTrigger.TriggerTurn != p2)
		{
			return false;
		}
		if (p3 != delayBattleEventTrigger.TriggerTimePoint)
		{
			return false;
		}
		return true;
	}

	private bool _0024MoA(BattleEventTrigger p1)
	{
		if (p1._0024WYA() == BattleEventTriggerStatus.Fail)
		{
			return false;
		}
		if (p1._0024WYA() == BattleEventTriggerStatus.Success && !p1.m_triggerInfo.CanRepeat)
		{
			return false;
		}
		if (p1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_MultiTrigger)
		{
			return _0024noA(p1);
		}
		return false;
	}

	private bool _0024noA(BattleEventTrigger p1)
	{
		if (p1.m_triggerInfo.Param2.Count == 0 || p1.m_triggerInfo.Param2.get_Item(0) == 0)
		{
			foreach (int item in p1.m_triggerInfo.Param1)
			{
				if (m_owner._0024Bed()._0024xhd(item) <= 0)
				{
					return false;
				}
			}
		}
		else
		{
			int num = 0;
			foreach (int item2 in p1.m_triggerInfo.Param1)
			{
				if (m_owner._0024Bed()._0024xhd(item2) > 0)
				{
					num++;
				}
			}
			if (num < p1.m_triggerInfo.Param2.get_Item(0))
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024NoA(BattleEventTrigger p1, int p2)
	{
		return p1.m_triggerInfo.Param1.get_Item(0) == p2;
	}

	private bool _0024ooA(BattleEventTrigger p1, int p2, BattleCamp p3)
	{
		if (p1.m_triggerInfo.Param1.get_Item(0) == p2)
		{
			return p1.m_triggerInfo.Param2.get_Item(0) == (int)p3;
		}
		return false;
	}

	private bool _0024OoA(BattleEventTrigger p1, BattleActorChar p2)
	{
		if (p1.m_triggerInfo.Param1.Count > 0)
		{
			int num = p1.m_triggerInfo.Param1.get_Item(0);
			if (num == p2._0024wgC())
			{
				if (p1.m_triggerInfo.Param5.Count > 0 && p1.m_triggerInfo.Param5.get_Item(0) == 1 && _0024Dt._0024OVC(num) != p2)
				{
					return false;
				}
				return p2.GetHpPercent() <= p1.m_triggerInfo.Param2.get_Item(0);
			}
		}
		else if (p1.m_triggerInfo.Param4.Count > 0)
		{
			RepeatedField<int> param = p1.m_triggerInfo.Param4;
			if (p2 != null && param.Count > 0)
			{
				bool flag = false;
				foreach (ActorBufBase item in p2._0024LhC())
				{
					if (param.Contains(item._0024wK()))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					return p2.GetHpPercent() <= p1.m_triggerInfo.Param2.get_Item(0);
				}
			}
		}
		return false;
	}

	private bool _0024poA(BattleEventTrigger p1, BattleActorChar p2)
	{
		if (p1.m_triggerInfo.Param1.Count > 0)
		{
			int num = p1.m_triggerInfo.Param1.get_Item(0);
			if (num == p2._0024wgC())
			{
				BattleActorBase battleActorBase = m_owner._0024tDd()._0024OVC(num);
				if (battleActorBase != null)
				{
					return battleActorBase.GetHpPercent() >= p1.m_triggerInfo.Param2.get_Item(0);
				}
			}
		}
		return false;
	}

	private bool _0024PoA(BattleEventTrigger p1, BattleActorChar p2)
	{
		if (p1.m_triggerInfo.Param1.Count > 0)
		{
			int num = p1.m_triggerInfo.Param1.get_Item(0);
			if (num == p2._0024wgC())
			{
				BattleActorBase battleActorBase = m_owner._0024tDd()._0024OVC(num);
				if (battleActorBase != null)
				{
					if (battleActorBase.GetHpPercent() >= p1.m_triggerInfo.Param2.get_Item(0))
					{
						return battleActorBase.GetHpPercent() <= p1.m_triggerInfo.Param4.get_Item(0);
					}
					return false;
				}
			}
		}
		return false;
	}

	private bool _0024qoA(BattleEventTrigger p1, DamageInfo p2)
	{
		if ((p2.m_damageFlag & 1) == 0)
		{
			return false;
		}
		if (!(p2.m_srcActor is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (p1.m_triggerInfo.Param1.Contains(battleActorChar._0024wgC()))
		{
			return true;
		}
		if (p1.m_triggerInfo.Param2.Contains(battleActorChar._0024bGC()))
		{
			return true;
		}
		return false;
	}

	private bool _0024QoA(BattleEventTrigger p1, BattleActorChar p2)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param2;
		int num = p1.m_triggerInfo.Param4.get_Item(0);
		if (num == 0)
		{
			return false;
		}
		if (!param.Contains(p2._0024mGC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorOnHitInfo item in _0024dt._0024JHd())
		{
			DamageInfo damageInfo = item.m_damageInfo;
			BattleActorBase destActor = damageInfo.m_destActor;
			if (!param.Contains(destActor._0024mGC()))
			{
				continue;
			}
			BattleActorBase srcActor = damageInfo.m_srcActor;
			if (param2.Count <= 0 || param2.Contains(srcActor._0024mGC()))
			{
				if (_0024soA(damageInfo))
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

	private bool _0024roA(BattleEventTrigger p1, BattleActorChar p2)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param2;
		int num = p1.m_triggerInfo.Param4.get_Item(0);
		if (num == 0)
		{
			return false;
		}
		if (!param.Contains(p2._0024wgC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorOnHitInfo item in _0024dt._0024JHd())
		{
			DamageInfo damageInfo = item.m_damageInfo;
			BattleActorBase destActor = damageInfo.m_destActor;
			if (!param.Contains(destActor._0024wgC()))
			{
				continue;
			}
			BattleActorBase srcActor = damageInfo.m_srcActor;
			if (param2.Count <= 0 || param2.Contains(srcActor._0024wgC()))
			{
				if (_0024soA(damageInfo))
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

	private bool _0024RoA(BattleEventTrigger p1, DamageInfo p2)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param2;
		if (param.Count == 0 || param.get_Item(0) <= 0)
		{
			return false;
		}
		if (p2.m_destActor == null)
		{
			return false;
		}
		bool flag = false;
		foreach (int item in param)
		{
			if (p2.m_destActor._0024ihC(item) != null)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		RepeatedField<int> param2 = p1.m_triggerInfo.Param1;
		if (param2.Count > 0 && param.get_Item(0) > 0)
		{
			if (p2.m_srcActor == null)
			{
				return false;
			}
			bool flag2 = false;
			foreach (int item2 in param2)
			{
				if (p2.m_srcActor._0024ihC(item2) != null)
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
		RepeatedField<int> param3 = p1.m_triggerInfo.Param4;
		if (param3.Count == 0)
		{
			return true;
		}
		int num = param3.get_Item(0);
		int key = p1._0024xYA();
		int value = 0;
		_0024Gt.TryGetValue(key, out value);
		value += p2.AllDamage;
		_0024Gt.set_Item(key, value);
		return value >= num;
	}

	private bool _0024soA(DamageInfo p1)
	{
		if (p1.m_isFromGuardAttack)
		{
			return true;
		}
		if (p1.m_isFromCooperate)
		{
			return true;
		}
		if (!p1.m_isFromActiveSkill)
		{
			return false;
		}
		if ((p1.m_damageFlag & 2) != 0 || (p1.m_damageFlag & 4) != 0 || (p1.m_damageFlag & 0x20) == 0)
		{
			return false;
		}
		return true;
	}

	private bool _0024SoA(BattleEventTrigger p1, int p2)
	{
		return p1.m_triggerInfo.Param1.get_Item(0) == p2;
	}

	private bool _0024toA(BattleEventTrigger p1, int p2)
	{
		return p1.m_triggerInfo.Param1.get_Item(0) == p2;
	}

	private bool _0024ToA(BattleEventTrigger p1, int p2)
	{
		int num = 0;
		foreach (int item in p1.m_triggerInfo.Param1)
		{
			if (_0024dt._0024vhd(item))
			{
				num++;
				if (num >= p1.m_triggerInfo.Param2.get_Item(0))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024uoA(BattleEventTrigger p1, BattleActorChar p2, BattleActorChar p3)
	{
		if (p3 == null || p3 is BattleActorGroundBuf || p3 is BattleActorWeatherBuf || p3 is BattleActorEnclosureBuf || p3 is BattleActorFacilitie)
		{
			return false;
		}
		return _0024dt._0024Rhd(p1.m_triggerInfo.Param1.get_Item(0), p1.m_triggerInfo.Param2) >= p1.m_triggerInfo.Param4.get_Item(0);
	}

	private bool _0024UoA(BattleEventTrigger p1, int p2)
	{
		if (p1.m_triggerInfo.Param1.get_Item(0) != p2)
		{
			return false;
		}
		BattleTeamBase battleTeamBase = m_owner._0024tDd()._0024MVC(p2);
		if (battleTeamBase == null)
		{
			return true;
		}
		foreach (BattleActorBase item in battleTeamBase._0024yHA())
		{
			if (item._0024VgC() != BattleActorType.Facilitie && item._0024VgC() != BattleActorType.FaBao && !item._0024iGC())
			{
				return false;
			}
		}
		return true;
	}

	private bool _0024voA(BattleEventTrigger p1, int p2, int p3)
	{
		if (p1.m_triggerInfo.Param1.get_Item(0) == p2)
		{
			return p1.m_triggerInfo.Param2.get_Item(0) == p3;
		}
		return false;
	}

	private bool _0024VoA(BattleEventTrigger p1, int p2, BattleActorChar p3)
	{
		if (p3 == null || p3 is BattleActorGroundBuf || p3 is BattleActorWeatherBuf || p3 is BattleActorEnclosureBuf || p3 is BattleActorFacilitie)
		{
			return false;
		}
		if (p1.m_triggerInfo.Param1.get_Item(0) == p2)
		{
			return p1.m_triggerInfo.Param2.get_Item(0) == (int)BattleCampHelper._0024gEb(p3._0024BGC());
		}
		return false;
	}

	private bool _0024woA(BattleEventTrigger p1, int p2)
	{
		RepeatedField<GridPosition> param = p1.m_triggerInfo.Param3;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param4;
		BattleActorBase actor = m_owner._0024tDd()._0024OVC(p2);
		if (actor != null)
		{
			if (param2.Count > 0)
			{
				bool flag = false;
				foreach (ActorBufBase item in actor._0024LhC())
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
			return param.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024GGC().m_x && gridPosition.Y == actor._0024GGC().m_y);
		}
		return false;
	}

	private bool _0024WoA(BattleEventTrigger p1)
	{
		ConfigDataBattleEventTriggerInfo triggerInfo = p1.m_triggerInfo;
		if (triggerInfo.Param5.Count != 2)
		{
			return false;
		}
		int num = 0;
		if (triggerInfo.Param1.Count > 0)
		{
			foreach (int item in triggerInfo.Param1.Distinct())
			{
				if (_0024woA(p1, item))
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
			IEnumerable<BattleActorChar> enumerable = _0024Dt._0024PVC((BattleTeamType)triggerInfo.Param2.get_Item(0));
			if (enumerable != null)
			{
				foreach (BattleActorChar item2 in enumerable)
				{
					if (_0024woA(p1, item2._0024wgC()))
					{
						num++;
					}
				}
			}
		}
		return _0024nOA(triggerInfo.Param5.get_Item(0), num, triggerInfo.Param5.get_Item(1));
	}

	private bool _0024xoA(BattleEventTrigger p1, BattleTeamType p2)
	{
		IEnumerable<BattleActorChar> enumerable = m_owner._0024tDd()._0024PVC(p2);
		if (enumerable != null)
		{
			foreach (BattleActorChar item in enumerable)
			{
				if (_0024woA(p1, item._0024wgC()))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024XoA(BattleEventTrigger p1)
	{
		if (p1.m_triggerInfo.Param1.Count <= 0 || p1.m_triggerInfo.Param2.Count <= 0)
		{
			return false;
		}
		for (int i = 0; i < p1.m_triggerInfo.Param1.Count; i++)
		{
			int p2 = p1.m_triggerInfo.Param1.get_Item(i);
			BattleActorBase battleActorBase = m_owner._0024tDd()._0024OVC(p2);
			if (battleActorBase == null)
			{
				continue;
			}
			for (int j = 0; j < p1.m_triggerInfo.Param2.Count; j++)
			{
				int p3 = p1.m_triggerInfo.Param2.get_Item(j);
				BattleActorBase battleActorBase2 = m_owner._0024tDd()._0024OVC(p3);
				if (battleActorBase2 != null && Grid2D._0024gFb(battleActorBase._0024GGC(), battleActorBase2._0024GGC()) == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool _0024yoA(BattleEventTrigger p1)
	{
		int p2 = p1.m_triggerInfo.Param1.get_Item(0);
		int num = p1.m_triggerInfo.Param2.get_Item(0);
		BattleActorBase battleActorBase = _0024Dt._0024OVC(p2);
		if (battleActorBase == null)
		{
			return false;
		}
		foreach (BattleActorChar item in _0024Dt._0024QVC())
		{
			if (!BattleTeamTypeRelationship._0024bYA(item, battleActorBase) && Grid2D._0024gFb(item._0024GGC(), battleActorBase._0024GGC()) <= num)
			{
				return true;
			}
		}
		return false;
	}

	private bool _0024YoA(BattleEventTrigger p1, BattleActorChar p2)
	{
		if (p2._0024iGC())
		{
			return false;
		}
		RepeatedField<int> param = p1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param2;
		RepeatedField<int> param3 = p1.m_triggerInfo.Param4;
		RepeatedField<int> param4 = p1.m_triggerInfo.Param5;
		bool flag = false;
		if (param.Count > 0)
		{
			flag = param.Contains(p2._0024wgC());
		}
		else if (param2.Count > 0)
		{
			flag = param2.Contains(p2._0024bGC());
		}
		if (flag && p2._0024eGC())
		{
			return false;
		}
		bool flag2 = false;
		List<BattleActorChar> list = new List<BattleActorChar>();
		if (param3.Count > 0)
		{
			flag2 = param3.Contains(p2._0024wgC());
			foreach (int item in param3)
			{
				BattleActorChar battleActorChar = _0024Dt._0024pVC(item);
				if (battleActorChar != null && !battleActorChar._0024iGC())
				{
					list.Add(battleActorChar);
				}
			}
		}
		else if (param4.Count > 0)
		{
			flag2 = param4.Contains(p2._0024bGC());
			foreach (int item2 in param4)
			{
				BattleTeamBase battleTeamBase = _0024Dt._0024MVC(item2);
				if (battleTeamBase == null)
				{
					continue;
				}
				foreach (BattleActorBase item3 in battleTeamBase._0024yHA())
				{
					if (item3 is BattleActorChar battleActorChar2 && !battleActorChar2._0024iGC())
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
				foreach (BattleGridInfo4Attack item5 in item4._0024ekC())
				{
					if (item5.m_attackable && item5.m_battleGrid._0024JH()._0024wgC() == p2._0024wgC())
					{
						return true;
					}
				}
			}
		}
		else if (flag2)
		{
			foreach (BattleGridInfo4Attack item6 in p2._0024ekC())
			{
				if (item6.m_attackable)
				{
					BattleActorChar battleActorChar3 = item6.m_battleGrid._0024JH();
					if (param.Count > 0)
					{
						return param.Contains(battleActorChar3._0024wgC());
					}
					if (param2.Count > 0)
					{
						return param2.Contains(battleActorChar3._0024bGC());
					}
				}
			}
		}
		return false;
	}

	private bool _0024zoA(BattleEventTrigger p1)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param2;
		RepeatedField<GridPosition> param2 = p1.m_triggerInfo.Param3;
		int num = 0;
		if (param.Count > 0)
		{
			foreach (int item in param)
			{
				BattleActorChar actor = _0024Dt._0024pVC(item);
				if (actor != null && !actor._0024iGC() && !actor._0024kkC() && param2.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024GGC().m_x && gridPosition.Y == actor._0024GGC().m_y))
				{
					num++;
					if (num >= p1.m_triggerInfo.Param1.get_Item(0))
					{
						return true;
					}
				}
			}
		}
		else
		{
			BattleCamp battleCamp = BattleCamp.Attack;
			if (p1.m_triggerInfo.Param4.Count > 0)
			{
				battleCamp = (BattleCamp)p1.m_triggerInfo.Param4.get_Item(0);
			}
			foreach (GridPosition item2 in param2)
			{
				BattleActorChar battleActorChar = _0024Dt._0024UVC(new Grid2D(item2.X, item2.Y));
				if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC() && ((battleActorChar._0024BGC()._0024cYA() && battleCamp == BattleCamp.Attack) || (battleActorChar._0024BGC()._0024CYA() && battleCamp == BattleCamp.Defend) || battleCamp == BattleCamp.All))
				{
					num++;
					if (num >= p1.m_triggerInfo.Param1.get_Item(0))
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool _0024ZoA(BattleEventTrigger p1)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param2;
		RepeatedField<GridPosition> param2 = p1.m_triggerInfo.Param3;
		int num = 0;
		if (param.Count != 0)
		{
			foreach (int item in param)
			{
				BattleActorChar actor = _0024Dt._0024pVC(item);
				if (actor != null && !actor._0024iGC() && !actor._0024kkC() && param2.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024GGC().m_x && gridPosition.Y == actor._0024GGC().m_y))
				{
					num++;
				}
			}
		}
		else
		{
			BattleCamp battleCamp = BattleCamp.Attack;
			if (p1.m_triggerInfo.Param4.Count > 0)
			{
				battleCamp = (BattleCamp)p1.m_triggerInfo.Param4.get_Item(0);
			}
			foreach (GridPosition item2 in param2)
			{
				BattleActorChar battleActorChar = _0024Dt._0024UVC(new Grid2D(item2.X, item2.Y));
				if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC() && ((battleActorChar._0024BGC()._0024cYA() && battleCamp == BattleCamp.Attack) || (battleActorChar._0024BGC()._0024CYA() && battleCamp == BattleCamp.Defend) || battleCamp == BattleCamp.All))
				{
					num++;
				}
			}
		}
		return num <= p1.m_triggerInfo.Param1.get_Item(0);
	}

	private bool _0024aOA(BattleEventTrigger p1)
	{
		return _0024dOA(p1.m_triggerInfo.Param2, p1.m_triggerInfo.Param3, p1.m_triggerInfo.Param4, p1.m_triggerInfo.Param5.get_Item(0)) >= p1.m_triggerInfo.Param1.get_Item(0);
	}

	private bool _0024AOA(BattleEventTrigger p1, BattleActorBase p2, bool p3 = false)
	{
		if (!_0024bOA(p1))
		{
			return false;
		}
		if (!_0024BOA(p1, p2))
		{
			return false;
		}
		if (p3 && _0024cOA(p2))
		{
			return false;
		}
		if (p1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThanV2)
		{
			return _0024aOA(p1);
		}
		if (p1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThanV2)
		{
			return _0024COA(p1);
		}
		return false;
	}

	private bool _0024bOA(BattleEventTrigger p1)
	{
		if (p1.m_triggerInfo.TriggerType != BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountGreaterThanV2)
		{
			return p1.m_triggerInfo.TriggerType == BattleEventTriggerType.BattleEventTriggerType_GbufOrFacilityCountLessThanV2;
		}
		return true;
	}

	private bool _0024BOA(BattleEventTrigger p1, BattleActorBase p2)
	{
		if (p2 == null || p1.m_triggerInfo.Param5.Count == 0)
		{
			return false;
		}
		return p1.m_triggerInfo.Param5.get_Item(0) switch
		{
			1 => p2 is BattleActorGroundBuf, 
			2 => p2 is BattleActorFacilitie, 
			_ => false, 
		};
	}

	private bool _0024cOA(BattleActorBase p1)
	{
		BattleActorSourceType battleActorSourceType = p1._0024vgC();
		if (battleActorSourceType != BattleActorSourceType.Init)
		{
			return battleActorSourceType == BattleActorSourceType.Formation;
		}
		return true;
	}

	private bool _0024COA(BattleEventTrigger p1)
	{
		return _0024dOA(p1.m_triggerInfo.Param2, p1.m_triggerInfo.Param3, p1.m_triggerInfo.Param4, p1.m_triggerInfo.Param5.get_Item(0)) <= p1.m_triggerInfo.Param1.get_Item(0);
	}

	private int _0024dOA(List<int> p1, List<GridPosition> p2, List<int> p3, int p4)
	{
		int result = 0;
		int count = p1.Count;
		int count2 = p3.Count;
		if (count == 0 && count2 == 0)
		{
			result = _0024EOA(p2, p4);
		}
		else if (count > 0 && count2 == 0)
		{
			result = _0024DOA(p1, p2, p4);
		}
		else if (count == 0 && count2 > 0)
		{
			result = _0024eOA(p3, p2, p4);
		}
		return result;
	}

	private int _0024DOA(List<int> p1, List<GridPosition> p2, int p3)
	{
		int num = 0;
		foreach (BattleActorChar item in _0024Dt._0024rVC())
		{
			BattleActorBase actor = null;
			switch (p3)
			{
			case 1:
			{
				actor = item as BattleActorGroundBuf;
				if (actor == null)
				{
					continue;
				}
				int iD2 = (item as BattleActorGroundBuf).Config.ID;
				if (!p1.Contains(iD2))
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
				if (!p1.Contains(iD))
				{
					continue;
				}
				break;
			}
			}
			if (actor != null)
			{
				if (p2.Count == 0)
				{
					num++;
				}
				else if (p2.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024GGC().m_x && gridPosition.Y == actor._0024GGC().m_y))
				{
					num++;
				}
			}
		}
		return num;
	}

	private int _0024eOA(List<int> p1, List<GridPosition> p2, int p3)
	{
		int num = 0;
		BattleCamp battleCamp = BattleCamp.Attack;
		if (p1.Count > 0)
		{
			battleCamp = (BattleCamp)p1.get_Item(0);
		}
		foreach (BattleActorChar item in _0024Dt._0024rVC())
		{
			if ((battleCamp == BattleCamp.Attack && !item._0024BGC()._0024cYA()) || (battleCamp == BattleCamp.Defend && !item._0024BGC()._0024CYA()))
			{
				continue;
			}
			BattleActorBase actor = null;
			switch (p3)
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
				if (p2.Count == 0)
				{
					num++;
				}
				else if (p2.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024GGC().m_x && gridPosition.Y == actor._0024GGC().m_y))
				{
					num++;
				}
			}
		}
		return num;
	}

	private int _0024EOA(List<GridPosition> p1, int p2)
	{
		int num = 0;
		foreach (BattleActorChar item in _0024Dt._0024rVC())
		{
			BattleActorBase actor = null;
			switch (p2)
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
				if (p1.Count == 0)
				{
					num++;
				}
				else if (p1.Exists((GridPosition gridPosition) => gridPosition.X == actor._0024GGC().m_x && gridPosition.Y == actor._0024GGC().m_y))
				{
					num++;
				}
			}
		}
		return num;
	}

	public bool _0024fOA(BattleEventTrigger p1)
	{
		if (p1.m_triggerInfo.Param1.Count == 0)
		{
			return false;
		}
		if (p1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		BattleCamp battleCamp = (BattleCamp)p1.m_triggerInfo.Param1.get_Item(0);
		BattleCamp battleCamp2 = (BattleCamp)p1.m_triggerInfo.Param2.get_Item(0);
		RepeatedField<GridPosition> param = p1.m_triggerInfo.Param3;
		int num = 0;
		int num2 = 0;
		foreach (GridPosition item in param)
		{
			BattleActorChar battleActorChar = _0024Dt._0024UVC(new Grid2D(item.X, item.Y));
			if (battleActorChar != null)
			{
				if (battleActorChar._0024cGC()._0024ciA() == battleCamp)
				{
					num++;
				}
				else if (battleActorChar._0024cGC()._0024ciA() == battleCamp2)
				{
					num2++;
				}
			}
		}
		return num > num2;
	}

	private bool _0024FOA(BattleEventTrigger p1, int p2, int p3)
	{
		if (p1.m_triggerInfo.Param1.Count == 0)
		{
			return false;
		}
		if (p1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		if (p2 == p1.m_triggerInfo.Param1.get_Item(0))
		{
			return p3 == p1.m_triggerInfo.Param2.get_Item(0);
		}
		return false;
	}

	private bool _0024gOA(BattleEventTrigger p1)
	{
		if (p1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		int num = p1.m_triggerInfo.Param2.get_Item(0);
		bool p2 = false;
		if (p1.m_triggerInfo.Param2.Count > 1)
		{
			p2 = p1.m_triggerInfo.Param2.get_Item(1) != 0;
		}
		return m_owner._0024Bed()._0024AHd(p1.m_triggerInfo.Param1.ToList(), p2) >= num;
	}

	private bool _0024GOA(BattleEventTrigger p1)
	{
		if (p1.m_triggerInfo.Param2.Count == 0)
		{
			return false;
		}
		int num = p1.m_triggerInfo.Param2.get_Item(0);
		if (p1.m_triggerInfo.Param1.Count == 0)
		{
			return m_owner._0024tDd()._0024PVC(BattleTeamType.TeamB).Count((BattleActorChar battleActorChar2) => !battleActorChar2._0024iGC() && !battleActorChar2._0024kkC()) + m_owner._0024tDd()._0024PVC(BattleTeamType.TeamBNpc).Count((BattleActorChar battleActorChar2) => !battleActorChar2._0024iGC() && !battleActorChar2._0024kkC()) < num;
		}
		int num2 = 0;
		for (int num3 = 0; num3 < p1.m_triggerInfo.Param1.Count; num3++)
		{
			BattleActorChar battleActorChar = m_owner._0024tDd()._0024pVC(p1.m_triggerInfo.Param1.get_Item(num3));
			if (battleActorChar != null && !battleActorChar._0024iGC() && !battleActorChar._0024kkC())
			{
				num2++;
			}
		}
		return num2 < num;
	}

	private bool _0024hOA(BattleEventTrigger p1)
	{
		int num = p1.m_triggerInfo.Param1.get_Item(0);
		RepeatedField<int> param = p1.m_triggerInfo.Param2;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param4;
		int num2 = 0;
		foreach (BattleActorChar item in _0024Dt._0024QVC())
		{
			if (!item._0024iGC() && !item._0024kkC() && param.Contains(item._0024IJC()) && param2.Contains((int)item._0024BGC()))
			{
				num2++;
			}
		}
		return num2 >= num;
	}

	private bool _0024HOA(BattleEventTrigger p1)
	{
		int num = p1.m_triggerInfo.Param1.get_Item(0);
		RepeatedField<int> param = p1.m_triggerInfo.Param2;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param4;
		int num2 = 0;
		foreach (BattleActorChar item in _0024Dt._0024QVC())
		{
			if (!item._0024iGC() && !item._0024kkC() && param.Contains(item._0024IJC()) && param2.Contains((int)item._0024BGC()))
			{
				num2++;
			}
		}
		return num2 <= num;
	}

	private bool _0024iOA(BattleEventTrigger p1, BattleActorChar p2)
	{
		if (!(p2 is BattleActorWeatherBuf battleActorWeatherBuf))
		{
			return false;
		}
		if (!p1.m_triggerInfo.Param1.Contains(battleActorWeatherBuf.Config.ID))
		{
			return false;
		}
		if (p1.m_triggerInfo.Param2.Count > 0 && !p1.m_triggerInfo.Param2.Contains((int)p2._0024BGC()))
		{
			return false;
		}
		return true;
	}

	private bool _0024IOA(BattleEventTrigger p1, int p2)
	{
		return p1.m_triggerInfo.Param1.get_Item(0) == p2;
	}

	private bool _0024jOA(BattleEventTrigger p1, BattleEventOnActorUseSkill p2)
	{
		if (p2 == null)
		{
			return false;
		}
		int num = 0;
		BattleTeamType battleTeamType = BattleTeamType.Invalid;
		if (p1.m_triggerInfo.Param1.Count > 0)
		{
			num = p1.m_triggerInfo.Param1.get_Item(0);
		}
		if (p1.m_triggerInfo.Param2.Count > 0)
		{
			battleTeamType = (BattleTeamType)p1.m_triggerInfo.Param2.get_Item(0);
		}
		int num2 = 0;
		if (p1.m_triggerInfo.Param4.Count > 0)
		{
			num2 = p1.m_triggerInfo.Param4.get_Item(0);
		}
		if (num > 0)
		{
			if (p2.Actor == null)
			{
				return false;
			}
			if (p2.Actor._0024wgC() != num)
			{
				return false;
			}
		}
		else if (battleTeamType != BattleTeamType.Invalid)
		{
			if (p2.Actor == null)
			{
				return false;
			}
			if (p2.Actor._0024BGC() != battleTeamType)
			{
				return false;
			}
		}
		if (num2 <= 0)
		{
			return true;
		}
		return num2 == p2.SkillId;
	}

	private bool _0024JOA(BattleEventTrigger p1, int p2, int p3)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param2;
		int num = p1.m_triggerInfo.Param4.get_Item(0);
		int count = p1.m_triggerInfo.Param5.Count;
		foreach (int item in p1.m_triggerInfo.Param5)
		{
			if (item == 0)
			{
				return false;
			}
		}
		if (!param2.Contains(p3))
		{
			return false;
		}
		if (!param.Contains(p2))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024Dt._0024rVC())
		{
			if (!param.Contains(item2._0024wgC()) || item2._0024iGC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int p4 = param2.get_Item(i);
				ActorBufBase actorBufBase = item2._0024ihC(p4);
				if (actorBufBase == null)
				{
					flag = false;
					break;
				}
				if (i < count)
				{
					int num3 = p1.m_triggerInfo.Param5.get_Item(i);
					if (actorBufBase._0024xK() < num3)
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

	private bool _0024kOA(BattleEventTrigger p1, int p2, int p3)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param2;
		int num = p1.m_triggerInfo.Param4.get_Item(0);
		int count = p1.m_triggerInfo.Param5.Count;
		foreach (int item in p1.m_triggerInfo.Param5)
		{
			if (item == 0)
			{
				return false;
			}
		}
		if (!param2.Contains(p3))
		{
			return false;
		}
		BattleActorBase battleActorBase = _0024Dt._0024OVC(p2);
		if (battleActorBase == null)
		{
			return false;
		}
		if (battleActorBase._0024iGC())
		{
			return false;
		}
		if (!param.Contains((int)battleActorBase._0024BGC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024Dt._0024QVC())
		{
			if (!param.Contains((int)item2._0024BGC()) || item2._0024iGC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int p4 = param2.get_Item(i);
				ActorBufBase actorBufBase = item2._0024ihC(p4);
				if (actorBufBase == null)
				{
					flag = false;
					break;
				}
				if (i < count)
				{
					int num3 = p1.m_triggerInfo.Param5.get_Item(i);
					if (actorBufBase._0024xK() < num3)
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

	private bool _0024KOA(BattleEventTrigger p1, BattleEventBufAttach p2)
	{
		ConfigDataBattleEventTriggerInfo triggerInfo = p1.m_triggerInfo;
		if (!triggerInfo.Param2.Contains(p2.BufId))
		{
			return false;
		}
		BattleActorBase battleActorBase = _0024Dt._0024OVC(p2.ActorId);
		if (battleActorBase == null || !triggerInfo.Param1.Contains((int)battleActorBase._0024BGC()))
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
			if (num == p2.BufId)
			{
				num3 = p2.NewLevel;
			}
			else
			{
				ActorBufBase actorBufBase = battleActorBase._0024ihC(num);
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
		bool p3 = triggerInfo.Param3.Count > 0 && triggerInfo.Param3.get_Item(0).X == 1;
		return p1._0024YYA(p2.ActorId, p3, triggerInfo.Param4.get_Item(0));
	}

	private bool _0024lOA(BattleEventTrigger p1, int p2, int p3)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param2;
		int num = p1.m_triggerInfo.Param4.get_Item(0);
		if (p1.m_triggerInfo.Param5.Count == 0)
		{
			return false;
		}
		foreach (int item in p1.m_triggerInfo.Param5)
		{
			if (item > 0)
			{
				return false;
			}
		}
		if (!param2.Contains(p3))
		{
			return false;
		}
		if (!param.Contains(p2))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024Dt._0024rVC())
		{
			if (item2._0024wgC() != p2 || !param.Contains(item2._0024wgC()) || item2._0024iGC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int p4 = param2.get_Item(i);
				if (item2._0024ihC(p4) != null)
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

	private bool _0024LOA(BattleEventTrigger p1, int p2, int p3)
	{
		RepeatedField<int> param = p1.m_triggerInfo.Param1;
		RepeatedField<int> param2 = p1.m_triggerInfo.Param2;
		int num = p1.m_triggerInfo.Param4.get_Item(0);
		if (p1.m_triggerInfo.Param5.Count == 0)
		{
			return false;
		}
		foreach (int item in p1.m_triggerInfo.Param5)
		{
			if (item > 0)
			{
				return false;
			}
		}
		if (!param2.Contains(p3))
		{
			return false;
		}
		BattleActorBase battleActorBase = _0024Dt._0024OVC(p2);
		if (battleActorBase == null)
		{
			return false;
		}
		if (battleActorBase._0024iGC())
		{
			return false;
		}
		if (!param.Contains((int)battleActorBase._0024BGC()))
		{
			return false;
		}
		int num2 = 0;
		foreach (BattleActorChar item2 in _0024Dt._0024QVC())
		{
			if (item2._0024wgC() != p2 || !param.Contains((int)item2._0024BGC()) || item2._0024iGC())
			{
				continue;
			}
			bool flag = true;
			for (int i = 0; i < param2.Count; i++)
			{
				int p4 = param2.get_Item(i);
				if (item2._0024ihC(p4) != null)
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

	private bool _0024mOA(BattleEventTrigger p1, BattleEventOnBattleCtxTempParamSet p2)
	{
		if (p2 == null)
		{
			return false;
		}
		int p3 = p1.m_triggerInfo.Param1.get_Item(0);
		int num = p1.m_triggerInfo.Param2.get_Item(0);
		int num2 = p1.m_triggerInfo.Param4.get_Item(0);
		int num3 = m_compBasicCtx._0024KEC(p3);
		return num switch
		{
			0 => num3 == num2, 
			1 => num3 > num2, 
			2 => num3 >= num2, 
			3 => num3 < num2, 
			4 => num3 <= num2, 
			5 => num3 != num2, 
			_ => false, 
		};
	}

	private bool _0024MOA(BattleEventTrigger p1, BattleEventChangeMoralePoint p2)
	{
		if (p2 == null)
		{
			return false;
		}
		int p3 = p1.m_triggerInfo.Param1.get_Item(0);
		int p4 = p1.m_triggerInfo.Param2.get_Item(0);
		int newValue = p2.NewValue;
		bool flag = _0024nOA(p3, newValue, p4);
		if (!flag)
		{
			return false;
		}
		if (p1.m_triggerInfo.Param4.Count > 0 && p1.m_triggerInfo.Param5.Count > 0)
		{
			int p5 = p1.m_triggerInfo.Param4.get_Item(0);
			int p6 = p1.m_triggerInfo.Param5.get_Item(0);
			flag = _0024nOA(p5, newValue, p6);
		}
		return flag;
	}

	private static bool _0024nOA(int p1, int p2, int p3)
	{
		return p1 switch
		{
			0 => p2 == p3, 
			1 => p2 > p3, 
			2 => p2 >= p3, 
			3 => p2 < p3, 
			4 => p2 <= p3, 
			5 => p2 != p3, 
			_ => false, 
		};
	}

	private bool _0024NOA(BattleEventTrigger p1)
	{
		int num = p1.m_triggerInfo.Param2.get_Item(0);
		foreach (int item in p1.m_triggerInfo.Param1)
		{
			if (!(_0024Dt._0024OVC(item, p2: true) is BattleActorFacilitie battleActorFacilitie))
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
