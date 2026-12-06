using System.Collections.Generic;
using UnityEngine;

public class SkillStatus394 : BaseSkillStatus
{
	private int _transportSkillId = 20113;

	private int _deploySkillId = 20122;

	private List<int> _modifyValues;

	private List<ModifyAttributeData> _attriDatas;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_transportSkillId = int.Parse(_statusInfo.ParamArr[0]);
		_deploySkillId = int.Parse(_statusInfo.ParamArr[1]);
		_attriDatas = new List<ModifyAttributeData>();
		for (int i = 2; i < _statusInfo.ParamArr.Length; i++)
		{
			_attriDatas.Add(new ModifyAttributeData(_statusInfo.ParamArr[i]));
		}
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill && performCheckParam.CheckParm is SkillCheckParam skillCheckParam && skillCheckParam.Attacker.model.dynamicId == Target.model.dynamicId && (skillCheckParam.SkillInfo.ID == _transportSkillId || skillCheckParam.SkillInfo.ID == _deploySkillId))
		{
			if (skillCheckParam.SkillInfo.ID == _transportSkillId)
			{
				AddMaxArmorAndArmor(performCheckParam.PerformData);
			}
			else
			{
				RevertMaxArmorAndArmor(performCheckParam.PerformData);
			}
		}
	}

	private void AddMaxArmorAndArmor(PerformData performData)
	{
		_modifyValues = new List<int>();
		BaseUnitModel model = Target.model;
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			ModifyAttributeData modifyAttributeData = _attriDatas.get_Item(i);
			float num = modifyAttributeData.ModifyValue;
			if (!modifyAttributeData.IsValue)
			{
				num = ((!modifyAttributeData.UseOrigin) ? ((float)model.GetDynamic(modifyAttributeData.BaseType) * (num * 0.01f)) : ((float)model.GetOrigin(modifyAttributeData.BaseType) * (num * 0.01f)));
			}
			int num2 = Mathf.FloorToInt(num * (float)_layer);
			_modifyValues.Add(num2);
			RawChangeAttributeCommand.CreateAndExcute(performData, model.dynamicId, Target, modifyAttributeData.AttributeType, num2);
		}
	}

	private void RevertMaxArmorAndArmor(PerformData performData)
	{
		BaseUnitModel model = Target.model;
		for (int i = 0; i < _attriDatas.Count; i++)
		{
			if (i == 1)
			{
				if ((int)Target.model.MaxArmor < (int)Target.model.Armor)
				{
					RawSetAttributeCommand.CreateAndExcute(performData, model.dynamicId, Target, _attriDatas.get_Item(i).AttributeType, model.MaxArmor);
				}
			}
			else
			{
				RawRevertAttributeCommand.CreateAndExcute(performData, model.dynamicId, Target, _attriDatas.get_Item(i).AttributeType, _modifyValues.get_Item(i));
			}
		}
	}
}
