using System.Collections.Generic;

public class Skill40139Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _forcePercent;

	private int _statusId;

	private SkillSearchUnitAroundPos _searchComponent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_forcePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_statusId = int.Parse(_skill.skBase.SkillParameter[2]);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
		if (!(unitCtrl == null) && !_unit.model.IsEnemyForce(unitCtrl.model) && beforeDamageParam.Type == DamageType.TargetCombo)
		{
			List<int> list = _searchComponent.OnSearch(_unit.model.pos);
			if (list.Contains(unitCtrl.model.dynamicId) || unitCtrl.model.dynamicId == _unit.model.dynamicId)
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_forcePercent);
			}
		}
	}

	private void OnStatusAdd(int eventId, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId && onStatusAddParam.StatusId == _statusId)
		{
			RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
			SkillStatus88 skillStatus = _unit.BuffContainer.GetStatus(_statusId) as SkillStatus88;
			skillStatus.ChangeRangeExpandPr(int.Parse(_skill.skBase.SkillParameter[3]));
		}
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId && onStatusEndParam.StatusId == _statusId && _unit.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			RawRemoveBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusId) && _unit.BuffContainer.CheckHadBuff(_skill.skBase.BuffData.get_Item(0).Id))
		{
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusId))
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_searchComponent.OnClear();
		_skillEventListener.Clear();
	}
}
