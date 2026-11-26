using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("设满警戒值", 0)]
[Description("设警戒值至最大值")]
public class SetToMaxAlertValue : EntityOneBaseAction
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
		aliveEntity.Transmit(ETransmitType.SetToMaxAlert, null);
		return true;
	}
}
