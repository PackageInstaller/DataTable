using UnityEngine;

public class Skill40120Buff : PassiveSkillCtrl
{
	private int _percent;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			int changeValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _percent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MaxArmor, changeValue);
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.Armor, changeValue);
		}
	}

	public override void OnPause(PerformData performData)
	{
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			int changeValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _percent) * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MaxArmor, changeValue);
			if ((int)_unit.model.Armor > (int)_unit.model.MaxArmor)
			{
				RawSetAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.Armor, _unit.model.MaxArmor);
			}
		}
	}

	public override void OnContinue(PerformData performData)
	{
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		if (GameCtrl.inst.MapInfo.climate == Climate.Tropic)
		{
			int changeValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _percent) * 0.01f);
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.MaxArmor, changeValue);
			RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.Armor, changeValue);
		}
	}
}
