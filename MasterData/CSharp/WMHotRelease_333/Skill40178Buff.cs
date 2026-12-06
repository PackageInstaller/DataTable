using System.Collections.Generic;

public class Skill40178Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _percent;

	private List<BaseUnitCtrl> result = new List<BaseUnitCtrl>();

	private SkillEventListener _skillEventListener;

	private List<BaseUnitCtrl> damageUnits = new List<BaseUnitCtrl>();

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
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != _unit.model.dynamicId || onAfterDamageEventParam.damageType != DamageType.Warning)
		{
			return;
		}
		result.Clear();
		if (_skill.Lv >= 2)
		{
			damageUnits.Clear();
			List<GridVector> sudokuGrids = GridVectorHelper.GetSudokuGrids(_distance, onAfterDamageEventParam.target.model.pos);
			for (int i = 0; i < sudokuGrids.Count; i++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(sudokuGrids.get_Item(i));
				if (byPos != null && byPos.hasUnit)
				{
					BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
					if (!damageUnits.Contains(unitCtrl) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.IsEnemyForce(unitCtrl.model))
					{
						damageUnits.Add(unitCtrl);
						result.Add(unitCtrl);
					}
				}
			}
		}
		else
		{
			result = FindTargetHelper.GetSplashTargets(_unit, onAfterDamageEventParam.target, onAfterDamageEventParam.hitPos, _distance, ArmyType.Land);
		}
		for (int j = 0; j < result.Count; j++)
		{
			RawSplashAttackCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.attacker, result.get_Item(j), _percent, needTimelineEvent: false, string.Empty);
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
		result.Clear();
		_skillEventListener.Clear();
	}
}
