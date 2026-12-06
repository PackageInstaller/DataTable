using UnityEngine;

public class Skill45020Buff : PassiveSkillCtrl
{
	private int _reducePercent;

	private int _addPercent;

	private int _maxPercent;

	private SkillCounter _curPercentCounter;

	private AttributeType[] attributes = new AttributeType[2]
	{
		AttributeType.WeaponForce,
		AttributeType.Defense
	};

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_reducePercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_maxPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_curPercentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_curPercentCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 1);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewArmor != unitHpAndArmorChangeEvtParam.OldArmor)
		{
			int num = Mathf.FloorToInt((1f - (float)(int)_unit.model.Armor * 1f / (float)(int)_unit.model.MaxArmor) * 100f / (float)_reducePercent * 1f);
			int a = num * _addPercent;
			a = Mathf.Min(a, _maxPercent);
			if (a != _curPercentCounter.GetCounterTimes())
			{
				RevertAttributeChange(unitHpAndArmorChangeEvtParam.PerformData);
				ChangeAttribute(unitHpAndArmorChangeEvtParam.PerformData, a);
			}
		}
	}

	private void RevertAttributeChange(PerformData performData)
	{
		if (_curPercentCounter.GetCounterTimes() != 0)
		{
			int counterTimes = _curPercentCounter.GetCounterTimes();
			for (int i = 0; i < attributes.Length; i++)
			{
				int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(attributes[i]) * 0.01f * (float)counterTimes);
				RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, attributes[i], changeValue);
			}
		}
	}

	private void ChangeAttribute(PerformData performData, int percent)
	{
		if (percent > 0)
		{
			for (int i = 0; i < attributes.Length; i++)
			{
				int changeValue = Mathf.RoundToInt((float)_unit.model.GetOrigin(attributes[i]) * 0.01f * (float)percent);
				RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, attributes[i], changeValue);
			}
		}
		_curPercentCounter.RawChangeCount(performData, isSet: true, percent);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RevertAttributeChange(performData);
		ChangeAttribute(performData, 0);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		int num = Mathf.FloorToInt((1f - (float)(int)_unit.model.Armor * 1f / (float)(int)_unit.model.MaxArmor) * 100f / (float)_reducePercent * 1f);
		int a = num * _addPercent;
		a = Mathf.Min(a, _maxPercent);
		ChangeAttribute(performData, a);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_curPercentCounter.Clear();
	}
}
