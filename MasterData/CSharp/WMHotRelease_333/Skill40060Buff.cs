using System.Collections.Generic;

public class Skill40060Buff : PassiveSkillCtrl
{
	private int _skillId;

	private int _distance;

	private int _count;

	private List<BaseUnitCtrl> _selfForceLand = new List<BaseUnitCtrl>();

	private List<BaseUnitCtrl> _targets = new List<BaseUnitCtrl>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_skillId = int.Parse(_skill.skBase.SkillParameter[0]);
		_distance = int.Parse(_skill.skBase.SkillParameter[1]);
		_count = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(49, OnBeforePerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 49);
	}

	private void OnBeforePerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _dynamicId || skillCheckParam.SkillInfo.ID != _skillId)
		{
			return;
		}
		List<BaseUnitCtrl> allAliveUnitByTypeWithoutSelf = UnitManager.Inst.GetAllAliveUnitByTypeWithoutSelf(_unit.model.unitForce, _unit.model.dynamicId);
		for (int i = 0; i < allAliveUnitByTypeWithoutSelf.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByTypeWithoutSelf.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) <= _distance)
			{
				_selfForceLand.Add(baseUnitCtrl);
			}
		}
		LogicUtils.GetRandomTargets(_selfForceLand, _targets, _count);
		for (int j = 0; j < _targets.Count; j++)
		{
			BaseUnitCtrl target = _targets.get_Item(j);
			for (int k = 0; k < _skill.skBase.BuffData.Count; k++)
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, target, _skill.skBase.BuffData.get_Item(k));
			}
		}
		_selfForceLand.Clear();
		_targets.Clear();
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
		_skillEventListener.RawRemoveListener(performData, 49);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
