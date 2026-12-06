namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffSetMaxCount : DCombatBuff
{
	public int maxCount;

	public string alias;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		maxCount = _buffData.intParam[0];
		if (maxCount < 1)
		{
			maxCount = 1;
		}
		alias = _buffData.stringParam[0];
	}
}
