public class Skill45139 : PassiveSkillCtrl
{
	private int _buffTarget = -1;

	private int _buffId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
		_buffId = _skill.skBase.BuffData.get_Item(0).Id;
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.target.model.dynamicId != _unit.model.dynamicId || onAfterDamageEventParam.attacker == null)
		{
			return;
		}
		PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(onAfterDamageEventParam.attacker.model.dynamicId);
		if (!DamageHelper.IsDodge(previewUnit) && !previewUnit.IsImmune)
		{
			if (_buffTarget != onAfterDamageEventParam.attacker.model.dynamicId)
			{
				CheckRemoveLastBuff(onAfterDamageEventParam.PerformData);
				TriggerParam battleData = BattleDataPool.Inst.GetBattleData<TriggerParam>();
				battleData.IntList.Add(_buffTarget);
				battleData.IntList.Add(onAfterDamageEventParam.attacker.model.dynamicId);
				RawTriggerCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, battleData, finishOnTrigger: false);
			}
			RawAddBuffCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, _unit, onAfterDamageEventParam.attacker, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_buffTarget = param.IntList.get_Item(1);
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_buffTarget = param.IntList.get_Item(0);
	}

	private void CheckRemoveLastBuff(PerformData data)
	{
		if (_buffTarget != -1)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(_buffTarget, onlyAlive: true);
			if (!(unitCtrl == null) && unitCtrl.BuffContainer.CheckHadBuff(_buffId))
			{
				RawRemoveBuffCommand.CreateAndExcute(data, unitCtrl, null, _buffId);
			}
		}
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
		_skillEventListener.RawRemoveListener(performData, 59);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_buffTarget = -1;
	}
}
