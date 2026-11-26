namespace Lens.Gameplay.Modules.BigWorld.TriggerEffect;

public class SummonUnitGroup : BaseTriggerEffect
{
	private int unitGroupID;

	private ECampType m_campType;

	private string path;

	private Trigger m_trigger;

	public override void Execute()
	{
	}

	public override void Parse(TriggerEffectParams triggerEffectParams, Trigger trigger)
	{
		m_trigger = trigger;
		unitGroupID = triggerEffectParams.customParam.get_Item(0);
		m_campType = ((triggerEffectParams.customParam.Count <= 1) ? ECampType.Monster : ((ECampType)triggerEffectParams.customParam.get_Item(1)));
		path = "Config/Battle/Formations/" + unitGroupID + ".bytes";
	}

	public override void OnReset()
	{
		unitGroupID = 0;
	}
}
