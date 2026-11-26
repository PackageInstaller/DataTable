using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

namespace Azur.Gameplay.Graph.BevTree;

[Name("LookAtTarget-看目标关闭", 0)]
[Description("通过ik组件实现")]
public class LookAtTargetOff : CommonOneBaseAction
{
	protected override bool OnPlay()
	{
		if (entity == null)
		{
			return true;
		}
		entity.entity.Transmit(ETransmitType.DisableNPCLookAtPlayer, null);
		entity.entity.Transmit(ETransmitType.DisableLookAtIK, null);
		return true;
	}
}
