using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffRpChange : DCombatBuff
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
		long num = _core.Self.MaxRp;
		int x = _buffData.intParam[0] + (int)(num * (long)_buffData.floatParam[0] / 10000);
		x = x.Multi(GetCountBonus);
		_core.Self.EarnRp(x, -1, isFromRageBall: false);
	}
}
