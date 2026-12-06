using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class ActiveSkillCtrl : IUndo
{
	public BaseSkillCDCtrl CDCtrl;

	public SkillInfo SkillInfo;

	protected BaseUnitCtrl _unit;

	protected Dictionary<string, SkillPerformLogic> _skillLogicDic = new Dictionary<string, SkillPerformLogic>();

	protected Dictionary<string, SkillPerformLogic> _phaseLogicDic = new Dictionary<string, SkillPerformLogic>();

	protected List<string> _phaseList = new List<string>();

	protected int _inActiveCount = 1;

	private int _changeRangeValue;

	public List<GridVector> RangeGrids = new List<GridVector>();

	private List<Dictionary<string, object>> _records = new List<Dictionary<string, object>>();

	public bool SkillDisabled { get; protected set; }

	public int ChangeRangeValue
	{
		[CompilerGenerated]
		get
		{
			return _changeRangeValue;
		}
	}

	public virtual void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		UndoCtrl.inst.Add(this);
		SkillInfo = skill;
		_unit = unit;
		if (skill.skBase.CDType == SkillCDType.CD)
		{
			CDCtrl = new SkillCDCtrl();
		}
		else if (skill.skBase.CDType == SkillCDType.Charge2)
		{
			CDCtrl = new SkillCharge2Ctrl();
		}
		else
		{
			CDCtrl = new SkillChargeCtrl();
		}
		CDCtrl.Init(_unit.model.dynamicId, skill);
		for (int i = 0; i < skill.skBase.PerformData.Count; i++)
		{
			SkillPerformData skillPerformData = skill.skBase.PerformData.get_Item(i);
			SkillPerformLogic skillPerformLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as SkillPerformLogic;
			skillPerformLogic.Init(skillPerformData, unit);
			_skillLogicDic.Add(skillPerformData.Id, skillPerformLogic);
		}
		for (int j = 0; j < skill.skBase.PerformPhasesData.Count; j++)
		{
			SkillPerformData skillPerformData2 = skill.skBase.PerformPhasesData.get_Item(j);
			SkillPerformLogic skillPerformLogic2 = Activator.CreateInstance(Type.GetType(skillPerformData2.SkillPerformName)) as SkillPerformLogic;
			skillPerformLogic2.Init(skillPerformData2, unit);
			_phaseLogicDic.Add(skillPerformData2.Id, skillPerformLogic2);
		}
		if (SkillInfo.skBase.BuffData.Count > 0)
		{
			if (!SkillInfo.skBase.isReckonInAction)
			{
				BattleEventSystem.Inst.AddEventListener(50, OnAfterPerformCheck, this);
			}
			else
			{
				BattleEventSystem.Inst.AddEventListener(85, OnAfterActedAddBuff, this);
			}
		}
		RangeGrids.Clear();
		RangeGrids.AddRange(SkillInfo.skBase.rangeGrids);
		Active();
	}

	public virtual void Start(PerformData performData)
	{
		if (performData != null)
		{
			List<StatusData> startBuffData = SkillInfo.skBase.StartBuffData;
			for (int i = 0; i < startBuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, startBuffData.get_Item(i));
			}
		}
	}

	public virtual void Active()
	{
		if (_inActiveCount > 0)
		{
			_inActiveCount--;
			if (_inActiveCount == 0)
			{
				SkillDisabled = false;
			}
		}
	}

	public virtual void InActive()
	{
		_inActiveCount++;
		if (_inActiveCount == 1)
		{
			SkillDisabled = true;
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || battleUnitActEndAddBuff.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID == SkillInfo.ID)
		{
			if (SkillInfo.skBase.SkillTargets.ContainsKey(SkillTargets.Grids))
			{
				CheckAddGridBuff(battleUnitActEndAddBuff.PerformData, skillCheckParam.SkillGridTargets);
			}
			else
			{
				CheckAddBuff(battleUnitActEndAddBuff.PerformData, skillCheckParam.SkillTargets);
			}
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID == SkillInfo.ID)
		{
			if (SkillInfo.skBase.SkillTargets.ContainsKey(SkillTargets.Grids))
			{
				CheckAddGridBuff(performCheckParam.PerformData, skillCheckParam.SkillGridTargets);
			}
			else
			{
				CheckAddBuff(performCheckParam.PerformData, skillCheckParam.SkillTargets);
			}
		}
	}

	public void RefreshSkillCD()
	{
		CDCtrl.AfterSkillTrigger();
	}

	public void SetSkillReady()
	{
		CDCtrl.SetSkillReady();
	}

	public void SetSkillReadyDebug()
	{
		CDCtrl.SetSkillReadyDebug();
	}

	public virtual void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPerform(data, targets, dynamicParam, hitPos);
	}

	public virtual void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		GetPerform(data, targets);
	}

	protected virtual void CheckAddGridBuff(PerformData data, List<MapGridItemCtrl> targets)
	{
		List<StatusData> buffData = SkillInfo.skBase.BuffData;
		for (int i = 0; i < buffData.Count; i++)
		{
			StatusData statusData = buffData.get_Item(i);
			if (statusData.TargetIsSelf)
			{
				AddBuffCommand(data, _unit, _unit, statusData);
				continue;
			}
			for (int j = 0; j < targets.Count; j++)
			{
				GridAddBuffCommand(data, _unit, targets.get_Item(j), statusData);
			}
		}
	}

	protected virtual void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
		List<StatusData> buffData = SkillInfo.skBase.BuffData;
		for (int i = 0; i < buffData.Count; i++)
		{
			StatusData statusData = buffData.get_Item(i);
			if (statusData.TargetIsSelf)
			{
				AddBuffCommand(data, _unit, _unit, statusData);
			}
			else if (statusData.IsTargetGrid)
			{
				for (int j = 0; j < targets.Count; j++)
				{
					MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(targets.get_Item(j).model.pos);
					GridAddBuffCommand(data, _unit, byPos, statusData);
				}
			}
			else
			{
				for (int k = 0; k < targets.Count; k++)
				{
					AddBuffCommand(data, _unit, targets.get_Item(k), statusData);
				}
			}
		}
	}

	protected virtual void GetPhases(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		List<SkillPerformData> performPhasesData = SkillInfo.skBase.PerformPhasesData;
		if (performPhasesData != null && performPhasesData.Count != 0)
		{
			string text = "0";
			do
			{
				text = ((!_phaseLogicDic.get_Item(text).PerformData.IsPhase) ? _phaseLogicDic.get_Item(text).CreatePerform(data, targets, hitPos) : (_phaseLogicDic.get_Item(text) as SkillPhases).AddPhase(_phaseList));
			}
			while (!(text == "-1"));
		}
	}

	protected virtual void GetPhases(PerformData data, List<MapGridItemCtrl> targets)
	{
		List<SkillPerformData> performPhasesData = SkillInfo.skBase.PerformPhasesData;
		if (performPhasesData != null && performPhasesData.Count != 0)
		{
			string text = "0";
			do
			{
				text = ((!_phaseLogicDic.get_Item(text).PerformData.IsPhase) ? _phaseLogicDic.get_Item(text).CreatePerform(data, targets) : (_phaseLogicDic.get_Item(text) as SkillPhases).AddPhase(_phaseList));
			}
			while (!(text == "-1"));
		}
	}

	protected virtual string GetTimelineName(SkillInfo skillInfo)
	{
		return SkillInfo.skBase.skillPerform;
	}

	private void GetPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPhases(data, targets, hitPos);
		string timelineName = GetTimelineName(SkillInfo);
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, timelineName, damageType, _phaseList);
		_phaseList.Clear();
		GetGridBombPerformData(data, targets);
		if ((SkillInfo.skBase.SkillType == SkillType.Attack || SkillInfo.skBase.SkillType == SkillType.Recover) && targets.Count > 1)
		{
			HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData.Init(_unit, targets, "hit", SkillInfo.skBase.SkillType == SkillType.Recover);
			data.AppendPerform(battleData);
		}
		if (_skillLogicDic.Count > 0)
		{
			string text = "0";
			do
			{
				if (EditorDebug.NeedShowLog())
				{
					Debug.Log("<color=#FFFFFF>" + SkillInfo.ID + "执行Perform：</color>" + _skillLogicDic.get_Item(text).PerformData.SkillPerformName);
				}
				text = _skillLogicDic.get_Item(text).CreatePerform(data, targets, hitPos);
			}
			while (!(text == "-1") && CheckNextPerformId(text));
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void GetPerform(PerformData data, List<MapGridItemCtrl> targets)
	{
		GetPhases(data, targets);
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, SkillInfo.skBase.skillPerform, DamageType.SkillDamage, _phaseList);
		_phaseList.Clear();
		if (_skillLogicDic.Count > 0)
		{
			string text = "0";
			do
			{
				text = _skillLogicDic.get_Item(text).CreatePerform(data, targets);
			}
			while (!(text == "-1") && CheckNextPerformId(text));
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	protected void GetGridBombPerformData(PerformData data, List<BaseUnitCtrl> targets)
	{
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			List<GridVector> redPos;
			if (SkillInfo.skBase.SkillReadyState == "SkillTargetFieldReadyState")
			{
				BaseUnitCtrl baseUnitCtrl = targets.get_Item(targets.Count - 1);
				List<GridVector> ranges = MapGridRange.CalcRange(SkillInfo.skBase.SkillReadyStateParam);
				string[] array = SkillInfo.skBase.SkillReadyStateParam.Split(';');
				GridRangeType gridRangeType = (GridRangeType)int.Parse(array[0]);
				SkillIndicatorData skillRange = SkillIndicator.GetSkillRange(_unit.model, baseUnitCtrl.model.pos, SkillInfo.skBase.SkillType, SkillInfo.skBase.indicatorType, gridRangeType, SkillInfo.skBase.rangeGridsFilter, ranges);
				redPos = skillRange.GetRedPos(baseUnitCtrl.model.pos);
			}
			else
			{
				GridVector pos = _unit.model.pos;
				redPos = SkillIndicator.GetSkillRange(_unit.model, SkillInfo.skBase, pos).GetRedPos(pos);
			}
			GridBombPerformData battleData = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData.TimelineEvent = "bombOnGrids";
			battleData.CreateRandomBomb(_unit, redPos, string.Empty);
			data.AppendPerform(battleData);
		}
	}

	protected bool CheckNextPerformId(string performId)
	{
		if (!_skillLogicDic.ContainsKey(performId))
		{
			return false;
		}
		string[] nextPerform = _skillLogicDic.get_Item(performId).PerformData.NextPerform;
		for (int i = 0; i < nextPerform.Length; i++)
		{
			if (nextPerform[i] == performId)
			{
				Debug.LogError("严重错误：技能" + SkillInfo.ID + "的perform_info配置错误，nextperform id不能配置和当前一样");
				return false;
			}
		}
		return true;
	}

	protected void AddBuffCommand(PerformData data, BaseUnitCtrl attacker, BaseUnitCtrl target, StatusData buff)
	{
		RawAddBuffCommand.CreateAndExcute(data, attacker, target, buff);
	}

	protected void GridAddBuffCommand(PerformData data, BaseUnitCtrl attacker, MapGridItemCtrl target, StatusData buff)
	{
		RawAddBuffCommand.CreateAndExcute(data, attacker, target, buff);
	}

	public virtual void SkillEnterCD(PerformData performData)
	{
		if (SkillInfo.skBase.CDType == SkillCDType.CD)
		{
			ActiveSkillEnterCDCheckParam eventParamData = BattleDataPool.Inst.GetEventParamData<ActiveSkillEnterCDCheckParam>();
			eventParamData.Unit = _unit;
			eventParamData.SkillId = SkillInfo.ID;
			eventParamData.PerformData = performData;
			BattleEventSystem.Inst.DispatchEvent(111, eventParamData);
			ChangeActiveSkillCDData battleData = BattleDataPool.Inst.GetBattleData<ChangeActiveSkillCDData>();
			if (eventParamData.SetCD >= 0)
			{
				battleData.Init(_unit, SkillInfo.ID, eventParamData.SetCD);
			}
			else if (eventParamData.ChangeCD != 0)
			{
				int cd = (CDCtrl as SkillCDCtrl).MaxCD + eventParamData.ChangeCD;
				battleData.Init(_unit, SkillInfo.ID, cd);
			}
			else
			{
				int maxCD = (CDCtrl as SkillCDCtrl).MaxCD;
				battleData.Init(_unit, SkillInfo.ID, maxCD);
			}
			BattleDataPool.Inst.ClearEventParamData(eventParamData);
			battleData.PreExcute();
			performData.AppendPerform(battleData);
		}
		else
		{
			ChargePowerData battleData2 = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
			battleData2.Init(_unit, SkillInfo.ID);
			battleData2.PreExcute();
			performData.AppendPerform(battleData2);
		}
	}

	public void ChangeSkillRange(int addRange)
	{
		if (SkillInfo.skBase.gridRangeType != GridRangeType.AttackRange && SkillInfo.skBase.gridRangeType != GridRangeType.WalkRange)
		{
			_changeRangeValue += addRange;
			AddSkillRange(_changeRangeValue);
		}
	}

	public void AddSkillRange(int addRange)
	{
		if (SkillInfo.skBase.gridRangeType != GridRangeType.AttackRange && SkillInfo.skBase.gridRangeType != GridRangeType.WalkRange)
		{
			RangeGrids = MapGridRange.CalcRange(SkillInfo.skBase.skillRangeStr, addRange);
		}
	}

	public virtual void Clear()
	{
		if (CDCtrl != null)
		{
			CDCtrl.Clear();
		}
		SkillDisabled = true;
		if (SkillInfo.skBase.BuffData.Count > 0 && _inActiveCount > 0)
		{
			BattleEventSystem.Inst.RemoveEventListener(85, OnAfterActedAddBuff, this);
		}
	}

	public static void ChangeAttackActiveSkillState(BaseUnitCtrl target, bool active)
	{
		if (target.model.ActiveSkill == null)
		{
			return;
		}
		for (int i = 0; i < target.model.ActiveSkill.Count; i++)
		{
			SkillInfo skillInfo = target.model.ActiveSkill.get_Item(i);
			if (skillInfo.skBase.SkillType == SkillType.Attack)
			{
				ActiveSkillCtrl activeSkill = target.skillCtrl.GetActiveSkill(skillInfo.ID);
				if (active)
				{
					activeSkill.Active();
				}
				else
				{
					activeSkill.InActive();
				}
			}
		}
	}

	public virtual void Undo(PerformData performData)
	{
		Dictionary<string, object> dictionary = _records.Undo();
		if (dictionary == null)
		{
			this.RemoveUndo();
			return;
		}
		_inActiveCount = int.Parse(dictionary.get_Item("_inActiveCount").ToString());
		SkillDisabled = dictionary.get_Item("SkillDisabled").ToString() == "1";
		int num = int.Parse(dictionary.get_Item("_changeRangeValue").ToString());
		if (num != _changeRangeValue)
		{
			_changeRangeValue = num;
			AddSkillRange(_changeRangeValue);
		}
	}

	public virtual void Record()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_inActiveCount", _inActiveCount);
		dictionary.Add("_changeRangeValue", _changeRangeValue);
		dictionary.Add("SkillDisabled", SkillDisabled ? 1 : 0);
		Dictionary<string, object> data = dictionary;
		_records.Record(data);
	}
}
