using Framework.Helper;
using GameLogic.Helper;

namespace GameLogic.GameModules.CombatModule;

public class DCombatBuffCombatTimeScale : DCombatBuff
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
		float num = _buffData.floatParam[0].ToFloat10000();
		num /= GetCountBonus;
		int in_prior = _buffData.intParam[0];
		float in_length = -1f;
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().AddCombaterScale(_core.Self, num, in_length, in_prior);
		}
	}

	public override void Cancel()
	{
		float in_scale = _buffData.floatParam[0].ToFloat10000();
		int in_prior = _buffData.intParam[0];
		float in_length = -1f;
		if (MonoSingleton<DCombatFramePlayer>.Valid())
		{
			MonoSingleton<DCombatFramePlayer>.Get().RemoveCombaterScale(_core.Self, in_scale, in_length, in_prior);
		}
	}
}
