public class SkillDX63_IceBreakBuff : BaseSkillStatus, ITrigger
{
	public SkillDX63_IceBreakBuff(MapGridItemCtrl gridTarget)
	{
		StatusId = 10063;
		GridTarget = gridTarget;
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 59);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 59);
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		BaseUnitCtrl target = onAfterDamageEventParam.target;
		DamageType damageType = onAfterDamageEventParam.damageType;
		if (!(target.model.pos != GridTarget.gridPos) && (damageType == DamageType.AttackDamage || damageType == DamageType.AttackBackDamage || damageType == DamageType.SkillDamage))
		{
			CannotDestroyBlockBreakData battleData = BattleDataPool.Inst.GetBattleData<CannotDestroyBlockBreakData>();
			battleData.Grid = GridTarget;
			RawAddPerformDataCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, battleData);
			if (GridTarget.block != null)
			{
				GridTarget.GridSkillStart(onAfterDamageEventParam.PerformData);
				RawTriggerCommand.CreateAndExcuteForGrid(onAfterDamageEventParam.PerformData, GridTarget, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
			}
			if (target.model.ArmyTypes.Contains(ArmyType.Land) && !target.model.canWalkOnTheSea)
			{
				RawUnitDeadCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, target, -1, damageType, forceDead: true);
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
		GridTarget.RefreshDxEffectOnBroken(GridTarget.block.blockModel);
	}
}
