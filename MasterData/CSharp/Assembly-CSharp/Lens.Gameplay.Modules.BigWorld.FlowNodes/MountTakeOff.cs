using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Lens.Gameplay.Modules.BigWorld.FlowNodes;

[Name("坐骑起飞", 0)]
[Category("WorldNodes/Functions/Check")]
[Description("坐骑起飞")]
public class MountTakeOff : FlowNode
{
	protected override void RegisterPorts()
	{
		if (EntityManager.ControllingEntity.entity is MountEntity mountEntity && mountEntity.data.controlProperty.CanAir && mountEntity.data.controlProperty.currentMoveType != ControlProperty.EMoveType.Air)
		{
			mountEntity.state.SetTrigger(mountEntity.state.globalData.TakeOff);
		}
	}
}
