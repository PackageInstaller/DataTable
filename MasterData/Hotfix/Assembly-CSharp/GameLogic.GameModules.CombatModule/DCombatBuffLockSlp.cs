namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffLockSlp : DCombatBuff
{
	public int lockType;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		lockType = _buffData.intParam[0];
	}
}
