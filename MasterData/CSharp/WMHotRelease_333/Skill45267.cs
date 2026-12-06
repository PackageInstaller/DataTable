using System.Collections.Generic;

public class Skill45267 : PassiveSkillCtrl
{
	private int _maxReducePercent = -60;

	private int _everyStepAddPercent = 20;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_maxReducePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_everyStepAddPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, unitCtrl.model.unitForce))
		{
			List<GridVector> list = GridPathHelper.FindPath(unitCtrl, unitCtrl.model.OriginPos, unitCtrl.model.pos, 0);
			int count = list.Count;
			int num = count * _everyStepAddPercent + _maxReducePercent;
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.DamageChangePercent += num;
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
