using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.TriggerEffect;

public class SummonItem : BaseTriggerEffect
{
	private Trigger m_trigger;

	private int itemID;

	public override void Execute()
	{
		if (Macro.log)
		{
			LogManager.Log($"正在召唤物体：{itemID}");
		}
		int entityId = EntityManager.GenerateRandomEntityId();
		ItemData data = ClassManager.Get<ItemData>();
		DataPropertyUtility.InitItemData(data, entityId, new ItemPropertyInitInfo
		{
			owner = null,
			pos = m_trigger.position,
			rot = m_trigger.rotation,
			configID = itemID,
			CampType = ECampType.Monster
		});
		EntityManager.CreateEntity<ItemEntity>(data, new BaseHandler());
	}

	public override void Parse(TriggerEffectParams triggerEffectParams, Trigger trigger)
	{
		m_trigger = trigger;
		itemID = triggerEffectParams.customParam.get_Item(0);
	}
}
