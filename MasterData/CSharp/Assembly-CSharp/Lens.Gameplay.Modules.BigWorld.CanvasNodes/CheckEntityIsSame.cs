using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Name("检查两个entity是否相等", 0)]
[Category("Entity")]
public class CheckEntityIsSame : ConditionTask
{
	public BBParameter<EntityWrap> source;

	public BBParameter<EntityWrap> target;

	protected override string info => "检查两个entity是否相等";

	protected override bool OnCheck()
	{
		if (source.value.entity?.entity == null || target.value.entity?.entity == null)
		{
			return false;
		}
		return source.value.entity.GetEntity<AliveEntity>().data.entityId == target.value.entity.GetEntity<AliveEntity>().data.entityId;
	}
}
