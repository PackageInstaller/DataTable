using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("记录进入弱响应", 0)]
[Description("记录弱响应行为")]
public class MarkEnterWeakReaction : EntityOneBaseAction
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
		aliveEntity.Transmit(ETransmitType.MarkEnterWeakReaction, null);
		return true;
	}
}
