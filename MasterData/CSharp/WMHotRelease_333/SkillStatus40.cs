using System.Collections.Generic;
using UnityEngine;

public class SkillStatus40 : BaseSkillStatus
{
	private int _modifyValue = 10;

	private List<ModifyAttributeData> _attriData = new List<ModifyAttributeData>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		for (int i = 0; i < _statusInfo.ParamArr.Length; i++)
		{
			ModifyAttributeData item = new ModifyAttributeData(_statusInfo.ParamArr[i]);
			_attriData.Add(item);
		}
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 85);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 85);
	}

	private void CalculateModifyValue()
	{
		ModifyAttributeData modifyAttributeData = _attriData.get_Item(0);
		if (!modifyAttributeData.IsValue)
		{
			float modifyValue = modifyAttributeData.ModifyValue;
			modifyValue = ((!modifyAttributeData.UseOrigin) ? ((float)Target.model.GetDynamic(modifyAttributeData.BaseType) * (modifyValue * 0.01f)) : ((float)Target.model.GetOrigin(modifyAttributeData.BaseType) * (modifyValue * 0.01f)));
			_modifyValue = Mathf.RoundToInt(modifyValue);
		}
		else
		{
			_modifyValue = Mathf.RoundToInt(modifyAttributeData.ModifyValue);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type != PerformProcessType.AttackBack && battleUnitActEndAddBuff.Attacker.model.dynamicId == Target.model.dynamicId)
		{
			CalculateModifyValue();
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target, _modifyValue, onlyArmor: true);
			RawRemoveBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, null, StatusId);
		}
	}
}
