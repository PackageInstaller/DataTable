public class SkillStatus493 : BaseSkillStatus
{
	private int _subPercent = 80;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_subPercent = int.Parse(statusInfo.ParamArr[0]);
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
		if (beforeDamageParam.Target.model.dynamicId == Target.model.dynamicId && DamageHelper.CheckIsAttackDamage(beforeDamageParam.Type))
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(beforeDamageParam.AttackerId);
			if (!(unitCtrl == null) && Target.model.IsEnemyForce(unitCtrl.model) && (unitCtrl.model.ArmyTypes.Contains(ArmyType.Land) || unitCtrl.model.ArmyTypes.Contains(ArmyType.Air)) && (!unitCtrl.model.ArmyTypes.Contains(ArmyType.Air) || unitCtrl.model.ArmySpecify == ArmySpecify.Light))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
				previewUnit.DamageChangePercent -= _subPercent;
			}
		}
	}
}
