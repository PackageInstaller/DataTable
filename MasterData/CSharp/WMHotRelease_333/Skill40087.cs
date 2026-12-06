using UnityEngine;

public class Skill40087 : PassiveSkillCtrl
{
	private SkillFlag _skillFlag;

	private int _reducePercent;

	private int _addPercent;

	private SkillCounter _cuPercentCounter;

	private DefenceArea _defenceArea;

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
		_skillFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
		_cuPercentCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_cuPercentCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 39);
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewHp != unitHpAndArmorChangeEvtParam.OldHp)
		{
			int num = Mathf.FloorToInt((1f - (float)(int)_unit.model.Hp * 1f / (float)(int)_unit.model.MaxHp) * 100f / (float)_reducePercent * 1f);
			int num2 = num * _addPercent;
			if (num2 != _cuPercentCounter.GetCounterTimes())
			{
				RevertAttributeChange(unitHpAndArmorChangeEvtParam.PerformData);
				ChangeAttribute(unitHpAndArmorChangeEvtParam.PerformData, num2);
			}
		}
	}

	private void RevertAttributeChange(PerformData performData)
	{
		if (_cuPercentCounter.GetCounterTimes() != 0)
		{
			int counterTimes = _cuPercentCounter.GetCounterTimes();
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
		_cuPercentCounter.RawChangeCount(performData, isSet: true, percent);
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (!_skillFlag.GetFlag() && beforeUnitDeadEvtParam.dynamicId == _unit.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeUnitDeadEvtParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
			previewUnit.ArmorAndHp = 1;
			RawSetAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.Hp, 1);
			RefreshHpBarData.RawRefreshHpBar(beforeUnitDeadEvtParam.PerformData, _unit);
			RawAddBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, _skill.skBase.BuffData.get_Item(1));
			_skillFlag.RawSetFlag(beforeUnitDeadEvtParam.PerformData, value: true);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RevertAttributeChange(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		int num = Mathf.FloorToInt((1f - (float)(int)_unit.model.Hp * 1f / (float)(int)_unit.model.MaxHp) * 100f / (float)_reducePercent * 1f);
		int num2 = num * _addPercent;
		if (num2 != 0)
		{
			ChangeAttribute(performData, num2);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_cuPercentCounter.Clear();
	}
}
