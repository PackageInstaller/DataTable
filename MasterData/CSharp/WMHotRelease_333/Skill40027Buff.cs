using UnityEngine;

public class Skill40027Buff : PassiveSkillCtrl
{
	private int _percent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId != _dynamicId || unitHpAndArmorChangeEvtParam.NewHp == unitHpAndArmorChangeEvtParam.OldHp)
		{
			return;
		}
		int num = Mathf.RoundToInt((float)(int)_unit.model.MaxHp * 0.01f * (float)_percent);
		if (unitHpAndArmorChangeEvtParam.OldHp >= num && unitHpAndArmorChangeEvtParam.NewHp < num)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, null, _skill.skBase.BuffData.get_Item(i).Id);
			}
		}
		else if (unitHpAndArmorChangeEvtParam.OldHp < num && unitHpAndArmorChangeEvtParam.NewHp >= num)
		{
			for (int j = 0; j < _skill.skBase.BuffData.Count; j++)
			{
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(j));
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		int num = Mathf.RoundToInt((float)(int)_unit.model.MaxHp * 0.01f * (float)_percent);
		if ((int)_unit.model.Hp >= num)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(i).Id);
			}
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		int num = Mathf.RoundToInt((float)(int)_unit.model.MaxHp * 0.01f * (float)_percent);
		if ((int)_unit.model.Hp >= num)
		{
			for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
			{
				RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(i));
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
