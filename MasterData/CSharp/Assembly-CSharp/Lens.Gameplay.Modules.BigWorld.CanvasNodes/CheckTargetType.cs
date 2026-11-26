using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Description("判断此目标是本阵,防御塔,还是奇波,还是boss ///0：本塔,1:防御塔 2：奇波 3：boss")]
[Name("判断目标类型", 0)]
[Category("KiBo")]
public class CheckTargetType : ConditionTask
{
	[Name("检测目标", 0)]
	[BlackboardOnly]
	public BBParameter<EntityWrap> targetEntity;

	[Name("比较值", 0)]
	public BBParameter<int> compareTo;

	protected override string info => "判断当前目标类型0：本塔,1:防御塔 2：奇波 3：boss";

	protected override bool OnCheck()
	{
		if (targetEntity.value.entity == null || targetEntity.value.entity.entity == null)
		{
			return false;
		}
		Entity entity = targetEntity.value.entity.entity;
		bool result = false;
		switch (entity.data.entityType)
		{
		case EEntityType.BaseTower:
			result = compareTo.value == 0;
			break;
		case EEntityType.DefenseTower:
			result = compareTo.value == 1;
			break;
		case EEntityType.KiBo:
			result = compareTo.value == 2;
			break;
		case EEntityType.KiBoMonster:
			result = compareTo.value == 2;
			break;
		case EEntityType.KiBoBoss:
			result = compareTo.value == 3;
			break;
		}
		return result;
	}
}
