using System.Collections.Generic;

public class Skill40249 : PassiveSkillCtrl
{
	private int _subDamagePercent;

	private int _targetStatusId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_subDamagePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_targetStatusId = _skill.skBase.BuffData.get_Item(0).Id;
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId || !_unit.BuffContainer.CheckHadBuff(_targetStatusId) || (beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.BeatBackDamage && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.Splash && beforeDamageParam.Type != DamageType.Warning && beforeDamageParam.Type != DamageType.TargetCombo && beforeDamageParam.Type != DamageType.AddDamage))
		{
			return;
		}
		PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
		previewUnit.DamageChangePercent -= _subDamagePercent;
		List<BaseUnitCtrl> skillTargets = SkillTargetsHelper.GetSkillTargets(_unit.model, _skill.skBase, _unit.model.pos);
		foreach (BaseUnitCtrl item in skillTargets)
		{
			RawAddBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, item, _skill.skBase.BuffData.get_Item(1));
			RawAddBuffCommand.CreateAndExcute(beforeDamageParam.PerformData, _unit, item, _skill.skBase.BuffData.get_Item(2));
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
		_skillEventListener.RawRemoveListener(performData, 43);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
