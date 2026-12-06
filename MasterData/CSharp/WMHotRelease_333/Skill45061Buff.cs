using System.Collections.Generic;

public class Skill45061Buff : PassiveSkillCtrl
{
	private int _percent;

	private SkillSearchUnitAroundPos _searchComponent;

	private int _distance = 1;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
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
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != _unit.model.dynamicId || onAfterDamageEventParam.damageType == DamageType.None || onAfterDamageEventParam.damageType == DamageType.Splash)
		{
			return;
		}
		FaceInFive virtualFaceToInFiveDirection = FaceHelper.GetVirtualFaceToInFiveDirection(onAfterDamageEventParam.target, _unit);
		List<int> list = _searchComponent.OnSearch(onAfterDamageEventParam.target.model.pos);
		float num = _unit.model.pos.DistanceTo(onAfterDamageEventParam.target.model.pos);
		for (int i = 0; i < list.Count; i++)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(list.get_Item(i));
			if (UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, unitCtrl.model.unitForce) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
			{
				FaceInFive virtualFaceToInFiveDirection2 = FaceHelper.GetVirtualFaceToInFiveDirection(onAfterDamageEventParam.target, unitCtrl);
				float num2 = _unit.model.pos.DistanceTo(unitCtrl.model.pos);
				if (virtualFaceToInFiveDirection == FaceInFive.Front && virtualFaceToInFiveDirection2 == FaceInFive.Behind)
				{
					AddDamage(onAfterDamageEventParam, unitCtrl);
				}
				else if (virtualFaceToInFiveDirection == FaceInFive.Behind && virtualFaceToInFiveDirection2 == FaceInFive.Front)
				{
					AddDamage(onAfterDamageEventParam, unitCtrl);
				}
				else if (virtualFaceToInFiveDirection == FaceInFive.Side && num2 > num)
				{
					AddDamage(onAfterDamageEventParam, unitCtrl);
				}
			}
		}
	}

	private void AddDamage(OnAfterDamageEventParam data, BaseUnitCtrl target)
	{
		RawSplashAttackCommand.CreateAndExcute(data.PerformData, data.attacker, target, _percent, needTimelineEvent: false, string.Empty);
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
		_searchComponent.OnClear();
		_skillEventListener.Clear();
	}
}
