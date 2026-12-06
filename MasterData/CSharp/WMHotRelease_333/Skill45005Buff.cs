using System.Collections.Generic;

public class Skill45005Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _percent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_percent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(59, OnAfterDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (!(onAfterDamageEventParam.attacker == null) && onAfterDamageEventParam.attacker.model.dynamicId == _unit.model.dynamicId && onAfterDamageEventParam.damageType != DamageType.Splash)
		{
			List<BaseUnitCtrl> splashTargets = FindTargetHelper.GetSplashTargets(_unit, onAfterDamageEventParam.target, onAfterDamageEventParam.hitPos, _distance, ArmyType.Land);
			for (int i = 0; i < splashTargets.Count; i++)
			{
				RawSplashAttackCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.attacker, splashTargets.get_Item(i), _percent, needTimelineEvent: false, string.Empty);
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
	}
}
