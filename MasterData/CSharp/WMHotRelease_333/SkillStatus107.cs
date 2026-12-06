public class SkillStatus107 : BaseSkillStatus, ITrigger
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

	private void ChangeActiveSkillState(bool isInActive)
	{
		if (Target.model.ActiveSkill != null)
		{
			for (int i = 0; i < Target.model.ActiveSkill.Count; i++)
			{
				int iD = Target.model.ActiveSkill.get_Item(i).ID;
				ActiveSkillCtrl activeSkill = Target.skillCtrl.GetActiveSkill(iD);
				if (activeSkill != null)
				{
					if (isInActive)
					{
						activeSkill.InActive();
					}
					else
					{
						activeSkill.Active();
					}
				}
			}
		}
		if (Target.model.CommandSkill == null)
		{
			return;
		}
		int iD2 = Target.model.CommandSkill.ID;
		ActiveSkillCtrl activeSkill2 = Target.skillCtrl.GetActiveSkill(iD2);
		if (activeSkill2 != null)
		{
			if (isInActive)
			{
				activeSkill2.InActive();
			}
			else
			{
				activeSkill2.Active();
			}
		}
	}

	public void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ChangeActiveSkillState(isInActive: true);
		}
		else
		{
			ChangeActiveSkillState(isInActive: false);
		}
	}

	public void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			ChangeActiveSkillState(isInActive: false);
		}
		else
		{
			ChangeActiveSkillState(isInActive: true);
		}
	}

	public void ExcuteTrigger(int index, TriggerParam param)
	{
	}
}
