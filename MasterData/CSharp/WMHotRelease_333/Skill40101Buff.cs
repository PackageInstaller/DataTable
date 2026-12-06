using System.Collections.Generic;
using UnityEngine;

public class Skill40101Buff : PassiveSkillCtrl
{
	private int _statusID;

	private int _chargeSkillId = 10077;

	private List<int> _modifyValue = new List<int>();

	private List<ModifyAttributeData> _attriData = new List<ModifyAttributeData>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_statusID = int.Parse(_skill.skBase.SkillParameter[0]);
		for (int i = 1; i < _skill.skBase.SkillParameter.Length; i++)
		{
			ModifyAttributeData item = new ModifyAttributeData(_skill.skBase.SkillParameter[i]);
			_attriData.Add(item);
		}
		CalculateModifyValue();
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(91, OnActedEndTriggerBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 91);
	}

	private void CalculateModifyValue()
	{
		for (int i = 0; i < _attriData.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
			int num = (int)modifyAttributeData.ModifyValue;
			if (!modifyAttributeData.IsValue)
			{
				num = ((!modifyAttributeData.UseOrigin) ? Mathf.FloorToInt((float)_unit.model.GetDynamic(modifyAttributeData.BaseType) * ((float)num * 0.01f)) : Mathf.FloorToInt((float)_unit.model.GetOrigin(modifyAttributeData.BaseType) * ((float)num * 0.01f)));
			}
			_modifyValue.Add(num);
		}
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.StatusId == _statusID && !(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			for (int i = 0; i < _attriData.Count; i++)
			{
				ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
				RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit.model.dynamicId, _unit, modifyAttributeData.AttributeType, _modifyValue.get_Item(i));
			}
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (onStatusEndParam.StatusId == _statusID && !(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			for (int i = 0; i < _attriData.Count; i++)
			{
				ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
				RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _unit.model.dynamicId, _unit, modifyAttributeData.AttributeType, _modifyValue.get_Item(i));
			}
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _dynamicId && _unit.BuffContainer.CheckHadBuff(_statusID))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.IgnoreDodge = true;
		}
	}

	private void OnActedEndTriggerBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type == PerformProcessType.Attack && _unit.BuffContainer.CheckHadBuff(_statusID))
		{
			ChargePowerData battleData = BattleDataPool.Inst.GetBattleData<ChargePowerData>();
			battleData.Init(_unit, _chargeSkillId, 1);
			battleData.PreExcute();
			battleUnitActEndAddBuff.PerformData.AppendPerform(battleData);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			for (int i = 0; i < _attriData.Count; i++)
			{
				ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
				RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, modifyAttributeData.AttributeType, _modifyValue.get_Item(i));
			}
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.CheckHadBuff(_statusID))
		{
			for (int i = 0; i < _attriData.Count; i++)
			{
				ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
				RawChangeAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, modifyAttributeData.AttributeType, _modifyValue.get_Item(i));
			}
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 91);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
