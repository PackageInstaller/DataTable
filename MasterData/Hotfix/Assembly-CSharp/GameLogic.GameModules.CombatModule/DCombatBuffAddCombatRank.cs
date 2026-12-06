using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffAddCombatRank : DCombatBuff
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
		int point = _buffData.intParam[0];
		float pointPercent = _buffData.floatParam[0].ToFloat10000();
		Singleton<SignalManager>.Get().Find<Signal_Combat__CombatRankPointChange>()?.Invoke(point, pointPercent, 1f);
	}
}
