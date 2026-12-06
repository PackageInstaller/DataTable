public class SkillStatus514 : BaseSkillStatus
{
	private int _addMoveValue = 1;

	private int _addDamagePercent = 15;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addMoveValue = int.Parse(_statusInfo.ParamArr[0]);
		_addDamagePercent = int.Parse(_statusInfo.ParamArr[1]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawChangeAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue * _layer);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawRevertAttributeCommand.CreateAndExcute(performData, Target.model.dynamicId, Target, AttributeType.MoveValue, _addMoveValue * _layer);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && DamageHelper.CheckIsActiveDamage(beforeDamageParam.Type))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.DamageChangePercent += _addDamagePercent * _layer;
		}
	}

	protected override void UpdateLayer(int oldLayer, int newLayer)
	{
		base.UpdateLayer(oldLayer, newLayer);
		if (oldLayer != newLayer)
		{
			SetUnitAttribute.RevertAttributeChange(Target, AttributeType.MoveValue, _addMoveValue * oldLayer, CasterId);
			SetUnitAttribute.ChangeAttribute(Target, AttributeType.MoveValue, _addMoveValue * newLayer, CasterId);
		}
	}
}
