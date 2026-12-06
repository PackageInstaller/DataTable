using System.Collections.Generic;
using Game.Render.Object;
using UnityEngine;

public class SkillStatus85 : BaseSkillStatus, ITrigger
{
	public int _range;

	private SkillCounter _percent;

	private int _lineId;

	private int _subDamagePercent;

	private bool _needShowLine;

	private List<GridVector> _totalGrids;

	private BaseUnitCtrl _lastTarget;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_range = int.Parse(_statusInfo.ParamArr[0]);
		_percent = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_percent.SetTimes(int.Parse(_statusInfo.ParamArr[1]));
		_subDamagePercent = int.Parse(_statusInfo.ParamArr[2]);
		_totalGrids = GridVectorHelper.GetRangeGrids(_range, GridVector.zero);
		_totalGrids.Add(GridVector.zero);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(3, OnVirtualMove, this);
		InitEventListenerInfo(78, OnCancelSelectTarget, this);
		InitEventListenerInfo(79, OnCancelSelectTarget, this);
		InitEventListenerInfo(80, OnVirtualMoveStateStart, this);
		InitEventListenerInfo(37, OnVirtualMoveStateEnd, this);
		InitEventListenerInfo(16, OnStaticSelectUnit, this);
		InitEventListenerInfo(84, OnAfterCalculateDamage, this);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		if ((int)Target.model.Armor > 0)
		{
			AddEventListener(performData, 43);
			AddEventListener(performData, 3);
			AddEventListener(performData, 78);
			AddEventListener(performData, 79);
			AddEventListener(performData, 80);
			AddEventListener(performData, 37);
			AddEventListener(performData, 16);
			AddEventListener(performData, 84);
			AddEventListener(performData, 59);
		}
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 3);
		RemoveEventListener(performData, 78);
		RemoveEventListener(performData, 79);
		RemoveEventListener(performData, 80);
		RemoveEventListener(performData, 37);
		RemoveEventListener(performData, 16);
		RemoveEventListener(performData, 84);
		RemoveEventListener(performData, 59);
	}

	public override void Destroy()
	{
		base.Destroy();
		HideLine();
		HideEdge();
	}

	private void OnCancelSelectTarget(int id, IParam param)
	{
		SelectTargetParam selectTargetParam = param as SelectTargetParam;
		if (!(selectTargetParam.attacker == null) && !(selectTargetParam.attacker == selectTargetParam.target))
		{
			HideLine();
		}
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId || beforeDamageParam.Target.model.pos.ManhattanDistanceTo(Target.model.pos) > _range || beforeDamageParam.Target.model.IsEnemyForce(Target.model.unitForce) || !beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Land) || (beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.Warning && beforeDamageParam.Type != DamageType.TargetCombo && beforeDamageParam.Type != DamageType.AddDamage))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (unitCtrl == null || (beforeDamageParam.Type == DamageType.SkillDamage && (unitCtrl.skillCtrl.GetActiveSkill(beforeDamageParam.SkillId) == null || unitCtrl.skillCtrl.GetActiveSkill(beforeDamageParam.SkillId).SkillInfo.skBase.SkillRangeType != SkillRangeType.Single)) || (int)Target.model.Armor <= 0)
		{
			return;
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		if (!(previewUnit.TransferTarget != null))
		{
			previewUnit.TransferPercent = _percent.GetCounterTimes();
			previewUnit.TransferTarget = Target;
			if (Target.model.cardId == 1133)
			{
				previewUnit.TimeLineString = "SkillAppend_1b";
			}
			else
			{
				previewUnit.TimeLineString = "SkillAppend_1a";
			}
			OnTriggerInterveneParam onTriggerInterveneParam = new OnTriggerInterveneParam();
			onTriggerInterveneParam.Attacker = Target;
			onTriggerInterveneParam.Target = beforeDamageParam.Target;
			onTriggerInterveneParam.PerformData = beforeDamageParam.PerformData;
			BattleEventSystem.Inst.DispatchEvent(82, onTriggerInterveneParam);
			if (!previewUnit.IgnoreIntervene)
			{
				_needShowLine = true;
				ShowLine(beforeDamageParam.Target);
			}
		}
	}

	public void OnVirtualMove(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleReachGridEvtParam.dynamicId);
		CheckLine(unitCtrl, battleReachGridEvtParam.toPos);
	}

	private void OnVirtualMoveStateStart(int id, IParam param)
	{
		OnlyUnitIdEvtParam onlyUnitIdEvtParam = param as OnlyUnitIdEvtParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(onlyUnitIdEvtParam.dynamicId);
		CheckLine(unitCtrl, unitCtrl.model.pos);
		if (unitCtrl != _attacker && UnitForcesManager.Inst.IsFriend(unitCtrl.model.unitForce, _attacker.model.unitForce))
		{
			ShowEdge(_attacker.model.pos);
		}
	}

	private void OnVirtualMoveStateEnd(int eventId, IParam param)
	{
		HideLine();
		HideEdge();
	}

	private void OnStaticSelectUnit(int eventId, IParam param)
	{
		BattleStaticSelectUnitEvtParam battleStaticSelectUnitEvtParam = param as BattleStaticSelectUnitEvtParam;
		if (battleStaticSelectUnitEvtParam.IsStart)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(battleStaticSelectUnitEvtParam.DynamicId);
			CheckLine(unitCtrl, unitCtrl.model.pos);
			if (unitCtrl != _attacker && UnitForcesManager.Inst.IsFriend(unitCtrl.model.unitForce, _attacker.model.unitForce))
			{
				ShowEdge(_attacker.model.pos);
			}
		}
		else
		{
			HideLine();
			HideEdge();
		}
	}

	private void CheckLine(BaseUnitCtrl moveUnit, GridVector curPos)
	{
		if (!(Target == moveUnit) && (int)Target.model.Armor > 0)
		{
			if (curPos.ManhattanDistanceTo(Target.model.pos) > _range)
			{
				HideLine();
			}
			else if (moveUnit.model.ArmyTypes.Contains(ArmyType.Land) && !moveUnit.model.IsEnemyForce(Target.model.unitForce))
			{
				ShowLine(moveUnit);
			}
		}
	}

	private void HideLine()
	{
		if (_lineId != 0 && UnitsIndicatorLine.inst.Recycle(_lineId))
		{
			Target.view.RevertColor();
			Target.view.HideOutline();
			_lineId = 0;
		}
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (afterCalculateDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			afterCalculateDamageParam.DamageValue = Mathf.FloorToInt((float)(afterCalculateDamageParam.DamageValue * (100 - _subDamagePercent)) * 0.01f);
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (UnitForcesManager.Inst.IsFriend(onAfterDamageEventParam.target.model.unitForce, Target.model.unitForce))
		{
			if (_needShowLine)
			{
				_needShowLine = false;
			}
			else
			{
				HideLine();
			}
		}
	}

	public void RawChangeTransferPercent(PerformData performData, int changePercent)
	{
		_percent.RawChangeCount(performData, isSet: false, changePercent);
	}

	public void RawChangeRange(PerformData performData, int changeValue)
	{
		TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
		battleData.IntValue = changeValue;
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, battleData, finishOnTrigger: false);
	}

	public int GetRange()
	{
		return _range;
	}

	private void ShowLine(BaseUnitCtrl target)
	{
		if (RoundManager.inst.IsPlayerTurn)
		{
			if (_lastTarget != target)
			{
				HideLine();
			}
			if (_lineId == 0)
			{
				_lastTarget = target;
				_lineId = UnitsIndicatorLine.inst.ShowSpecialLine(Target, target, IndicatorType.AidDefend, null);
				Target.view.ShowOutline(Define.AidDefendOutlineColor);
				Target.view.SetFlashColor(Define.AidDefendFlashStartColor, Define.AidDefendFlashEndColor);
				Target.view.ShowSelectLit();
			}
		}
	}

	private void ShowEdge(GridVector centerPos)
	{
		List<GridVector> list = new List<GridVector>();
		for (int i = 0; i < _totalGrids.Count; i++)
		{
			GridVector pos = _totalGrids.get_Item(i) + centerPos;
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			if (byPos != null && byPos.data.isAttackRange)
			{
				list.Add(_totalGrids.get_Item(i));
			}
		}
		MapGridEdge.inst.PrepareShow(list, centerPos);
	}

	private void HideEdge()
	{
		MapGridEdge.inst.Hide();
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		_range += param.IntValue;
		_totalGrids = GridVectorHelper.GetRangeGrids(_range, GridVector.zero);
		_totalGrids.Add(GridVector.zero);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		_range -= param.IntValue;
		_totalGrids = GridVectorHelper.GetRangeGrids(_range, GridVector.zero);
		_totalGrids.Add(GridVector.zero);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
