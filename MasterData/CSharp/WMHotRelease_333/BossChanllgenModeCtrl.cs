using System;
using System.Collections.Generic;
using UnityEngine;

public class BossChanllgenModeCtrl : NormalModeCtrl
{
	private BossChanllengeScorePanelCtrl _bossChanllengeScorePanelCtrl;

	private float _damageScorePercent = 1f;

	private List<int> _allUnitAddBuffList = new List<int>();

	private List<int> _friendUnitAddBuffList = new List<int>();

	private List<int> _enemyUnitAddBuffList = new List<int>();

	private List<int> _bossUnitAddBuffList = new List<int>();

	private List<ArmySoldier> _suggestSoldierList = new List<ArmySoldier>();

	private Dictionary<AttributeType, int> _addAttributeDic;

	private MapData _mapData;

	private List<int> _records = new List<int>();

	public int NowScore { get; private set; }

	public BossChanllgenModeCtrl()
	{
		_mapData = MapCtrl.inst.mapData;
		if (!string.IsNullOrEmpty(LogicCache.DicBossMapsConfig.get_Item(_mapData.id).get_Item("damage_score_pecent")))
		{
			_damageScorePercent = float.Parse(LogicCache.DicBossMapsConfig.get_Item(_mapData.id).get_Item("damage_score_pecent")) / 100f;
		}
		string[] thisWeekSuggestSoldierType = BossMapItemCtrl.GetThisWeekSuggestSoldierType(_mapData.bossId, _mapData.bossShowCount);
		string[] array = thisWeekSuggestSoldierType;
		foreach (string s in array)
		{
			_suggestSoldierList.Add((ArmySoldier)int.Parse(s));
		}
		if (_suggestSoldierList.Count != 0)
		{
			_addAttributeDic = BossMapItemCtrl.GetThisWeekSuggestAddPercent(_mapData.bossId, _mapData.bossShowCount);
		}
		IReadOnlyDictionary<string, string> thisWeekBossAddBuff = BossMapItemCtrl.GetThisWeekBossAddBuff(_mapData.id, _mapData.bossShowCount);
		if (thisWeekBossAddBuff.Count != 0)
		{
			if (!string.IsNullOrEmpty(thisWeekBossAddBuff.get_Item("all_add_buff")))
			{
				string[] array2 = thisWeekBossAddBuff.get_Item("all_add_buff").Split(';');
				foreach (string s2 in array2)
				{
					_allUnitAddBuffList.Add(int.Parse(s2));
				}
			}
			if (!string.IsNullOrEmpty(thisWeekBossAddBuff.get_Item("player_add_buff")))
			{
				string[] array3 = thisWeekBossAddBuff.get_Item("player_add_buff").Split(';');
				foreach (string s3 in array3)
				{
					_friendUnitAddBuffList.Add(int.Parse(s3));
				}
			}
			if (!string.IsNullOrEmpty(thisWeekBossAddBuff.get_Item("little_enemy_add_buff")))
			{
				string[] array4 = thisWeekBossAddBuff.get_Item("little_enemy_add_buff").Split(';');
				foreach (string s4 in array4)
				{
					_enemyUnitAddBuffList.Add(int.Parse(s4));
				}
			}
			if (!string.IsNullOrEmpty(thisWeekBossAddBuff.get_Item("boss_add_buff")))
			{
				string[] array5 = thisWeekBossAddBuff.get_Item("boss_add_buff").Split(';');
				foreach (string s5 in array5)
				{
					_bossUnitAddBuffList.Add(int.Parse(s5));
				}
			}
		}
		BattleEventSystem.Inst.AddEventListener(0, OnRoundBegin, this);
		BattleEventSystem.Inst.AddEventListener(8, OnRoleEnter, this);
		BattleEventSystem.Inst.AddEventListener(124, OnGetRealDamge, this);
	}

	private void OnGetRealDamge(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if ((!(afterCalculateDamageParam.Attacker == null) || !UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, afterCalculateDamageParam.AttackerUnitForces)) && (!(afterCalculateDamageParam.Attacker != null) || !UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, afterCalculateDamageParam.Attacker.model.unitForce)) && !(afterCalculateDamageParam.Target == null) && UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, afterCalculateDamageParam.Target.model.unitForce))
		{
			TriggerParam triggerParam = new TriggerParam();
			triggerParam.IntValue = (int)((float)afterCalculateDamageParam.DamageValue * _damageScorePercent);
			RawTriggerCommand.CreateAndExcute(afterCalculateDamageParam.PerformData, null, TriggerFrom.BattleModel, 0, 1, triggerParam, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		NowScore += param.IntValue;
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		NowScore -= param.IntValue;
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		_bossChanllengeScorePanelCtrl.RefreshPanel(NowScore);
	}

	private void OnRoundBegin(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		if (battleRoundEvtParam.currentRound != 1)
		{
			return;
		}
		if (_bossChanllengeScorePanelCtrl == null)
		{
			BattleUI.inst.BossChanllengeScorePanelAnthor.SetActive(value: true);
			_bossChanllengeScorePanelCtrl = BossChanllengeScorePanelCtrl.Show(BattleUI.inst.BossChanllengeScorePanelAnthor.transform);
			_bossChanllengeScorePanelCtrl.RefreshPanel(NowScore);
		}
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.playerUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item in allAliveUnitByType)
		{
			AddSuggestSoldier(battleRoundEvtParam.PerformData, item);
			UnitAddBuff(battleRoundEvtParam.PerformData, item);
		}
		List<BaseUnitCtrl> allAliveUnitByType2 = UnitManager.Inst.GetAllAliveUnitByType(UnitForcesManager.Inst.enemyUnitForces, exceptBlock: true);
		foreach (BaseUnitCtrl item2 in allAliveUnitByType2)
		{
			UnitAddBuff(battleRoundEvtParam.PerformData, item2);
		}
	}

	private void OnRoleEnter(int id, IParam param)
	{
		BattleRoleEnterEvtParam battleRoleEnterEvtParam = param as BattleRoleEnterEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleRoleEnterEvtParam.DynamicId);
		AddSuggestSoldier(battleRoleEnterEvtParam.PerformData, unitCtrl);
		UnitAddBuff(battleRoleEnterEvtParam.PerformData, unitCtrl);
	}

	public override void OnDestroy()
	{
		BattleEventSystem.Inst.RemoveEventListener(0, OnRoundBegin, this);
		BattleEventSystem.Inst.RemoveEventListener(8, OnRoleEnter, this);
		BattleEventSystem.Inst.RemoveEventListener(124, OnGetRealDamge, this);
		base.OnDestroy();
	}

	private void AddSuggestSoldier(PerformData performData, BaseUnitCtrl baseUnit)
	{
		if (_suggestSoldierList.Count == 0 || UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, baseUnit.model.unitForce) || !_suggestSoldierList.Contains(baseUnit.model.ArmySoldier))
		{
			return;
		}
		foreach (KeyValuePair<AttributeType, int> item in _addAttributeDic)
		{
			int changeValue = Mathf.FloorToInt((float)(baseUnit.model.GetOrigin(item.Key) * item.Value) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, -1, baseUnit, item.Key, changeValue);
			if (item.Key == AttributeType.Hp)
			{
				RawChangeAttributeCommand.CreateAndExcute(performData, -1, baseUnit, AttributeType.MaxHp, changeValue);
			}
			else if (item.Key == AttributeType.Armor)
			{
				RawChangeAttributeCommand.CreateAndExcute(performData, -1, baseUnit, AttributeType.MaxArmor, changeValue);
			}
		}
	}

	private void UnitAddBuff(PerformData performData, BaseUnitCtrl baseUnit)
	{
		foreach (int allUnitAddBuff in _allUnitAddBuffList)
		{
			StatusData statusData = new StatusData();
			statusData.Id = allUnitAddBuff;
			statusData.TargetIsSelf = false;
			RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData);
		}
		if (UnitForcesManager.Inst.IsEnemy(UnitForcesManager.Inst.playerUnitForces, baseUnit.model.unitForce))
		{
			if (baseUnit.model.isBoss)
			{
				foreach (int bossUnitAddBuff in _bossUnitAddBuffList)
				{
					StatusData statusData2 = new StatusData();
					statusData2.Id = bossUnitAddBuff;
					statusData2.TargetIsSelf = false;
					RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData2);
				}
				SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Tactics, 45251, 0);
				Type type = Type.GetType(skillInfo.skBase.SkillLogic);
				PassiveSkillCtrl passiveSkillCtrl = Activator.CreateInstance(type) as PassiveSkillCtrl;
				passiveSkillCtrl.Init(baseUnit, skillInfo);
				passiveSkillCtrl.Start(performData);
				baseUnit.model.TacticsSkill.Add(skillInfo.Clone());
				return;
			}
			{
				foreach (int enemyUnitAddBuff in _enemyUnitAddBuffList)
				{
					StatusData statusData3 = new StatusData();
					statusData3.Id = enemyUnitAddBuff;
					statusData3.TargetIsSelf = false;
					RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData3);
				}
				return;
			}
		}
		foreach (int friendUnitAddBuff in _friendUnitAddBuffList)
		{
			StatusData statusData4 = new StatusData();
			statusData4.Id = friendUnitAddBuff;
			statusData4.TargetIsSelf = false;
			RawAddBuffCommand.CreateAndExcute(performData, null, baseUnit, statusData4);
		}
	}

	public override void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (BattleEndCheckByBattleEdit(battleEndCheckParam))
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = true;
		}
		else if (_mapData.winConditionTypes.Count > 0 && CheckSpecialWinCondition())
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = true;
		}
		else if (_mapData.failConditionTypes.Count > 0 && CheckSpeciakFailCondition())
		{
			battleEndCheckParam.IsEnd = true;
			battleEndCheckParam.IsVictory = true;
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _records.Undo();
		if (num != -1)
		{
			NowScore = num;
			_bossChanllengeScorePanelCtrl.RefreshPanel(NowScore);
		}
	}

	public override void Record()
	{
		base.Record();
		_records.Record(NowScore);
	}
}
