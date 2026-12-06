using UnityEngine;

public class Skill40246 : PassiveSkillCtrl
{
	private int _perSubPercent;

	private int _maxSubPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_perSubPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_maxSubPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(46, OnFirstStrikeCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 46);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId != _unit.model.dynamicId || (beforeDamageParam.Type != DamageType.AttackDamage && beforeDamageParam.Type != DamageType.SkillDamage && beforeDamageParam.Type != DamageType.BeatBackDamage && beforeDamageParam.Type != DamageType.AttackBackDamage && beforeDamageParam.Type != DamageType.Splash && beforeDamageParam.Type != DamageType.Warning && beforeDamageParam.Type != DamageType.TargetCombo && beforeDamageParam.Type != DamageType.AddDamage))
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && FaceHelper.GetVirtualFaceTo(_unit, unitCtrl) == Face.Front)
		{
			int num = _unit.model.pos.ManhattanDistanceTo(unitCtrl.model.pos) - 1;
			if (num > 0)
			{
				int a = num * _perSubPercent;
				a = Mathf.Min(a, _maxSubPercent);
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent -= a;
			}
		}
	}

	private void OnFirstStrikeCheck(int eventId, IParam param)
	{
		FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
		if (firstStrikeCheckParam.Target.model.dynamicId == _unit.model.dynamicId && WeaponSelectAndAttackHelper.CheckTargetIsValid(_unit, firstStrikeCheckParam.Attacker, firstStrikeCheckParam.Attacker.model.pos, attackBack: true))
		{
			firstStrikeCheckParam.PerformData.IsFirstStrike = true;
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
		_skillEventListener.RawRemoveListener(performData, 46);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
