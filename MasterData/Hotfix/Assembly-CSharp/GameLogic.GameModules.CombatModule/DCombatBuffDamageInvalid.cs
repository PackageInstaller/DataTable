namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffDamageInvalid : DCombatBuff
{
	public int type;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		type = _buffData.intParam[0];
	}
}
