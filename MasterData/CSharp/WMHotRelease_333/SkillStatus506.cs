using UnityEngine;

public class SkillStatus506 : BaseSkillStatus
{
	private int _immuneStatusId = 504;

	private int _repairPercentOfDmg = 75;

	private int _removeTargetStatusId = 505;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_immuneStatusId = int.Parse(_statusInfo.ParamArr[0]);
		_repairPercentOfDmg = int.Parse(_statusInfo.ParamArr[1]);
		_removeTargetStatusId = int.Parse(_statusInfo.ParamArr[2]);
		InitEventListenerInfo(81, OnBeforeAddStatus, this);
		InitEventListenerInfo(133, OnCheckBloodDrain, this);
		InitEventListenerInfo(85, OnAfterActedAddBuff, this);
		InitEventListenerInfo(68, OnStatusEnd, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 81);
		AddEventListener(performData, 133);
		AddEventListener(performData, 85);
		AddEventListener(performData, 68);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 81);
		RemoveEventListener(performData, 133);
		RemoveEventListener(performData, 85);
		RemoveEventListener(performData, 68);
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (onStatusAddParam.Target.model.dynamicId == Target.model.dynamicId && _immuneStatusId == onStatusAddParam.StatusId)
		{
			onStatusAddParam.IsImmune = true;
		}
	}

	private void OnCheckBloodDrain(int id, IParam param)
	{
		OnCheckBloodDrainParam onCheckBloodDrainParam = param as OnCheckBloodDrainParam;
		if (DamageHelper.CheckIsActiveDamage(onCheckBloodDrainParam.DamageType) && onCheckBloodDrainParam.Attacker.model.dynamicId == Target.model.dynamicId)
		{
			int value = Mathf.FloorToInt((float)(onCheckBloodDrainParam.DamageValue * _repairPercentOfDmg) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(onCheckBloodDrainParam.PerformData, Target, Target, value, onlyArmor: false);
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Attacker.model.dynamicId == Target.model.dynamicId && _layer == _statusData.MaxLayer)
		{
			RawSetAttributeCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target.model.dynamicId, Target, AttributeType.Hp, 0);
			RawUnitDeadCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, Target.model.dynamicId, DamageType.None, forceDead: true);
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, Target, UnitManager.Inst.GetUnitCtrl(CasterId), _statusInfo.AppendStatus.get_Item(0));
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == CasterId && onStatusEndParam.StatusId == _removeTargetStatusId)
		{
			RawRemoveBuffCommand.CreateAndExcute(onStatusEndParam.PerformData, Target, null, StatusId);
		}
	}
}
