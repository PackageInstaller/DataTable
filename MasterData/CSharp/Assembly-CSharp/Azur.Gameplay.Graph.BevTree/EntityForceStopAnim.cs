using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("强制打断Entity动画", 0)]
[Description("强制打断Entity动画")]
public class EntityForceStopAnim : EntityOneBaseAction
{
	protected override bool OnPlay()
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		AliveEntity aliveEntity = entity.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		aliveEntity.ForceStopAnim();
		return true;
	}
}
