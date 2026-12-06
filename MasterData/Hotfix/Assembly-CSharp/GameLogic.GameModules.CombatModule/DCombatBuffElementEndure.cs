using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffElementEndure : DCombatBuff
{
	protected override void Start()
	{
	}

	protected override void Trigger()
	{
		int num = _buffData.intParam[0];
		int num2 = _buffData.intParam[1];
		float mul = _buffData.floatParam[0].ToFloat10000();
		num2 = _core.ElementEndure.GetMaxEndure(num).Multi(mul) + num2;
		num2 = num2.Multi(GetCountBonus);
		_core.EarnElementEndure(num, num2, null);
	}
}
