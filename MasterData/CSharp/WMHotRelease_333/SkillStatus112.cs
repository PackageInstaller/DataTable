public class SkillStatus112 : BaseSkillStatus, ITrigger
{
	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.DisableAttack();
		}
		else
		{
			Target.model.EnableAttack();
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.EnableAttack();
		}
		else
		{
			Target.model.DisableAttack();
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
