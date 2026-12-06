namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffFrail : DCombatBuff
{
	public int level;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		level = _buffData.intParam[0];
	}
}
