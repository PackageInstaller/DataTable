using System.Collections.Generic;

public class Skill40207 : PassiveSkillCtrl
{
	private int _distance;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(22, OnUnitLeave, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 22);
		AddGridBuff();
	}

	private void OnUnitReachGrid(int eventId, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _dynamicId && battleReachGridEvtParam.isChangePos)
		{
			RawTriggerCommand.CreateAndExcute(battleReachGridEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		}
	}

	private void AddGridBuff()
	{
		List<GridVector> rangeGrids = GridVectorHelper.GetRangeGrids(_distance, _unit.model.pos);
		for (int i = 0; i < rangeGrids.Count; i++)
		{
			BuffGridMobilityCost.inst.AddData(rangeGrids.get_Item(i), _unit.model, 0);
		}
	}

	private void OnUnitLeave(int eventId, IParam param)
	{
		BattleUnitLeaveEvtParam battleUnitLeaveEvtParam = param as BattleUnitLeaveEvtParam;
		if (battleUnitLeaveEvtParam.dynamicId == _dynamicId)
		{
			RawTriggerCommand.CreateAndExcute(battleUnitLeaveEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
	}

	public override void ExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			AddGridBuff();
		}
		else
		{
			BuffGridMobilityCost.inst.RemoveData(_unit.model);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		BuffGridMobilityCost.inst.RemoveData(_unit.model);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 22);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
