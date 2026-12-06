using System.Collections.Generic;
using UnityEngine;

public class Skill15010 : ActiveSkillCtrl
{
	private int _changeAttrDuration = 2;

	private int _recoverPercent = 30;

	private Dictionary<AttributeType, int> _attributeInfo = new Dictionary<AttributeType, int>();

	private SkillCounter _changeAttrCounter;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_changeAttrDuration = int.Parse(skill.skBase.SkillParameter[0]) + 1;
		_recoverPercent = int.Parse(skill.skBase.SkillParameter[1]);
		for (int i = 2; i < skill.skBase.SkillParameter.Length; i++)
		{
			string attributeStr = skill.skBase.SkillParameter[i];
			ModifyAttributeData data = new ModifyAttributeData(attributeStr);
			GetAttribute(data);
		}
		_changeAttrCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		BattleEventSystem.Inst.AddEventListener(15, OnUnitActEnd, this);
	}

	private void GetAttribute(ModifyAttributeData data)
	{
		float num = ((!data.UseOrigin) ? ((float)_unit.model.GetDynamic(data.BaseType)) : ((float)_unit.model.GetOrigin(data.BaseType)));
		float f = data.ModifyValue;
		if (!data.IsValue)
		{
			f = num * (data.ModifyValue * 0.01f);
		}
		_attributeInfo.Add(data.AttributeType, Mathf.FloorToInt(f));
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		BaseUnitCtrl target = ((targets == null || targets.Count <= 0) ? null : targets.get_Item(0));
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, SkillInfo.skBase.skillPerform, DamageType.SkillRecover);
		int repairValue = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _recoverPercent) * 0.01f);
		RepairCheck.GetRepairDataWithValue(data, _unit, _unit, DamageType.RecoverArmor, repairValue, needTimelineEvent: true);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
		foreach (KeyValuePair<AttributeType, int> item in _attributeInfo)
		{
			RawChangeAttributeCommand.CreateAndExcute(data, _unit.model.dynamicId, _unit, item.Key, item.Value);
		}
		_changeAttrCounter.RawChangeCount(data, isSet: true, _changeAttrDuration);
	}

	private void OnUnitActEnd(int eventId, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _unit.model.dynamicId || _changeAttrCounter.GetCounterTimes() == 0)
		{
			return;
		}
		_changeAttrCounter.RawChangeCount(battleUnitActEndEvtParam.PerformData, isSet: false, -1);
		if (_changeAttrCounter.GetCounterTimes() > 0)
		{
			return;
		}
		foreach (KeyValuePair<AttributeType, int> item in _attributeInfo)
		{
			RawRevertAttributeCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit.model.dynamicId, _unit, item.Key, item.Value);
		}
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(15, OnUnitActEnd, this);
	}
}
