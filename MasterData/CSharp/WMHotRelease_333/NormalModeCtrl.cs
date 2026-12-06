using System.Collections.Generic;

public class NormalModeCtrl : BaseBattleModeCtrl
{
	private MapData _mapData;

	private int _winPoint;

	private int _losePoint;

	private Dictionary<int, int> _deadCountInGroup = new Dictionary<int, int>();

	private Dictionary<int, int> _deadCountInCorps = new Dictionary<int, int>();

	private int _enterAreaCorpsId;

	private int _goalAreaId;

	private List<int> _goalCardIds = new List<int>();

	private List<Dictionary<string, object>> _selfRecord = new List<Dictionary<string, object>>();

	public NormalModeCtrl()
	{
		Init();
		BattleEventSystem.Inst.AddEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.AddEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.AddEventListener(18, OnUnitRetreat, this);
		BattleEventSystem.Inst.AddEventListener(120, OnWinPointChange, this);
		if (MapCtrl.inst.mapData.id == "0002007")
		{
			BattleEventSystem.Inst.AddEventListener(47, OnProcessEnd, this);
		}
		_mapData = MapCtrl.inst.mapData;
		BattleEventSystem.Inst.AddEventListener(4, OnUnitDead, this);
		if (!HasGridReachCondition())
		{
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		BattleEventSystem.Inst.RemoveEventListener(48, OnBattleEndCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(21, OnRoundEnd, this);
		BattleEventSystem.Inst.RemoveEventListener(18, OnUnitRetreat, this);
		BattleEventSystem.Inst.RemoveEventListener(120, OnWinPointChange, this);
		if (MapCtrl.inst.mapData.id == "0002007")
		{
			BattleEventSystem.Inst.RemoveEventListener(47, OnProcessEnd, this);
		}
		BattleEventSystem.Inst.RemoveEventListener(4, OnUnitDead, this);
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		int dynamicId = param.IntList.get_Item(0);
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(dynamicId);
		if (!(unitCtrl == null))
		{
			RecordWinPoint(unitCtrl.model.winPoint);
			int counterGroupdId = unitCtrl.model.counterGroupdId;
			if (!_deadCountInGroup.ContainsKey(counterGroupdId))
			{
				_deadCountInGroup.set_Item(counterGroupdId, 0);
			}
			_deadCountInGroup.get_Item(counterGroupdId)++;
			int corpsIndex = unitCtrl.model.unitForcesData.corpsIndex;
			if (!_deadCountInCorps.ContainsKey(corpsIndex))
			{
				_deadCountInCorps.set_Item(corpsIndex, 0);
			}
			if (!unitCtrl.model.IsSummoned)
			{
				_deadCountInCorps.get_Item(corpsIndex)++;
			}
		}
	}

	private void OnProcessEnd(int id, IParam param)
	{
		BattleProcessEndParam battleProcessEndParam = param as BattleProcessEndParam;
		if (battleProcessEndParam.Type == PerformProcessType.Attack || battleProcessEndParam.Type == PerformProcessType.Skill)
		{
			for (int i = 0; i < battleProcessEndParam.ProcessTargets.Count; i++)
			{
				if (UnitForcesManager.Inst.IsPlayerFriend(battleProcessEndParam.ProcessTargets.get_Item(i).model.unitForce))
				{
					BattleFinish(isCharacterWin: false);
					break;
				}
			}
		}
		else if ((battleProcessEndParam.Type == PerformProcessType.AttackBack || battleProcessEndParam.Type == PerformProcessType.SkillBack) && UnitForcesManager.Inst.IsPlayerFriend(battleProcessEndParam.Actor.model.unitForce))
		{
			BattleFinish(isCharacterWin: false);
		}
	}

	public virtual void OnBattleEndCheck(int id, IParam param)
	{
		BattleEndCheckParam battleEndCheckParam = param as BattleEndCheckParam;
		if (!BattleEndCheckByBattleEdit(battleEndCheckParam))
		{
			if (_mapData.winConditionTypes.Count > 0 && CheckSpecialWinCondition())
			{
				battleEndCheckParam.IsEnd = true;
				battleEndCheckParam.IsVictory = true;
			}
			else if (_mapData.failConditionTypes.Count > 0 && CheckSpeciakFailCondition())
			{
				battleEndCheckParam.IsEnd = true;
				battleEndCheckParam.IsVictory = false;
			}
		}
	}

	private void OnUnitRetreat(int eventId, IParam param)
	{
		BattleUnitRetreatEvtParam battleUnitRetreatEvtParam = param as BattleUnitRetreatEvtParam;
		RecordWinPoint(battleUnitRetreatEvtParam.winPoint);
	}

	private void OnWinPointChange(int eventId, IParam param)
	{
		OnlyIntNumberEvtParam onlyIntNumberEvtParam = param as OnlyIntNumberEvtParam;
		RecordWinPoint(onlyIntNumberEvtParam.param);
	}

	protected override void AfterGoalUIFinished()
	{
		if (MapCtrl.inst.mapData.isLockUnits && !BaseBattleScene.inst.FromVideo)
		{
			BattleUI.inst.OnClickStartBattle();
		}
		CheckMapGuide();
	}

	private void CheckMapGuide()
	{
		if (BaseBattleScene.inst.FromVideo)
		{
			return;
		}
		string id = MapCtrl.inst.mapData.id;
		IReadOnlyDictionary<string, string> mapsDicByKey = LogicCache.GetMapsDicByKey(id);
		if (id == "0001004")
		{
			GuideTrainScript1004 guideTrainScript = new GuideTrainScript1004();
			guideTrainScript.Start();
		}
		else if (id == "010101" && !MapData.haveGuide)
		{
			InArmy1_1GuideScript inArmy1_1GuideScript = new InArmy1_1GuideScript();
			inArmy1_1GuideScript.Start();
		}
		else if (id == "010102" && !MapData.haveGuide)
		{
			GuideScript004 guideScript = new GuideScript004();
			guideScript.Start();
		}
		else if (id == "010103" && FeatureUnlockManager.FeatureLocked(FeatureType.AutoBattle))
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.set_Item("featrueId", (object)79);
			RpcClient.inst.RpcWithoutBack("main.logic_unlock_function.on_lock_feature", dictionary);
			LocalPlayer.inst.model.RefreshHaveShowFeatrue(new List<FeatureType> { FeatureType.AutoBattle });
			GuideScript005 guideScript2 = new GuideScript005();
			guideScript2.Start();
		}
		else if (id == "0001005" && !MapData.haveGuide)
		{
			GuideTrainScript1005 guideTrainScript2 = new GuideTrainScript1005();
			guideTrainScript2.Start();
		}
		else if (id == "0001006" && !MapData.haveGuide)
		{
			GuideTrainScript1006 guideTrainScript3 = new GuideTrainScript1006();
			guideTrainScript3.Start();
		}
		else if (id == "0001008" && !MapData.haveGuide)
		{
			GuideTrainScript1008 guideTrainScript4 = new GuideTrainScript1008();
			guideTrainScript4.Start();
		}
		if (mapsDicByKey.ContainsKey("first_need_guide") && !string.IsNullOrEmpty(mapsDicByKey.get_Item("first_need_guide")) && !MapData.haveGuide)
		{
			string[] array = mapsDicByKey.get_Item("first_need_guide").Split(':');
			if (array.Length == 2)
			{
				GuideDictionaryType guideType = (GuideDictionaryType)int.Parse(array[0]);
				GuideDictionaryDialogCtrl dialog = GuideDictionaryDialogCtrl.GetDialog();
				dialog.Init(guideType, null, int.Parse(array[1]));
			}
		}
	}

	public bool CheckSpecialWinCondition()
	{
		for (int i = 0; i < _mapData.winConditionTypes.Count; i++)
		{
			SpecialWinConditionType specialWinConditionType = _mapData.winConditionTypes.get_Item(i);
			string[] array = _mapData.winConditionParams.get_Item(i);
			switch (specialWinConditionType)
			{
			case SpecialWinConditionType.KillCountInGroup:
			{
				int num3 = int.Parse(array[0]);
				int num4 = int.Parse(array[1]);
				if (num3 == 0)
				{
					return _checkForceArmyAllDead.CheckGroupArmyAllDead(num4);
				}
				return _deadCountInGroup.ContainsKey(num4) && _deadCountInGroup.get_Item(num4) >= num3;
			}
			case SpecialWinConditionType.ArmorUnderPercent:
			{
				int markId = int.Parse(array[0]);
				int num6 = int.Parse(array[1]);
				BaseUnitCtrl unitByMarkId = UnitManager.Inst.GetUnitByMarkId(markId);
				if (unitByMarkId == null)
				{
					return true;
				}
				return (float)(int)unitByMarkId.model.Hp * 1f / (float)(int)unitByMarkId.model.MaxHp * 100f < (float)num6;
			}
			case SpecialWinConditionType.CorpsIntoArea:
				return CheckCorpsIntoArea(_enterAreaCorpsId, _goalAreaId);
			case SpecialWinConditionType.WinPoint:
			{
				int num5 = int.Parse(array[0]);
				return _winPoint > num5;
			}
			case SpecialWinConditionType.KillCardIds:
			{
				for (int j = 0; j < array.Length; j++)
				{
					int cardId = int.Parse(array[j]);
					List<BaseUnitCtrl> unitsByCardId = UnitManager.Inst.GetUnitsByCardId(cardId);
					for (int k = 0; k < unitsByCardId.Count; k++)
					{
						if (unitsByCardId.get_Item(k) == null || unitsByCardId.get_Item(k).model.IsDead)
						{
							return true;
						}
					}
				}
				break;
			}
			case SpecialWinConditionType.ArmorOverPercent:
			{
				int num = int.Parse(array[0]);
				int num2 = int.Parse(array[1]);
				bool result = false;
				{
					foreach (KeyValuePair<int, BaseUnitCtrl> dicUnit in UnitManager.Inst.DicUnits)
					{
						BaseUnitCtrl value = dicUnit.Value;
						if (value.model.counterGroupdId == num)
						{
							result = true;
							if ((float)(int)value.model.Hp * 1f / (float)(int)value.model.MaxHp * 100f < (float)num2)
							{
								return false;
							}
						}
					}
					return result;
				}
			}
			}
		}
		return false;
	}

	public bool CheckSpeciakFailCondition()
	{
		for (int i = 0; i < _mapData.failConditionTypes.Count; i++)
		{
			SpecialFailConditionType specialFailConditionType = _mapData.failConditionTypes.get_Item(i);
			string[] array = _mapData.failConditionParams.get_Item(i);
			switch (specialFailConditionType)
			{
			case SpecialFailConditionType.DeadCountInCorps:
			{
				int num2 = int.Parse(array[0]);
				int key = int.Parse(array[1]);
				return _deadCountInCorps.ContainsKey(key) && _deadCountInCorps.get_Item(key) > num2;
			}
			case SpecialFailConditionType.CorpsIntoArea:
				return CheckCorpsIntoArea(_enterAreaCorpsId, _goalAreaId);
			case SpecialFailConditionType.FailPoint:
			{
				int num = int.Parse(array[0]);
				return _losePoint > num;
			}
			}
		}
		return false;
	}

	private void OnUnitDead(int eventId, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntList.Add(battleUnitDeadEvtParam.victimDynamicId);
		RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, null, TriggerFrom.BattleModel, 0, 0, battleData, finishOnTrigger: false);
	}

	private bool HasDeadCountCondition()
	{
		return _mapData.winConditionTypes.Contains(SpecialWinConditionType.KillCountInGroup) || _mapData.failConditionTypes.Contains(SpecialFailConditionType.DeadCountInCorps);
	}

	private bool HasGridReachCondition()
	{
		if (_mapData.winConditionTypes.Contains(SpecialWinConditionType.CorpsIntoArea))
		{
			int index = _mapData.winConditionTypes.IndexOf(SpecialWinConditionType.CorpsIntoArea);
			string[] array = _mapData.winConditionParams.get_Item(index);
			_enterAreaCorpsId = int.Parse(array[0]);
			string[] array2 = array[1].Split('_');
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[0] == "0")
				{
					break;
				}
				_goalCardIds.Add(int.Parse(array2[i]));
			}
			_goalAreaId = int.Parse(array[2]);
			return true;
		}
		if (_mapData.failConditionTypes.Contains(SpecialFailConditionType.CorpsIntoArea))
		{
			int index2 = _mapData.failConditionTypes.IndexOf(SpecialFailConditionType.CorpsIntoArea);
			string[] array3 = _mapData.winConditionParams.get_Item(index2);
			_enterAreaCorpsId = int.Parse(array3[0]);
			string[] array4 = array3[1].Split('_');
			for (int j = 0; j < array4.Length; j++)
			{
				if (array4[0] == "0")
				{
					break;
				}
				_goalCardIds.Add(int.Parse(array4[j]));
			}
			_goalAreaId = int.Parse(array3[2]);
			return true;
		}
		return false;
	}

	private bool CheckCorpsIntoArea(int corpsIndex, int areaId)
	{
		foreach (KeyValuePair<int, BaseUnitModel> dicUnitModel in UnitManager.Inst.DicUnitModels)
		{
			BaseUnitModel value = dicUnitModel.Value;
			if (!value.IsSummoned && value.unitForcesData.corpsIndex == corpsIndex && (_goalCardIds.Count == 0 || _goalCardIds.Contains(value.cardId)))
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(value.pos);
				if (byPos == null || byPos.data.groupId != areaId)
				{
					return false;
				}
			}
		}
		return true;
	}

	private void RecordWinPoint(int addPoint)
	{
		if (addPoint >= 0)
		{
			_winPoint += addPoint;
		}
		else
		{
			_losePoint -= addPoint;
		}
	}

	public override void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _selfRecord.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
		}
		else
		{
			_winPoint = int.Parse(dictionary.get_Item("_winPoint").ToString());
		}
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_winPoint", _winPoint);
		_selfRecord.Record(dictionary);
	}
}
