using UnityEngine;

public class SkillStatus161 : BaseSkillStatus
{
	private int _attackRangeChangePerLayer;

	private float _forceAndDestroyChangeRattioPerLayer;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_attackRangeChangePerLayer = int.Parse(_statusInfo.ParamArr[0]);
		_forceAndDestroyChangeRattioPerLayer = float.Parse(_statusInfo.ParamArr[1]);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		int changeValue = _attackRangeChangePerLayer * _layer;
		ChangeShotRangeData.RawChangeShootRange(performData, Target, changeValue, -1);
		int changeValue2 = CaculateChangeValue(AttributeType.WeaponForce);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, changeValue2);
		int changeValue3 = CaculateChangeValue(AttributeType.Destroy);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue3);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		int changeValue = _attackRangeChangePerLayer * _layer * -1;
		ChangeShotRangeData.RawChangeShootRange(performData, Target, changeValue, -1);
		int changeValue2 = CaculateChangeValue(AttributeType.WeaponForce);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.WeaponForce, changeValue2);
		int changeValue3 = CaculateChangeValue(AttributeType.Destroy);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.Destroy, changeValue3);
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		int num = newLayer - oldLayer;
		Target.model.AttackRangeChange(_attackRangeChangePerLayer * num);
		RevertAttrChange();
		ChangeAttr();
	}

	private void ChangeAttr()
	{
		SetUnitAttribute.ChangeAttribute(Target, AttributeType.WeaponForce, CaculateChangeValue(AttributeType.WeaponForce), CasterId);
		SetUnitAttribute.ChangeAttribute(Target, AttributeType.Destroy, CaculateChangeValue(AttributeType.Destroy), CasterId);
	}

	private int CaculateChangeValue(AttributeType type)
	{
		return Mathf.FloorToInt((float)Target.model.GetOrigin(type) * _forceAndDestroyChangeRattioPerLayer * (float)_layer);
	}

	private void RevertAttrChange()
	{
		SetUnitAttribute.RevertAttributeChange(Target, AttributeType.WeaponForce, CaculateChangeValue(AttributeType.WeaponForce), CasterId);
		SetUnitAttribute.RevertAttributeChange(Target, AttributeType.Destroy, CaculateChangeValue(AttributeType.Destroy), CasterId);
	}
}
