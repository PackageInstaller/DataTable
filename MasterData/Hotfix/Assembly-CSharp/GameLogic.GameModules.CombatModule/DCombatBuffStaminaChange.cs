using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffStaminaChange : DCombatBuff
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
		float num = _buffData.intParam[0];
		if (num == 0f)
		{
			num = _buffData.floatParam[0].ToFloat10000() + _core.Self.StaminaMax * _buffData.floatParam[1].ToFloat10000();
		}
		num *= GetCountBonus;
		_core.Self.AddStamina(num);
		_ = Cycle;
		_ = 0f;
	}
}
