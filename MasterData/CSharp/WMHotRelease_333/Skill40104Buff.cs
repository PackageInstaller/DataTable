using UnityEngine;

public class Skill40104Buff : PassiveSkillCtrl
{
	private int _repairChangePercent;

	private int _skillID;

	private int _repairArmorPercent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_repairChangePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillID = int.Parse(_skill.skBase.SkillParameter[1]);
		_repairArmorPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(51, OnBeforeRepair, this);
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 51);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnBeforeRepair(int id, IParam param)
	{
		RepairValueCheckParam repairValueCheckParam = param as RepairValueCheckParam;
		if (repairValueCheckParam.Target.model.dynamicId == _dynamicId)
		{
			PreviewUnit previewUnit = ((!(repairValueCheckParam.Attacker != null)) ? repairValueCheckParam.PerformData.PreviewUnits.get_Item(-1) : repairValueCheckParam.PerformData.PreviewUnits.get_Item(repairValueCheckParam.Attacker.model.dynamicId));
			previewUnit.RepairChangePercent += _repairChangePercent;
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _dynamicId && performCheckParam.Type == PerformProcessType.Skill && performCheckParam.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.Attacker.model.dynamicId == _dynamicId && skillCheckParam.SkillInfo.ID == _skillID)
		{
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _repairArmorPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, value, onlyArmor: true);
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
		_skillEventListener.RawRemoveListener(performData, 51);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
