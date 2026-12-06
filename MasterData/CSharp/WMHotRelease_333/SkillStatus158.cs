public class SkillStatus158 : BaseSkillStatus
{
	private float _destroyAddRattio;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_destroyAddRattio = float.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			int num = Target.model.pos.ManhattanDistanceTo(beforeDamageParam.Target.model.pos);
			float num2 = (float)Target.model.GetOrigin(AttributeType.Destroy) * _destroyAddRattio * (float)num;
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num2;
		}
	}
}
