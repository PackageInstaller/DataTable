using UnityEngine;

public class Skill45232 : PassiveSkillCtrl
{
	private int _changePercent;

	private SkillCounter _count;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_changePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		int times = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(84, OnAfterCalculateDamage, this);
		_count = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_count.SetTimes(times);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 84);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 84);
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (_count.GetCounterTimes() > 0 && afterCalculateDamageParam.Target.model.dynamicId == _unit.model.dynamicId && (afterCalculateDamageParam.DamageType == DamageType.AttackDamage || afterCalculateDamageParam.DamageType == DamageType.SkillDamage || afterCalculateDamageParam.DamageType == DamageType.BeatBackDamage || afterCalculateDamageParam.DamageType == DamageType.AttackBackDamage || afterCalculateDamageParam.DamageType == DamageType.Splash || afterCalculateDamageParam.DamageType == DamageType.Warning || afterCalculateDamageParam.DamageType == DamageType.TargetCombo || afterCalculateDamageParam.DamageType == DamageType.AddDamage) && !(afterCalculateDamageParam.Attacker == null))
		{
			Face virtualFaceTo = FaceHelper.GetVirtualFaceTo(_unit, afterCalculateDamageParam.Attacker);
			if (virtualFaceTo != Face.Behind)
			{
				afterCalculateDamageParam.DamageValue = Mathf.FloorToInt((float)(afterCalculateDamageParam.DamageValue * (100 + _changePercent)) * 0.01f);
				_count.RawChangeCount(afterCalculateDamageParam.PerformData, isSet: false, -1);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Clear()
	{
		base.Clear();
		SkillComponentManager.Inst.ClearComponent(_count);
		SkillComponentManager.Inst.ClearComponent(_skillEventListener);
	}
}
