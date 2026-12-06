using System.Collections.Generic;
using UnityEngine;

public class SkillStatus113 : BaseSkillStatus, IBuffModifyAttributeDataValueTag
{
	private List<int> _modifyValue = new List<int>();

	private List<ModifyAttributeData> _attriDatas = new List<ModifyAttributeData>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		for (int i = 0; i < _statusInfo.ParamArr.Length; i++)
		{
			ModifyAttributeData item = new ModifyAttributeData(_statusInfo.ParamArr[i]);
			_attriDatas.Add(item);
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriDatas.get_Item(i);
			if (modifyAttributeData.AttributeType != AttributeType.MoveValue || Target.model.CanMove)
			{
				float num = modifyAttributeData.ModifyValue;
				if (!modifyAttributeData.IsValue)
				{
					num = ((!modifyAttributeData.UseOrigin) ? ((float)Target.model.GetDynamic(modifyAttributeData.BaseType) * (num * 0.01f)) : ((float)Target.model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f)));
				}
				float f = num * (float)_layer;
				RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, modifyAttributeData.AttributeType, Mathf.FloorToInt(f));
				CalculateModifyValue();
			}
		}
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		RevertAttribute();
		CalculateModifyValue();
		ModifyAttribute();
	}

	public override void OnDisable(PerformData performData)
	{
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriDatas.get_Item(i);
			if (modifyAttributeData.AttributeType != AttributeType.MoveValue || Target.model.CanMove)
			{
				float num = modifyAttributeData.ModifyValue;
				if (!modifyAttributeData.IsValue)
				{
					num = ((!modifyAttributeData.UseOrigin) ? ((float)Target.model.GetDynamic(modifyAttributeData.BaseType) * (num * 0.01f)) : ((float)Target.model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f)));
				}
				float f = num * (float)_layer;
				RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, modifyAttributeData.AttributeType, Mathf.FloorToInt(f));
			}
		}
		base.OnDisable(performData);
	}

	private void CalculateModifyValue()
	{
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriDatas.get_Item(i);
			if (modifyAttributeData.AttributeType != AttributeType.MoveValue || Target.model.CanMove)
			{
				float num = modifyAttributeData.ModifyValue;
				if (!modifyAttributeData.IsValue)
				{
					num = ((!modifyAttributeData.UseOrigin) ? ((float)Target.model.GetDynamic(modifyAttributeData.BaseType) * (num * 0.01f)) : ((float)Target.model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f)));
				}
				_modifyValue.Add(Mathf.FloorToInt(num * (float)_layer));
			}
		}
	}

	protected virtual void ModifyAttribute(bool showBuffEffect = true)
	{
		if (showBuffEffect)
		{
			ShowUnitTriggerBuffEffect();
		}
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriDatas.get_Item(i);
			if (modifyAttributeData.AttributeType != AttributeType.MoveValue || Target.model.CanMove)
			{
				SetUnitAttribute.ChangeAttribute(Target, modifyAttributeData.AttributeType, _modifyValue.get_Item(i), CasterId);
			}
		}
	}

	protected virtual void RevertAttribute()
	{
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriDatas.get_Item(i);
			if (modifyAttributeData.AttributeType != AttributeType.MoveValue || Target.model.CanMove)
			{
				SetUnitAttribute.RevertAttributeChange(Target, modifyAttributeData.AttributeType, _modifyValue.get_Item(i), CasterId);
			}
		}
		_modifyValue.Clear();
	}

	public List<float> GetCurModifyAttributeDataValues()
	{
		List<float> list = new List<float>();
		foreach (ModifyAttributeData attriData in _attriDatas)
		{
			list.Add(attriData.ModifyValue);
		}
		return list;
	}

	public void ChangeModifyAttributeDataValues(List<float> values)
	{
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			_attriDatas.get_Item(i).ModifyValue = values.get_Item(i);
		}
		RevertAttribute();
		CalculateModifyValue();
		ModifyAttribute(showBuffEffect: false);
	}
}
