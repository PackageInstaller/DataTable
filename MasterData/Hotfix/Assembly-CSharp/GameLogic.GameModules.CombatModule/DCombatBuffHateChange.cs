namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffHateChange : DCombatBuff
{
	public int change;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		change = _buffData.intParam[0];
		_core.Self.AddHate(change);
	}

	public override void Cancel()
	{
		_core.Self.AddHate(-change);
	}
}
