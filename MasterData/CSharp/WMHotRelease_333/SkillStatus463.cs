using System.Collections.Generic;
using UnityEngine;

public class SkillStatus463 : BaseSkillStatus
{
	private int _repairPercent = 20;

	private List<ModifyAttributeData> _attriDatas = new List<ModifyAttributeData>();

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		for (int i = 0; i < 3; i++)
		{
			ModifyAttributeData item = new ModifyAttributeData(_statusInfo.ParamArr[i]);
			_attriDatas.Add(item);
		}
		_repairPercent = int.Parse(_statusInfo.ParamArr[3]);
		InitEventListenerInfo(0, OnBattleRound, this);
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
		AddEventListener(performData, 0);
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
		RemoveEventListener(performData, 0);
		base.OnDisable(performData);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		int value = Mathf.FloorToInt((int)Target.model.MaxHp * _repairPercent);
		RawPassiveRepairCommand.CreateAndExcute(battleRoundEvtParam.PerformData, Target, Target, value, onlyArmor: false);
	}
}
