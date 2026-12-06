public class Skill45062 : PassiveSkillCtrl
{
	private bool _originStatus;

	private bool _originMoveIsJump;

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_originStatus = _unit.model.isMoveIgnoreWall;
		_originMoveIsJump = _unit.model.moveTypeIsJump;
		_unit.MoveIgnoreWall(ignore: true);
		_unit.SetMoveType(isJump: true);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		if (!_unit.model.IsDead)
		{
			_unit.MoveIgnoreWall(_originStatus);
			_unit.SetMoveType(_originMoveIsJump);
		}
	}

	public override void OnPause(PerformData performData)
	{
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
	}

	public override void OnContinue(PerformData performData)
	{
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.MoveIgnoreWall(_originStatus);
			_unit.SetMoveType(_originMoveIsJump);
		}
		else
		{
			_unit.MoveIgnoreWall(ignore: true);
			_unit.SetMoveType(isJump: true);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.MoveIgnoreWall(ignore: true);
			_unit.SetMoveType(isJump: true);
		}
		else
		{
			_unit.MoveIgnoreWall(_originStatus);
			_unit.SetMoveType(_originMoveIsJump);
		}
	}

	public override void Clear()
	{
		base.Clear();
	}
}
