using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待攻击命中")]
[Name("等待攻击命中", 0)]
public class WaitAttackHit : WaitTriggerBase
{
	[Name("攻击者", 0)]
	public BBParameter<EntityHandle> attackerEntity = new BBParameter<EntityHandle>();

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
		if (obj is OnElementInjectedTriggerParams { element: DamageElement element } && element.tags.Contains(22) && element.realConfig.isValidConfig && (element.realConfig.damageType == EDamageType.MeleeMagic || element.realConfig.damageType == EDamageType.MeleePhysical || element.realConfig.damageType == EDamageType.RangeMagic || element.realConfig.damageType == EDamageType.RangePhysical) && element?.attacker.entity as AliveEntity == attackerEntity.value?.GetEntity<AliveEntity>())
		{
			Trigger();
		}
	}
}
