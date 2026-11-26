using System;
using System.Collections.Generic;
using Azur.Perf;
using Lens.Framework.Core;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ResStrategyMgr : Singleton<ResStrategyMgr>
{
	private static Dictionary<ResModule, ResStrategyModule> m_Modules = new Dictionary<ResModule, ResStrategyModule>();

	public static MemoryLevel memoryLevel => RuntimePerf.memoryLevel;

	public static ModelResStrategy model => GetModule(ResModule.ModelManager) as ModelResStrategy;

	public static ClassMgrStrategy classManager => GetModule(ResModule.ClassManager) as ClassMgrStrategy;

	public static AnimatorMgrStrategy animator => GetModule(ResModule.Animator) as AnimatorMgrStrategy;

	public static EffectResStrategy effect => GetModule(ResModule.Effect) as EffectResStrategy;

	public static BattleConfigStrategy battleConfig => GetModule(ResModule.BattleConfig) as BattleConfigStrategy;

	public static TimelineResStrategy timeline => GetModule(ResModule.SkillTimeline) as TimelineResStrategy;

	public static PreloadSkillStrategy preloadSkill => GetModule(ResModule.PreloadSkill) as PreloadSkillStrategy;

	public static FightingUIResStrategy PreloadUI => GetModule(ResModule.PreloadUI) as FightingUIResStrategy;

	public override void Initialize(Options options = null)
	{
	}

	public override void Update()
	{
	}

	public override void LateUpdate()
	{
	}

	public override void Reset()
	{
	}

	public override void Dispose()
	{
	}

	public static ResStrategyModule GetModule(ResModule module)
	{
		if (!m_Modules.TryGetValue(module, out var value))
		{
			switch (module)
			{
			case ResModule.ModelManager:
				value = new ModelResStrategy();
				break;
			case ResModule.ClassManager:
				value = new ClassMgrStrategy();
				break;
			case ResModule.Effect:
				value = new EffectResStrategy();
				break;
			case ResModule.BattleConfig:
				value = new BattleConfigStrategy();
				break;
			case ResModule.SkillTimeline:
				value = new TimelineResStrategy();
				break;
			case ResModule.Animator:
				value = new AnimatorMgrStrategy();
				break;
			case ResModule.PreloadSkill:
				value = new PreloadSkillStrategy();
				break;
			case ResModule.PreloadUI:
				value = new FightingUIResStrategy();
				break;
			}
			value?.InitProperty();
			m_Modules.set_Item(module, value);
		}
		return value;
	}

	public static T GetValue<T>(ResModule module, int key) where T : struct
	{
		return GetModule(module).GetValue<T>(key);
	}

	public static Dictionary<ResModule, ResStrategyModule> GetAllModules()
	{
		return new Dictionary<ResModule, ResStrategyModule>(m_Modules);
	}

	public static ResModule[] GetAllModuleTypes()
	{
		return (ResModule[])Enum.GetValues(typeof(ResModule));
	}
}
