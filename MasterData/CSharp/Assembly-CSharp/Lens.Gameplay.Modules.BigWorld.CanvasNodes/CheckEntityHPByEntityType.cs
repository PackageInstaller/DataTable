using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Action")]
[Description("检测对应类型的实体的生命值")]
[Name("检测对应类型的实体的生命值", 0)]
public class CheckEntityHPByEntityType : ConditionTask
{
	public enum CompareType
	{
		[InspectorName(">=")]
		GreaterEqual,
		[InspectorName("<=")]
		LessEqual
	}

	[Name("比较类型", 0)]
	public CompareType compareType;

	[Name("实体类型", 0)]
	public BBParameter<EEntityTypeFilter> entityTypeFilter;

	[Name("目标生命值百分比(0~1)", 0)]
	public BBParameter<float> hpRatio;

	[Name("找到的实体ID", 0)]
	public BBParameter<int> entityId;

	protected override string info => "检测对应类型的实体的生命值";

	protected override bool OnCheck()
	{
		foreach (EntityHandle item in EntityManager.GetAllAliveEntity())
		{
			AliveEntity aliveEntity = item.GetEntity<AliveEntity>();
			if (((1 << (int)aliveEntity.data.entityType) & (int)entityTypeFilter.value) <= 0)
			{
				continue;
			}
			float num = aliveEntity.data.aliveProperty.hp / aliveEntity.data.aliveProperty.maxHp;
			switch (compareType)
			{
			case CompareType.GreaterEqual:
				if (num >= hpRatio.value)
				{
					entityId.value = aliveEntity.data.entityId;
					return true;
				}
				break;
			case CompareType.LessEqual:
				if (num <= hpRatio.value)
				{
					entityId.value = aliveEntity.data.entityId;
					return true;
				}
				break;
			}
		}
		return false;
	}
}
