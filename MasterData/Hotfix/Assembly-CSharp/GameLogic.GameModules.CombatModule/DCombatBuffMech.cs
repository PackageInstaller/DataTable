namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffMech : DCombatBuff
{
	public int mechId;

	public string alias;

	public string skillAlias;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		mechId = _buffData.intParam[0];
		alias = _buffData.stringParam[0];
		skillAlias = _buffData.stringParam[1];
	}
}
