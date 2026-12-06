using UnityEngine;

public class SkillStatus225 : BaseSkillStatus
{
	private int _distance;

	private int _subDamagePercent = 50;

	private float _munePercent;

	private int _addMaxArmorValue;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_distance = int.Parse(_statusInfo.ParamArr[0]);
		_munePercent = float.Parse(_statusInfo.ParamArr[1]);
		int num = int.Parse(_statusInfo.ParamArr[2]);
		_addMaxArmorValue = Mathf.FloorToInt((float)(target.model.GetOrigin(AttributeType.MaxArmor) * num) * 0.01f);
		InitEventListenerInfo(84, OnAfterCalculateDamage, this);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 84);
		AddEventListener(performData, 43);
		float num = (float)(int)Target.model.Armor / (float)(int)Target.model.MaxArmor;
		int changeValue = Mathf.FloorToInt(num * (float)_addMaxArmorValue);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MaxArmor, _addMaxArmorValue);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Armor, changeValue);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 84);
		RemoveEventListener(performData, 43);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MaxArmor, _addMaxArmorValue);
		if ((int)Target.model.Armor > (int)Target.model.MaxArmor)
		{
			RawSetAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Armor, Target.model.MaxArmor);
		}
	}

	private void OnAfterCalculateDamage(int id, IParam param)
	{
		AfterCalculateDamageParam afterCalculateDamageParam = param as AfterCalculateDamageParam;
		if (afterCalculateDamageParam.Target.model.dynamicId != Target.model.dynamicId || afterCalculateDamageParam.Attacker == null)
		{
			return;
		}
		BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(afterCalculateDamageParam.Attacker.model.dynamicId);
		if (!(unitCtrl == null) && Target.model.pos.ManhattanDistanceTo(unitCtrl.model.pos) <= _distance)
		{
			float num = (float)(int)Target.model.MaxArmor * _munePercent * 0.01f;
			if ((float)afterCalculateDamageParam.DamageValue <= num)
			{
				afterCalculateDamageParam.PerformData.PreviewUnits.get_Item(afterCalculateDamageParam.Attacker.model.dynamicId).IsImmune = true;
			}
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (!(unitCtrl == null) && Target.model.pos.ManhattanDistanceTo(unitCtrl.model.pos) > _distance)
			{
				beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId).DamageChangePercent -= _subDamagePercent;
			}
		}
	}
}
