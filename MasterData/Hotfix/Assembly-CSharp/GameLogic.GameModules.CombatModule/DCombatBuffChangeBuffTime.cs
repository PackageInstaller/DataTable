using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffChangeBuffTime : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Update()
	{
		base.Update();
	}

	protected override void Trigger()
	{
		float in_sec = _buffData.intParam[0].ToFloat10000() * GetCountBonus;
		float in_percent = _buffData.floatParam[0].ToFloat10000() * GetCountBonus;
		_core.Self.ExpandBuffTime(_buffData.stringParam[0], in_sec, in_percent);
	}
}
