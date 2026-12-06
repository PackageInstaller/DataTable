using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class BattleStatisticsCtrl : ITrigger
{
	private Dictionary<int, int> _enterBattle = new Dictionary<int, int>();

	private Dictionary<int, int> _notDefeat = new Dictionary<int, int>();

	private Dictionary<int, int> _attackDamage = new Dictionary<int, int>();

	private Dictionary<int, int> _repairDamage = new Dictionary<int, int>();

	private Dictionary<int, int> _sufferAttackCount = new Dictionary<int, int>();

	private Dictionary<int, int> _playerCorpsSufferAttackCount = new Dictionary<int, int>();

	private Dictionary<int, int> _sufferDamage = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _defeatEnemy = new Dictionary<int, List<int>>();

	private Dictionary<int, int> _enemyBeDefeat = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _killEnemy = new Dictionary<int, List<int>>();

	private Dictionary<int, int> _useActiveSkill = new Dictionary<int, int>();

	private Dictionary<int, int> _triggerExtraMove = new Dictionary<int, int>();

	private int _maxDamageToEnemy;

	private int _maxSufferAttackCount;

	private int _maxSufferDamage;

	private int _maxRepair;

	private int _getSixNum;

	private int _maxDefeatInOneRound;

	private int _defeatBlockCount;

	private int _triggerInterveneCount;

	private int _defeatEnemyCountByCombo;

	private int _curRoundDefeatEnemyCount;

	public static BattleStatisticsCtrl Inst
	{
		[CompilerGenerated]
		get
		{
			return BaseBattleScene.inst.BattleStatistics;
		}
	}

	public BattleStatisticsCtrl()
	{
		BattleEventSystem.Inst.AddEventListener(118, OnRoleEnterPerform, this);
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.AddEventListener(47, ProcessEnd, this);
		BattleEventSystem.Inst.AddEventListener(82, TriggerIntervene, this);
		BattleEventSystem.Inst.AddEventListener(0, RoundBegin, this);
		BattleEventSystem.Inst.AddEventListener(21, RoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(3, UnitReachGrid, this);
		BattleEventSystem.Inst.AddEventListener(66, BattleEnd, this);
	}

	public void Destroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(118, OnRoleEnterPerform, this);
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
		BattleEventSystem.Inst.RemoveEventListener(47, ProcessEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(82, TriggerIntervene, this);
		BattleEventSystem.Inst.RemoveEventListener(0, RoundBegin, this);
		BattleEventSystem.Inst.RemoveEventListener(21, RoundEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(3, UnitReachGrid, this);
		BattleEventSystem.Inst.RemoveEventListener(66, BattleEnd, this);
	}

	public void Clear()
	{
		_enterBattle.Clear();
		_notDefeat.Clear();
		_attackDamage.Clear();
		_repairDamage.Clear();
		_sufferAttackCount.Clear();
		_playerCorpsSufferAttackCount.Clear();
		_sufferDamage.Clear();
		_defeatEnemy.Clear();
		_enemyBeDefeat.Clear();
		_killEnemy.Clear();
		_useActiveSkill.Clear();
		_triggerExtraMove.Clear();
		_maxDamageToEnemy = 0;
		_maxSufferAttackCount = 0;
		_maxSufferDamage = 0;
		_maxRepair = 0;
		_getSixNum = 0;
		_maxDefeatInOneRound = 0;
		_defeatBlockCount = 0;
		_triggerInterveneCount = 0;
		_defeatEnemyCountByCombo = 0;
	}

	public void OnRoleEnterPerform(int id, IParam param)
	{
		BattleRoleEnterEvtPerformParam battleRoleEnterEvtPerformParam = param as BattleRoleEnterEvtPerformParam;
		if (UnitForcesManager.Inst.IsPlayerFriend(battleRoleEnterEvtPerformParam.Force))
		{
			int cardId = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtPerformParam.DynamicId).model.cardId;
			if (!_enterBattle.ContainsKey(cardId))
			{
				_enterBattle.Add(cardId, 1);
			}
		}
	}

	public void OnDamage(BaseUnitCtrl victim, int casterId, int damage, DamageType type)
	{
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(casterId);
		int num = -1;
		if (unitCtrl != null)
		{
			num = unitCtrl.model.cardId;
		}
		int cardId = victim.model.cardId;
		if (num != -1)
		{
			if (_attackDamage.ContainsKey(num))
			{
				_attackDamage.get_Item(num) += damage;
			}
			else
			{
				_attackDamage.Add(num, damage);
			}
		}
		if (_sufferAttackCount.ContainsKey(cardId))
		{
			_sufferAttackCount.get_Item(cardId)++;
		}
		else
		{
			_sufferAttackCount.Add(cardId, 1);
		}
		if (_sufferDamage.ContainsKey(cardId))
		{
			_sufferDamage.get_Item(cardId) += damage;
		}
		else
		{
			_sufferDamage.Add(cardId, damage);
		}
		if (UnitForcesManager.Inst.IsPlayerCorps(victim.model.unitForcesData))
		{
			if (_playerCorpsSufferAttackCount.ContainsKey(cardId))
			{
				_playerCorpsSufferAttackCount.get_Item(cardId)++;
			}
			else
			{
				_playerCorpsSufferAttackCount.Add(cardId, 1);
			}
		}
	}

	public void OnRepair(BaseUnitCtrl target, int casterId, int repairValue, DamageType type)
	{
		if (casterId != -1)
		{
			int cardId = UnitManager.Inst.GetUnitCtrl(casterId).model.cardId;
			if (_repairDamage.ContainsKey(cardId))
			{
				_repairDamage.get_Item(cardId) += repairValue;
			}
			else
			{
				_repairDamage.Add(cardId, repairValue);
			}
		}
	}

	public void OnSkill40012GetNum6()
	{
		_getSixNum++;
	}

	public void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.casterDynamicId);
		BaseUnitCtrl unitCtrl2 = UnitManager.Inst.GetUnitCtrl(battleUnitDeadEvtParam.victimDynamicId);
		if (unitCtrl == null)
		{
			if (UnitForcesManager.Inst.enemyUnitForces == unitCtrl2.model.unitForce)
			{
				TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData.IntList.Add(unitCtrl2.model.cardId);
				battleData.IntList.Add(unitCtrl2.model.dynamicId);
				RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleStatistics, 0, 5, battleData, finishOnTrigger: false);
			}
		}
		else
		{
			if (!UnitForcesManager.Inst.IsPlayerCorps(unitCtrl.model.unitForcesData))
			{
				return;
			}
			if (unitCtrl2.model.isBlock)
			{
				RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleStatistics, 0, 1, null, finishOnTrigger: false);
			}
			if (UnitForcesManager.Inst.enemyUnitForces == unitCtrl2.model.unitForce)
			{
				TriggerParam battleData2 = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData2.IntList.Add(unitCtrl2.model.cardId);
				battleData2.IntList.Add(unitCtrl.model.cardId);
				battleData2.IntList.Add(unitCtrl2.model.dynamicId);
				RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleStatistics, 0, 0, battleData2, finishOnTrigger: false);
				if (battleUnitDeadEvtParam.damageType == DamageType.TargetCombo)
				{
					RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleStatistics, 0, 3, null, finishOnTrigger: false);
				}
			}
		}
	}

	private void ProcessEnd(int eventId, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (UnitForcesManager.Inst.IsPlayerCorps(battleProcessEndParam.Actor.model.unitForcesData) && battleProcessEndParam.Type == PerformProcessType.Skill && battleProcessEndParam.SkillId != -1)
		{
			if (_useActiveSkill.ContainsKey(battleProcessEndParam.SkillId))
			{
				_useActiveSkill.get_Item(battleProcessEndParam.SkillId)++;
			}
			else
			{
				_useActiveSkill.Add(battleProcessEndParam.SkillId, 1);
			}
		}
	}

	private void TriggerIntervene(int eventId, IParam param)
	{
		OnTriggerInterveneParam onTriggerInterveneParam = param as OnTriggerInterveneParam;
		if (UnitForcesManager.Inst.IsPlayerCorps(onTriggerInterveneParam.Attacker.model.unitForcesData))
		{
			TriggerData battleData = BattleDataPool.Inst.GetBattleData<TriggerData>();
			battleData.Init(onTriggerInterveneParam.Attacker, null, TriggerFrom.BattleStatistics, 0, 2, null);
			battleData.PreExcute();
			onTriggerInterveneParam.PerformData.AppendPerform(battleData);
		}
	}

	private void RoundBegin(int id, IParam param)
	{
		_curRoundDefeatEnemyCount = 0;
	}

	private void RoundEnd(int id, IParam param)
	{
		if (_curRoundDefeatEnemyCount > _maxDefeatInOneRound)
		{
			_maxDefeatInOneRound = _curRoundDefeatEnemyCount;
		}
	}

	private void UnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.isChangePos && UnitForcesManager.Inst.IsPlayerCorps(UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId).model.unitForcesData) && GameCtrl.inst.curBattleStateType == BattleStateType.ExtraMovePerformState)
		{
			BattleExtraMovePerformState battleExtraMovePerformState = GameCtrl.inst.GetCurBattleState() as BattleExtraMovePerformState;
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = ((battleExtraMovePerformState.SkillId != -1) ? battleExtraMovePerformState.SkillId : battleExtraMovePerformState.StatusId);
			RawTriggerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, null, TriggerFrom.BattleStatistics, 0, 4, battleData, finishOnTrigger: false);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		switch (index)
		{
		case 0:
		{
			int key2 = param.IntList.get_Item(0);
			int num = param.IntList.get_Item(1);
			int item2 = param.IntList.get_Item(2);
			_curRoundDefeatEnemyCount++;
			if (_defeatEnemy.ContainsKey(key2))
			{
				if (!_defeatEnemy.get_Item(key2).Contains(item2))
				{
					_defeatEnemy.get_Item(key2).Add(item2);
				}
			}
			else
			{
				_defeatEnemy.Add(key2, new List<int> { item2 });
			}
			if (!_enemyBeDefeat.ContainsKey(key2))
			{
				_enemyBeDefeat.Add(key2, num);
			}
			if (_killEnemy.ContainsKey(num))
			{
				if (!_killEnemy.get_Item(num).Contains(item2))
				{
					_killEnemy.get_Item(num).Add(item2);
				}
			}
			else
			{
				_killEnemy.Add(num, new List<int> { item2 });
			}
			break;
		}
		case 1:
			_defeatBlockCount++;
			break;
		case 2:
			_triggerInterveneCount++;
			break;
		case 3:
			_defeatEnemyCountByCombo++;
			break;
		case 4:
			if (_triggerExtraMove.ContainsKey(param.IntValue))
			{
				_triggerExtraMove.get_Item(param.IntValue)++;
			}
			else
			{
				_triggerExtraMove.Add(param.IntValue, 1);
			}
			break;
		case 5:
		{
			int key = param.IntList.get_Item(0);
			int item = param.IntList.get_Item(1);
			_curRoundDefeatEnemyCount++;
			if (_defeatEnemy.ContainsKey(key))
			{
				if (!_defeatEnemy.get_Item(key).Contains(item))
				{
					_defeatEnemy.get_Item(key).Add(item);
				}
			}
			else
			{
				_defeatEnemy.Add(key, new List<int> { item });
			}
			break;
		}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void BattleEnd(int id, IParam param)
	{
		BattleEndEvtParam battleEndEvtParam = param as BattleEndEvtParam;
		if (battleEndEvtParam.isVictory)
		{
			if (_curRoundDefeatEnemyCount > _maxDefeatInOneRound)
			{
				_maxDefeatInOneRound = _curRoundDefeatEnemyCount;
			}
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				_notDefeat.set_Item(allAliveUnitByType.get_Item(i).model.cardId, 1);
			}
		}
	}

	public int GetMVPCardId(List<int> cardIdList)
	{
		if (cardIdList.Count == 0)
		{
			return -1;
		}
		List<int> list = new List<int>();
		for (int i = 0; i < cardIdList.Count; i++)
		{
			List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(cardIdList.get_Item(i).ToString(), LogicCache.DicCardPictureConfig);
			IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(cardIdList.get_Item(i), LogicCache.DicCardConfig);
			if (dicByKey == null || (dicByKey.ContainsKey("is_show_finally") && dicByKey.get_Item("is_show_finally") == "0"))
			{
				continue;
			}
			for (int j = 0; j < listByKey.Count; j++)
			{
				if (!string.IsNullOrEmpty(listByKey.get_Item(j).get_Item("finallyDialog_pos")))
				{
					int item = int.Parse(listByKey.get_Item(j).get_Item("cardId"));
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
		}
		if (list.Count == 0)
		{
			return -1;
		}
		_maxDamageToEnemy = GetMaxNum(_attackDamage);
		_maxSufferAttackCount = GetMaxNum(_sufferAttackCount);
		_maxSufferDamage = GetMaxNum(_sufferDamage);
		_maxRepair = GetMaxNum(_repairDamage);
		Dictionary<int, int> cardScore = new Dictionary<int, int>();
		for (int k = 0; k < list.Count; k++)
		{
			int num = list.get_Item(k);
			int mVPScore = GetMVPScore(num);
			cardScore.set_Item(num, mVPScore);
		}
		list.Sort((int a, int b) =>
		{
			int num5 = cardScore.get_Item(a);
			int num6 = cardScore.get_Item(b);
			if (num5 > num6)
			{
				return -1;
			}
			return (num5 < num6) ? 1 : 0;
		});
		int num2 = cardScore.get_Item(list.get_Item(0));
		int num3 = 0;
		for (int num4 = 1; num4 < list.Count; num4++)
		{
			if (cardScore.get_Item(list.get_Item(num4)) < num2)
			{
				num3 = num4;
				break;
			}
		}
		if (num3 > 0)
		{
			return list.get_Item(Random.Range(0, num3 + 1));
		}
		return list.get_Item(0);
	}

	public int GetNewPlayerBattleMVPId()
	{
		int result = 0;
		foreach (KeyValuePair<int, int> item in _enterBattle)
		{
			result = item.Key;
		}
		return result;
	}

	private int GetMaxNum(Dictionary<int, int> dic)
	{
		int num = -1;
		foreach (KeyValuePair<int, int> item in dic)
		{
			if (item.Value > num)
			{
				num = item.Value;
			}
		}
		return num;
	}

	private int GetMVPScore(int cardId)
	{
		int num = 0;
		if (_enterBattle.ContainsKey(cardId))
		{
			num += 3;
		}
		if (_notDefeat.ContainsKey(cardId))
		{
			num += 3;
		}
		if (_attackDamage.ContainsKey(cardId) && _attackDamage.get_Item(cardId) == _maxDamageToEnemy)
		{
			num += 3;
		}
		if (_repairDamage.ContainsKey(cardId) && _repairDamage.get_Item(cardId) == _maxRepair)
		{
			num += 3;
		}
		if (_sufferAttackCount.ContainsKey(cardId) && _sufferAttackCount.get_Item(cardId) == _maxSufferAttackCount)
		{
			num += 3;
		}
		if (_sufferDamage.ContainsKey(cardId) && _sufferDamage.get_Item(cardId) == _maxSufferDamage)
		{
			num += 3;
		}
		return num;
	}

	public Dictionary<int, int> GetCharacterDefeatEnemy()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, List<int>> item in _defeatEnemy)
		{
			dictionary.Add(item.Key, item.Value.Count);
		}
		return dictionary;
	}

	public Dictionary<int, int> GetEnemyBeDefeated()
	{
		return _enemyBeDefeat;
	}

	public Dictionary<int, int> GetPlayerCorpsNotDefeat()
	{
		return _notDefeat;
	}

	public Dictionary<int, int> GetPlayerCorpsSufferAttackCount()
	{
		return _playerCorpsSufferAttackCount;
	}

	public Dictionary<int, int> GetPlayerCorpsUseActiveSkillInfo()
	{
		return _useActiveSkill;
	}

	public Dictionary<int, int> GetTriggerExtraMoveInfo()
	{
		return _triggerExtraMove;
	}

	public int GetSixNum()
	{
		return _getSixNum;
	}

	public int GetDefeatBlockCount()
	{
		return _defeatBlockCount;
	}

	public int GetTriggerInterveneCount()
	{
		return _triggerInterveneCount;
	}

	public int GetDefeatEnemyCountByCombo()
	{
		return _defeatEnemyCountByCombo;
	}

	public int GetMaxDefeatInOneRound()
	{
		return _maxDefeatInOneRound;
	}

	public Dictionary<int, int> GetRepairDamage()
	{
		return _repairDamage;
	}

	public Dictionary<int, int> GetAttackDamage()
	{
		return _attackDamage;
	}

	public Dictionary<int, int> GetSufferDamage()
	{
		return _sufferDamage;
	}

	public Dictionary<int, int> GetKillCount()
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, List<int>> item in _killEnemy)
		{
			dictionary.Add(item.Key, item.Value.Count);
		}
		return dictionary;
	}
}
