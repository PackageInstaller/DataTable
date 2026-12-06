using UnityEngine;

public class SkillStatus499 : BaseSkillStatus
{
	private int _repairArmorPercent = 50;

	private int _buffHaloRange = 3;

	private int _addArmorPercent = 50;

	private BuffHalo _buffHalo;

	private SkillCounter _remainTriggerCounter;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_repairArmorPercent = int.Parse(_statusInfo.ParamArr[0]);
		_buffHaloRange = int.Parse(_statusInfo.ParamArr[1]);
		_addArmorPercent = int.Parse(_statusInfo.ParamArr[2]);
		_buffHalo = SkillComponentManager.Inst.GetComponent<BuffHalo>();
		_buffHalo.Init(target, CheckEnterUnit, Enter, Leave);
		_remainTriggerCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_remainTriggerCounter.SetTimes(int.Parse(_statusInfo.ParamArr[3]));
		InitEventListenerInfo(133, OnCheckBloodDrain, this);
		InitEventListenerInfo(39, OnBeforeDead, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		_buffHalo.Excute(performData);
		AddEventListener(performData, 133);
		AddEventListener(performData, 39);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 133);
		RemoveEventListener(performData, 39);
	}

	private void OnCheckBloodDrain(int id, IParam param)
	{
		OnCheckBloodDrainParam onCheckBloodDrainParam = param as OnCheckBloodDrainParam;
		if (DamageHelper.CheckIsActiveDamage(onCheckBloodDrainParam.DamageType) && onCheckBloodDrainParam.Attacker.model.dynamicId == Target.model.dynamicId)
		{
			int value = Mathf.FloorToInt((float)(onCheckBloodDrainParam.DamageValue * _repairArmorPercent) * 0.01f);
			RawPassiveRepairCommand.CreateAndExcute(onCheckBloodDrainParam.PerformData, Target, Target, value, onlyArmor: true);
		}
	}

	private void OnBeforeDead(int id, IParam param)
	{
		BeforeUnitDeadEvtParam beforeUnitDeadEvtParam = param as BeforeUnitDeadEvtParam;
		int dynamicId = Target.model.dynamicId;
		if (beforeUnitDeadEvtParam.dynamicId == dynamicId)
		{
			if (_remainTriggerCounter.GetCounterTimes() == 1)
			{
				RawRemoveBuffCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, Target, null, StatusId);
				return;
			}
			_remainTriggerCounter.RawChangeCount(beforeUnitDeadEvtParam.PerformData, isSet: false, -1);
			RawSetAttributeCommand.CreateAndExcute(beforeUnitDeadEvtParam.PerformData, dynamicId, Target, AttributeType.Hp, 1);
		}
	}

	private bool CheckEnterUnit(BaseUnitCtrl baseUnitCtrl, GridVector unitPos)
	{
		if (baseUnitCtrl.model.IsEnemyForce(Target.model.unitForce) || !baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
		{
			return false;
		}
		int num = unitPos.ManhattanDistanceTo(Target.model.pos);
		return num <= _buffHaloRange;
	}

	private void Enter(PerformData performData, BaseUnitCtrl target)
	{
		int num = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.MaxArmor) * _addArmorPercent) * 0.01f);
		float num2 = (float)(int)target.model.Armor / (float)(int)target.model.MaxArmor;
		int changeValue = Mathf.FloorToInt(num2 * (float)num);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, target, AttributeType.MaxArmor, num);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, target, AttributeType.Armor, changeValue);
	}

	private void Leave(PerformData performData, BaseUnitCtrl target)
	{
		int changeValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.MaxArmor) * _addArmorPercent) * 0.01f);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, target, AttributeType.MaxArmor, changeValue);
		if ((int)target.model.Armor > (int)target.model.MaxArmor)
		{
			RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, target, AttributeType.Armor, target.model.MaxArmor);
		}
	}
}
