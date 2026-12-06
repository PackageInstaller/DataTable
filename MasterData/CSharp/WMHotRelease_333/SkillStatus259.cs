using System.Collections.Generic;

public class SkillStatus259 : BaseSkillStatus
{
	private List<ModifyAttributeData> _attriData = new List<ModifyAttributeData>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		for (int i = 0; i < _statusInfo.ParamArr.Length; i++)
		{
			ModifyAttributeData item = new ModifyAttributeData(_statusInfo.ParamArr[i]);
			_attriData.Add(item);
		}
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	public void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId != Target.model.dynamicId)
		{
			return;
		}
		for (int i = 0; i < _attriData.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriData.get_Item(i);
			float num = modifyAttributeData.ModifyValue;
			if (!modifyAttributeData.IsValue)
			{
				num = ((!modifyAttributeData.UseOrigin) ? ((float)Target.model.GetDynamic(modifyAttributeData.BaseType) * (num * 0.01f)) : ((float)Target.model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f)));
			}
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			previewUnit.AttributeDic.get_Item(modifyAttributeData.AttributeType) += num;
		}
	}
}
