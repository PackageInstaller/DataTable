using System.Collections.Generic;

public class SkillStatus414 : BaseSkillStatus
{
	private SkillInfo _commandSkillInfo;

	private SkillSearchUnitAroundPos _searchComponent;

	private SkillFlag _skillFlag;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_commandSkillInfo = target.model.CommandSkill;
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
		InitEventListenerInfo(130, OnStatusAddGrid, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
		AddEventListener(performData, 130);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
		RemoveEventListener(performData, 130);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (_commandSkillInfo != null && performCheckParam.Type == PerformProcessType.Skill && performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == _commandSkillInfo.ID)
			{
				_skillFlag.RawSetFlag(performCheckParam.PerformData, value: true);
			}
		}
	}

	private void OnStatusAddGrid(int id, IParam param)
	{
		if (_commandSkillInfo == null || !_skillFlag.GetFlag())
		{
			return;
		}
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.GridTarget == null || onStatusAddParam.Attacker == null || onStatusAddParam.Attacker.model.dynamicId != Target.model.dynamicId)
		{
			return;
		}
		StatusData statusData = _commandSkillInfo.skBase.BuffData.get_Item(0);
		if (onStatusAddParam.StatusId != statusData.Id)
		{
			return;
		}
		_searchComponent = new SkillSearchUnitAroundPos(_commandSkillInfo.skBase.rangeGrids);
		List<MapGridItemCtrl> list = new List<MapGridItemCtrl>();
		List<MapGridItemCtrl> list2 = _searchComponent.OnSearchGrid(Target.model.pos);
		foreach (MapGridItemCtrl item in list2)
		{
			if (item.data.HasEffect(GridEffect.DX01) && !item.hasUnit && !item.BuffContainer.CheckHadBuff(statusData.Id))
			{
				list.Add(item);
			}
		}
		_skillFlag.RawSetFlag(onStatusAddParam.PerformData, value: false);
		if (list.Count != 0)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(onStatusAddParam.PerformData);
			int randomInt = probabilityTriggerData.GetRandomInt(0, list.Count);
			RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, Target, list.get_Item(randomInt), statusData);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
	}
}
