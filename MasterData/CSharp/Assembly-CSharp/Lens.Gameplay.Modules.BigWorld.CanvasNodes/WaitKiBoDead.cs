using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待奇波死亡")]
[Name("等待奇波死亡", 0)]
public class WaitKiBoDead : WaitTriggerBase
{
	[Name("召唤奇波", 0)]
	public BBParameter<EntityHandle> summonedEntity = new BBParameter<EntityHandle>();

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnDead, OnDead);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnDead, OnDead);
	}

	private void OnDead(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams transmitTriggerParams && transmitTriggerParams.entity.entity == summonedEntity.value?.GetEntity<AliveEntity>())
		{
			Trigger();
		}
	}
}
