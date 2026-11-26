using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.Manager.GamepadLight;

internal static class GamepadLightEventHandler
{
	public static void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.SkillRebound, OnHeroRebound);
		EventManager.AddEvent(EEventType.CastSkill, OnHeroCastSkill);
	}

	public static void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.SkillRebound, OnHeroRebound);
		EventManager.RemoveEvent(EEventType.CastSkill, OnHeroCastSkill);
	}

	private static void OnHeroRebound(BaseEventArgs args)
	{
		if (args is SkillReboundEventArgs { skillTag: not null } e)
		{
			HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
			if (heroEntity != null && e.entityId == heroEntity.data.entityId && (e.skillTag.Contains(18) || e.skillTag.Contains(19)))
			{
				GamepadLightController.Play(100);
			}
		}
	}

	private static void OnHeroCastSkill(EEventType type, BaseEventArgs args)
	{
		if (args is CastSkillArgs { type: 4 } castSkillArgs)
		{
			HeroEntity heroEntity = EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>();
			if (heroEntity != null && castSkillArgs.entityId == heroEntity.data.entityId)
			{
				GamepadLightController.Play(101);
			}
		}
	}
}
