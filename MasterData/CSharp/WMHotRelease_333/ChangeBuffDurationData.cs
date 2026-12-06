public class ChangeBuffDurationData : BattlePerformData
{
	public BaseUnitCtrl Unit;

	public MapGridItemCtrl GridTarget;

	public int StatusId;

	public int NewDuration;

	private int _oldDuration;

	public override void PreExcute()
	{
		BaseSkillStatus baseSkillStatus = null;
		if (Unit != null)
		{
			baseSkillStatus = Unit.BuffContainer.GetStatus(StatusId);
		}
		else if (GridTarget != null)
		{
			baseSkillStatus = GridTarget.BuffContainer.GetStatus(StatusId);
		}
		if (baseSkillStatus != null)
		{
			_oldDuration = baseSkillStatus.GetCurrentDurationNum();
			baseSkillStatus.SetDuration(NewDuration);
		}
	}

	public override void Undo()
	{
		BaseSkillStatus baseSkillStatus = null;
		if (Unit != null)
		{
			baseSkillStatus = Unit.BuffContainer.GetStatus(StatusId);
		}
		else if (GridTarget != null)
		{
			baseSkillStatus = GridTarget.BuffContainer.GetStatus(StatusId);
		}
		baseSkillStatus?.SetDuration(_oldDuration);
	}

	public override void Clear()
	{
		base.Clear();
		Unit = null;
		StatusId = 0;
		NewDuration = 0;
		_oldDuration = 0;
	}
}
