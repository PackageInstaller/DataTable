using System.Collections.Generic;
using UnityEngine;

public class Skill40053Buff : PassiveSkillCtrl
{
	private int _hpArmorPercent = 15;

	private List<int> _modifyValue = new List<int>();

	private List<ModifyAttributeData> _attriData = new List<ModifyAttributeData>();

	private SkillFlag _isTriggerFlag;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_hpArmorPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		for (int i = 1; i < _skill.skBase.SkillParameter.Length; i++)
		{
			ModifyAttributeData item = new ModifyAttributeData(_skill.skBase.SkillParameter[i]);
			_attriData.Add(item);
		}
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(39, OnBeforeDead, this);
		_isTriggerFlag = SkillComponentManager.Inst.GetComponent<SkillFlag>();
		_isTriggerFlag.SetFlag(flag: false);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 39);
	}

	private void OnBeforeDead(int id, IParam param)
	{
		if (_isTriggerFlag.GetFlag())
		{
			return;
		}
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		if (beforeUnitDeadEvtParam.dynamicId == _unit.model.dynamicId)
		{
			CalculateModifyValue();
			int value = Mathf.RoundToInt((float)((int)_unit.model.MaxHp * _hpArmorPercent) * 0.01f);
			int value2 = Mathf.RoundToInt((float)((int)_unit.model.MaxArmor * _hpArmorPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, value, onlyArmor: false);
			RawPassiveRepairCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit, _unit, value2, onlyArmor: true);
			for (int i = 0; i < _attriData.Count; i++)
			{
				ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
				RawChangeAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, _unit.model.dynamicId, _unit, modifyAttributeData.AttributeType, _modifyValue.get_Item(i));
			}
			_isTriggerFlag.RawSetFlag(beforeUnitDeadEvtParam.PerformData, value: true);
		}
	}

	private void CalculateModifyValue()
	{
		for (int i = 0; i < _attriData.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
			float num = modifyAttributeData.ModifyValue;
			if (!modifyAttributeData.IsValue)
			{
				num = ((!modifyAttributeData.UseOrigin) ? ((float)_unit.model.GetDynamic(modifyAttributeData.BaseType) * (num * 0.01f)) : ((float)_unit.model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f)));
			}
			_modifyValue.Add(Mathf.FloorToInt(num));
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
		_skillEventListener.RawRemoveListener(performData, 39);
	}

	public override void Clear()
	{
		base.Clear();
		_attriData.Clear();
		_modifyValue.Clear();
		_skillEventListener.Clear();
		if (_isTriggerFlag != null)
		{
			_isTriggerFlag.Clear();
			SkillComponentManager.Inst.ClearComponent(_isTriggerFlag);
			_isTriggerFlag = null;
		}
	}
}
