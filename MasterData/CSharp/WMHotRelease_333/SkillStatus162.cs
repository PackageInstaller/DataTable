public class SkillStatus162 : BaseSkillStatus
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		InitEventListenerInfo(50, OnAfterPerformCheck, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 50);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 50);
	}

	public void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != Target.model.dynamicId || (performCheckParam.Type != PerformProcessType.Attack && performCheckParam.Type != PerformProcessType.Skill))
		{
			return;
		}
		bool flag = false;
		if (performCheckParam.Type == PerformProcessType.Attack)
		{
			AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
			BaseUnitCtrl target = attackCheckParam.Target;
			if (target.model.IsDead || (int)target.model.Hp <= 0)
			{
				flag = true;
			}
		}
		else
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillTargets != null)
			{
				foreach (BaseUnitCtrl skillTarget in skillCheckParam.SkillTargets)
				{
					if (skillTarget.model.IsDead || (int)skillTarget.model.Hp <= 0)
					{
						flag = true;
						break;
					}
				}
			}
		}
		if (flag)
		{
			EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
			enterExtraActionParam.Attacker = Target;
			if (performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam))
			{
				RawReduceBuffLayerCommand.CreateAndExcute(performCheckParam.PerformData, Target, StatusId, 1);
			}
		}
	}
}
