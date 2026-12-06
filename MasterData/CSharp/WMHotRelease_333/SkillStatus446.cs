using System.Collections.Generic;
using UnityEngine;

public class SkillStatus446 : BaseSkillStatus
{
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
			float num = modifyAttributeData.ModifyValue;
			if (!modifyAttributeData.IsValue)
			{
				num = (float)Target.model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f);
			}
			float f = num;
			RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, modifyAttributeData.AttributeType, Mathf.FloorToInt(f));
		}
	}

	public override void OnDisable(PerformData performData)
	{
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriDatas.get_Item(i);
			float num = modifyAttributeData.ModifyValue;
			if (!modifyAttributeData.IsValue)
			{
				num = (float)Target.model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f);
			}
			float f = num;
			RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, modifyAttributeData.AttributeType, Mathf.FloorToInt(f));
		}
		base.OnDisable(performData);
	}
}
