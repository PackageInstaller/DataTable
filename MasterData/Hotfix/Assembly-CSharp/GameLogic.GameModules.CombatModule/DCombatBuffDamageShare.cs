namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffDamageShare : DCombatBuff
{
	public string bulletAlias;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		bulletAlias = _buffData.stringParam[0];
	}
}
