using UnityEngine;

public class Skill40233 : PassiveSkillCtrl
{
	private int _statusId1 = 139;

	private int _statusId2 = 499;

	private int _addMaxArmorValue;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusId1 = _skill.skBase.BuffData.get_Item(1).Id;
		_statusId2 = _skill.skBase.BuffData.get_Item(2).Id;
		int num = int.Parse(_skill.skBase.SkillParameter[0]);
		_addMaxArmorValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MaxArmor) * num) * 0.01f);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 68);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
	}

	private void OnStatusEnd(int eventId, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.Target == null || onStatusEndParam.Target.model.dynamicId != _dynamicId)
		{
			return;
		}
		if (onStatusEndParam.StatusId == _statusId1)
		{
			int changeValue = _unit.model.GetOrigin(AttributeType.MaxArmor) + _addMaxArmorValue - (int)_unit.model.Armor;
			RawChangeAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MaxArmor, _addMaxArmorValue);
			RawChangeAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.Armor, changeValue);
			RefreshHpBarData.RawRefreshHpBar(onStatusEndParam.PerformData, _unit);
			RawAddBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(2));
		}
		else if (onStatusEndParam.StatusId == _statusId2)
		{
			RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.MaxArmor, _addMaxArmorValue);
			if ((int)_unit.model.Armor > (int)_unit.model.MaxArmor)
			{
				RawSetAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.Armor, _unit.model.MaxArmor);
			}
			if (!onStatusEndParam.IsUndo)
			{
				RawChangeAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, -1, _unit, AttributeType.IsDead, 1);
				RawUnitDeadCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit, -1, DamageType.None, forceDead: true);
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
		_skillEventListener.RawRemoveListener(performData, 68);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
