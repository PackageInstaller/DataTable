using System.Collections.Generic;

public class SkillStatus474 : BaseSkillStatus, ITrigger
{
	private int _addRange = 1;

	private int _currentCount = 1;

	private int _buffId = 462;

	private List<int> _selfRecords = new List<int>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addRange = int.Parse(_statusInfo.ParamArr[0]);
		_currentCount = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(0, OnBattleRound, this);
		InitEventListenerInfo(4, OnUnitDead, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 0);
		AddEventListener(performData, 4);
		AddEventListener(performData, 43);
		RawChangeAllShootRange(performData, Target, _addRange);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 0);
		RemoveEventListener(performData, 4);
		RemoveEventListener(performData, 43);
		RawChangeAllShootRange(performData, Target, -_addRange);
	}

	private void RawChangeAllShootRange(PerformData performData, BaseUnitCtrl unit, int changeValue)
	{
		ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, -1);
		List<SkillInfo> activeSkill = unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).skBase.CanChangeRange)
			{
				ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, activeSkill.get_Item(i).ID);
			}
		}
		SkillInfo commandSkill = unit.model.CommandSkill;
		if (commandSkill != null && commandSkill.skBase.CanChangeRange)
		{
			ChangeShotRangeData.RawChangeShootRange(performData, unit, changeValue, commandSkill.ID);
		}
	}

	public void OnBattleRound(int id, IParam param)
	{
		_currentCount = 1;
	}

	public void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (_currentCount > 0 && battleUnitDeadEvtParam.casterDynamicId == Target.model.dynamicId && battleUnitDeadEvtParam.damageType == DamageType.Warning)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		_currentCount--;
		ICounter counter = Target.BuffContainer.GetStatus(_buffId) as ICounter;
		counter.ChangeCount(1);
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		_currentCount++;
		ICounter counter = Target.BuffContainer.GetStatus(_buffId) as ICounter;
		counter.RevertCount(1);
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void HideBuffEffect()
	{
		base.HideBuffEffect();
		if ((object)Target != null)
		{
			Target.view.SetDefaultSkin();
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && (beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.SkillDamage || beforeDamageParam.Type == DamageType.Warning || beforeDamageParam.Type == DamageType.AttackBackDamage))
		{
			beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId).DamageAppendBuff.Add(_statusInfo.AppendStatus.get_Item(0));
		}
	}

	public override void Undo(PerformData performData)
	{
		base.Undo(performData);
		int num = _selfRecords.Undo();
		if (num != -1)
		{
			_currentCount = num;
		}
	}

	public override void Record()
	{
		base.Record();
		_selfRecords.Record(_currentCount);
	}
}
