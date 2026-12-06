public class SkillStatus91 : BaseSkillStatus, ITrigger
{
	private int _addRange;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_addRange = int.Parse(_statusInfo.ParamArr[0]);
	}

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
			Target.model.InHide = true;
			Target.model.AttackRangeChange(_addRange);
			Target.view.ShowCoverEff();
		}
		else
		{
			Target.model.InHide = false;
			Target.model.AttackRangeRevert();
			Target.view.HideCoverEff();
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			Target.model.InHide = false;
			Target.model.AttackRangeRevert();
			Target.view.HideCoverEff();
		}
		else
		{
			Target.model.InHide = true;
			Target.model.AttackRangeChange(_addRange);
			Target.view.ShowCoverEff();
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
