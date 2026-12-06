namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffElementChange : DCombatBuff
{
	public int type;

	public int priority;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		type = _buffData.intParam[0];
		priority = _buffData.intParam[1];
	}
}
