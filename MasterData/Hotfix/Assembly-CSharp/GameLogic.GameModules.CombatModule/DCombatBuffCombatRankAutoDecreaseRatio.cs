using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffCombatRankAutoDecreaseRatio : DCombatBuff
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
		float ratio = _buffData.floatParam[0].ToFloat10000();
		Singleton<SignalManager>.Get().Find<Signal_Combat__CombatRankRatioChange_autoDecrease>()?.Invoke(ratio);
	}

	public override void Cancel()
	{
		float num = _buffData.floatParam[0].ToFloat10000();
		Singleton<SignalManager>.Get().Find<Signal_Combat__CombatRankRatioChange_autoDecrease>()?.Invoke(-1f * num);
	}
}
