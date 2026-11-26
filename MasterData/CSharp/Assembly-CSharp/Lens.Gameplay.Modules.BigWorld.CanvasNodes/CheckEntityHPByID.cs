using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Action")]
[Description("检测对应ID的实体的生命值")]
[Name("检测对应ID的实体的生命值", 0)]
public class CheckEntityHPByID : ConditionTask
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

	[Name("目标实体ID", 0)]
	public BBParameter<int> entityId;

	[Name("目标生命值百分比(0~1)", 0)]
	public BBParameter<float> hpRatio;

	protected override string info => "检测对应ID的实体的生命值";

	protected override bool OnCheck()
	{
		AliveEntity aliveEntity = EntityManager.GetAliveEntity(entityId.value)?.entity as AliveEntity;
		if (aliveEntity.IsValid())
		{
			float num = aliveEntity.data.aliveProperty.hp / aliveEntity.data.aliveProperty.maxHp;
			switch (compareType)
			{
			case CompareType.GreaterEqual:
				if (num >= hpRatio.value)
				{
					return true;
				}
				break;
			case CompareType.LessEqual:
				if (num <= hpRatio.value)
				{
					return true;
				}
				break;
			}
		}
		return false;
	}
}
