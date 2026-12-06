using UnityEngine;

public class SkillStatus171 : BaseSkillStatus
{
	private float _forocePercent;

	private float _repairPercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_forocePercent = float.Parse(_statusInfo.ParamArr[0]);
		_repairPercent = float.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(4, OnUnitDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.WeaponForce) * _forocePercent);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, changeValue);
		AddEventListener(performData, 4);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = Mathf.FloorToInt((float)Target.model.GetOrigin(AttributeType.WeaponForce) * _forocePercent);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, changeValue);
		RemoveEventListener(performData, 4);
	}

	public void OnUnitDead(int id, IParam param)
	{
		BattleUnitDeadEvtParam battleUnitDeadEvtParam = param as BattleUnitDeadEvtParam;
		if (battleUnitDeadEvtParam.casterDynamicId == Target.model.dynamicId)
		{
			int value = Mathf.RoundToInt((float)Target.model.GetDynamic(AttributeType.MaxHp) * _repairPercent);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitDeadEvtParam.PerformData, Target, Target, value, onlyArmor: false);
		}
	}
}
