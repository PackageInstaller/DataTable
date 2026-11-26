using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待造成治疗")]
[Name("等待造成治疗", 0)]
public class WaitEntityGiveHeal : WaitTriggerBase
{
	[Name("召唤奇波", 0)]
	public BBParameter<EntityHandle> summonedEntity = new BBParameter<EntityHandle>();

	[Name("目标奇波", 0)]
	public BBParameter<EntityHandle> targetEntity = new BBParameter<EntityHandle>();

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnElementInjected, OnElementInjected);
	}

	private void OnElementInjected(BaseTriggerParams obj)
	{
		if (obj is OnElementInjectedTriggerParams { element: DamageElement element } && element.tags.Contains(21))
		{
			AliveEntity aliveEntity = element?.attacker.entity as AliveEntity;
			AliveEntity aliveEntity2 = element?.executor.entity as AliveEntity;
			if ((summonedEntity == null || summonedEntity.value == null || aliveEntity == summonedEntity.value?.GetEntity<AliveEntity>()) && (targetEntity == null || targetEntity.value == null || aliveEntity2 == targetEntity.value?.GetEntity<AliveEntity>()))
			{
				Trigger();
			}
		}
	}
}
