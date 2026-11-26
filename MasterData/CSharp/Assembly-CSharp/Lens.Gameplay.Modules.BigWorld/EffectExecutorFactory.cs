using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Lens.Gameplay.Modules.BigWorld;

internal static class EffectExecutorFactory
{
	private static readonly Dictionary<TTriggerElementParams.ETriggerEffectType, IEffectExecutor> s_Executors;

	static EffectExecutorFactory()
	{
		s_Executors = new Dictionary<TTriggerElementParams.ETriggerEffectType, IEffectExecutor>();
		s_Executors.set_Item(TTriggerElementParams.ETriggerEffectType.CastSkill, (IEffectExecutor)new SkillCasterExecutor());
		s_Executors.set_Item(TTriggerElementParams.ETriggerEffectType.InjectElement, (IEffectExecutor)new ElementInjectorExecutor());
		s_Executors.set_Item(TTriggerElementParams.ETriggerEffectType.ElementSwitch, (IEffectExecutor)new ElementSwitchExecutor());
		s_Executors.set_Item(TTriggerElementParams.ETriggerEffectType.ElementText, (IEffectExecutor)new ElementTextExecutor());
		s_Executors.set_Item(TTriggerElementParams.ETriggerEffectType.SetBlackboard, (IEffectExecutor)new BlackboardSetterExecutor());
		s_Executors.set_Item(TTriggerElementParams.ETriggerEffectType.RemoveBullet, (IEffectExecutor)new BulletRemoverExecutor());
	}

	public static IEffectExecutor GetExecutor(TTriggerElementParams.ETriggerEffectType effectType)
	{
		s_Executors.TryGetValue(effectType, out var value);
		return value;
	}

	public static void Warmup()
	{
		if (s_Executors.Count == 0)
		{
			MJLog.LogError("EffectExecutorFactory.Warmup: executor table empty");
		}
	}
}
