using System.Collections.Generic;

public class SkillAttackDmgAndAttriChange : SkillPerformLogic
{
	private int _forcePercent = 100;

	private int _addDamagePercent;

	private Dictionary<AttributeType, float> _attributeInfo = new Dictionary<AttributeType, float>();

	public override void Init(SkillPerformData performData, BaseUnitCtrl unit)
	{
		base.Init(performData, unit);
		_forcePercent = int.Parse(performData.SkillParam[0]);
		_addDamagePercent = int.Parse(performData.SkillParam[1]);
		for (int i = 2; i < performData.SkillParam.Length; i++)
		{
			ModifyAttributeData data = new ModifyAttributeData(performData.SkillParam[i]);
			GetAttribute(data);
		}
	}

	private void GetAttribute(ModifyAttributeData data)
	{
		float num = ((!data.UseOrigin) ? ((float)_unit.model.GetDynamic(data.BaseType)) : ((float)_unit.model.GetOrigin(data.BaseType)));
		float value = data.ModifyValue;
		if (!data.IsValue)
		{
			value = num * (data.ModifyValue * 0.01f);
		}
		_attributeInfo.Add(data.AttributeType, value);
	}

	public override string CreatePerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		PreviewUnit previewUnit = data.TryAddPreviewUnit(_unit);
		previewUnit.RefreshAttribute(_unit);
		previewUnit.SetAttribute(AttributeType.ForcePercent, _forcePercent);
		previewUnit.DamageChangePercent += _addDamagePercent;
		foreach (KeyValuePair<AttributeType, float> item in _attributeInfo)
		{
			previewUnit.AttributeDic.get_Item(item.Key) += item.Value;
		}
		DamageCheck.GetSkillDamageData(data, _unit, targets.get_Item(0), PerformData.DamageCount, isAoe: false, PerformData.SkillId, "damage", needCheckAddAttack: true, hitPos);
		return PerformData.NextPerform[0];
	}
}
