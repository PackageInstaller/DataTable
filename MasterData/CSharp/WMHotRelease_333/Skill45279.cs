using System.Collections.Generic;

public class Skill45279 : PassiveSkillCtrl
{
	private int _range;

	private int _nowSelectTargetId = -1;

	private int _beforeSelectTargetId = -1;

	private int _statusId = 500;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_range = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
		_skillEventListener.RawAddListener(performData, 43);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 10);
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		List<BaseUnitCtrl> surroundingUnits = FindTargetHelper.GetSurroundingUnits(_unit, _range);
		bool flag = false;
		foreach (BaseUnitCtrl item in surroundingUnits)
		{
			if (UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, item.model.unitForce) && item.model.ArmyTypes.Contains(ArmyType.Land))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			RawAddBuffCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type) && !beforeDamageParam.Target.model.isBlock)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_nowSelectTargetId);
			if (unitCtrl != null && !unitCtrl.model.IsDead && unitCtrl.BuffContainer.CheckHadBuff(_statusId))
			{
				RawRemoveBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, unitCtrl, null, _skill.skBase.BuffData.get_Item(1).Id);
			}
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
			previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(1));
			TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
			battleData.IntValue = beforeDamageParam.Target.model.dynamicId;
			RawTriggerCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_beforeSelectTargetId = _nowSelectTargetId;
		_nowSelectTargetId = param.IntValue;
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_nowSelectTargetId = _beforeSelectTargetId;
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
