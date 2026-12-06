using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffChangeBuffCycle : DCombatBuff
{
	public string alias;

	public float percent;

	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		alias = _buffData.stringParam[0];
		percent = _buffData.floatParam[0].ToFloat10000() * GetCountBonus;
	}
}
