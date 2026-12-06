public class SkillStatus524 : BaseSkillStatus
{
	private int _damageAddPercent = 10;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_damageAddPercent = int.Parse(_statusInfo.ParamArr[0]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 50);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && (beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.Warning))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.DamageChangePercent += _damageAddPercent * _layer;
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == Target.model.dynamicId && performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			BaseUnitCtrl target = attackCheckParam.Target;
			if (!target.model.IsDead && (int)target.model.Hp > 0)
			{
				EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
				enterExtraActionParam.Attacker = Target;
				performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
				RawReduceBuffLayerCommand.CreateAndExcute(performCheckParam.PerformData, Target, StatusId, 1);
			}
		}
	}
}
