public class SkillStatus38 : BaseSkillStatus, ITrigger
{
	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 0, null, finishOnTrigger: false);
	}

	public override void OnPause()
	{
		base.OnPause();
		if (Target.model.InHide)
		{
			Target.model.InHide = false;
		}
	}

	public override bool OnPauseFinish()
	{
		bool flag = base.OnPauseFinish();
		if (flag && !Target.model.InHide)
		{
			Target.model.InHide = true;
		}
		return flag;
	}

	public override void OnDisable(PerformData performData)
	{
		Target.model.InHide = false;
		Target.view.HideCoverEff();
		RawTriggerCommand.CreateAndExcute(performData, Target, TriggerFrom.Buff, StatusId, 1, null, finishOnTrigger: false);
		base.OnDisable(performData);
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.InHide = true;
			Target.view.ShowCoverEff();
		}
		else
		{
			Target.model.InHide = false;
			Target.view.HideCoverEff();
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.InHide = false;
			Target.view.HideCoverEff();
		}
		else
		{
			Target.model.InHide = true;
			Target.view.ShowCoverEff();
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
