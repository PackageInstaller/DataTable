using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/MonstertBattle/Action")]
[Description("等待奇波召唤")]
[Name("等待奇波召唤", 0)]
public class WaitKiBoSummon : WaitTriggerBase
{
	[Name("目标ConfigId", 0)]
	public int configId;

	[Name("目标阵营", 0)]
	public ECampType campType;

	[Name("召唤出的奇波", 0)]
	public BBParameter<EntityHandle> summonedEntity;

	protected override void OnRegister()
	{
		SmartTriggerManager.RegisterEventTrigger(ETriggerType.OnSummonEnd, OnSummonEnd);
	}

	protected override void OnUnregister()
	{
		SmartTriggerManager.UnregisterEventTrigger(ETriggerType.OnSummonEnd, OnSummonEnd);
	}

	private void OnSummonEnd(BaseTriggerParams obj)
	{
		if (obj is TransmitTriggerParams transmitTriggerParams && transmitTriggerParams.entity.entity is KiBoEntity kiBoEntity && kiBoEntity.data.campType == campType && (kiBoEntity.data.configId == configId || configId < 0))
		{
			summonedEntity.value = transmitTriggerParams.entity;
			Trigger();
		}
	}
}
