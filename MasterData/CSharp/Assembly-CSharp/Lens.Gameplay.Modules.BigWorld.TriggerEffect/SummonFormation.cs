using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.TriggerEffect;

public class SummonFormation : BaseTriggerEffect
{
	private MyVector3 m_position;

	private EEntityType m_entityType;

	private int m_configID;

	private List<MyVector3> childrenPositions = new List<MyVector3>(1);

	public override void Execute()
	{
	}

	public override void Parse(TriggerEffectParams param, Trigger trigger)
	{
		m_position = trigger.position;
		m_entityType = (EEntityType)param.customParam.get_Item(0);
		m_configID = param.customParam.get_Item(1);
		childrenPositions.Clear();
		for (int i = 0; i < param.customFloat.Count; i += 3)
		{
			MyFloat x = param.customFloat.get_Item(i);
			MyFloat y = param.customFloat.get_Item(i + 1);
			MyFloat z = param.customFloat.get_Item(i + 2);
			childrenPositions.Add(new MyVector3(x, y, z));
		}
	}
}
