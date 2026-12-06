using System.Collections.Generic;
using UnityEngine;

public class SkillStatus410 : BaseSkillStatus, ITrigger
{
	private int _addDamagePercent = 25;

	private bool _triggerAddDamage;

	private int _addDamageValue;

	private int _behindUnitId = -1;

	private List<Dictionary<string, object>> _selfRecords = new List<Dictionary<string, object>>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addDamagePercent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(124, OnGetRealDamage, this);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 124);
		AddEventListener(performData, 59);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 124);
		RemoveEventListener(performData, 59);
	}

	public void OnGetRealDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		BaseUnitModel model = Target.model;
		if (afterCalculateDamageParam.Attacker == null || afterCalculateDamageParam.Attacker.model.dynamicId != model.dynamicId || !DamageHelper.CheckIsActiveDamage(afterCalculateDamageParam.DamageType) || !model.pos.IsHorizontalOrVertical(afterCalculateDamageParam.Target.model.pos))
		{
			return;
		}
		BaseUnitModel model2 = afterCalculateDamageParam.Target.model;
		GridVector pos = ((model.pos.x != model2.pos.x) ? (model2.pos + ((model2.pos.x <= model.pos.x) ? GridVector.LEFT : GridVector.RIGHT)) : (model2.pos + ((model2.pos.y <= model.pos.y) ? GridVector.BOTTOM : GridVector.TOP)));
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
		if (byPos != null && byPos.hasUnit)
		{
			BaseUnitModel curUnit = byPos.curUnit;
			if (model.IsEnemyForce(curUnit) && curUnit.ArmyTypes.Contains(ArmyType.Land))
			{
				int intValue = Mathf.FloorToInt((float)(afterCalculateDamageParam.DamageValue * _addDamagePercent) * 0.01f);
				TriggerParam triggerParam = new TriggerParam();
				triggerParam.BoolValue = true;
				triggerParam.IntValue = intValue;
				triggerParam.StringValue = curUnit.dynamicId.ToString();
				RawTriggerCommand.CreateAndExcute(afterCalculateDamageParam.PerformData, Target, TriggerFrom.Buff, StatusId, 0, triggerParam, finishOnTrigger: false);
			}
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		if (_triggerAddDamage)
		{
			OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
			if (onAfterDamageEventParam.attacker.model.dynamicId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(onAfterDamageEventParam.damageType))
			{
				RawPassiveDamageCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, UnitManager.Inst.GetUnitCtrl(_behindUnitId), DamageType.AddDamage, _addDamageValue);
				TriggerParam triggerParam = new TriggerParam();
				triggerParam.BoolValue = false;
				triggerParam.IntValue = _addDamageValue;
				triggerParam.StringValue = _behindUnitId.ToString();
				RawTriggerCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, Target, TriggerFrom.Buff, StatusId, 1, triggerParam, finishOnTrigger: false);
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_behindUnitId = int.Parse(param.StringValue);
			_addDamageValue = param.IntValue;
		}
		else
		{
			_behindUnitId = -1;
			_addDamageValue = 0;
		}
		_triggerAddDamage = param.BoolValue;
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_behindUnitId = -1;
			_addDamageValue = 0;
		}
		else
		{
			_behindUnitId = int.Parse(param.StringValue);
			_addDamageValue = param.IntValue;
		}
		_triggerAddDamage = !param.BoolValue;
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void Record()
	{
		base.Record();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("_triggerAddDamage", _triggerAddDamage ? 1 : 0);
		dictionary.Add("_behindUnitId", _behindUnitId);
		dictionary.Add("_addDamageValue", _addDamageValue);
		Dictionary<string, object> data = dictionary;
		_selfRecords.Record(data);
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		Dictionary<string, object> dictionary = _selfRecords.Undo();
		if (dictionary != null)
		{
			_triggerAddDamage = dictionary.get_Item("_triggerAddDamage").ToString() == "1";
			_behindUnitId = int.Parse(dictionary.get_Item("_behindUnitId").ToString());
			_addDamageValue = int.Parse(dictionary.get_Item("_addDamageValue").ToString());
		}
	}
}
