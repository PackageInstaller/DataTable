using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Category("WorldUnit")]
[Name("操作WorldUnit行为树", 0)]
[Description("操作WorldUnit行为树")]
public class OperateUnitBehaviourTree : CommonOneBaseAction
{
	[Name("操作类型", 0)]
	public BBParameter<GraphComponent.EOperateType> operateType = GraphComponent.EOperateType.Stop;

	protected override bool OnPlay()
	{
		ulong num = unitId;
		WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(num);
		if (worldUnit == null)
		{
			return false;
		}
		GraphComponent component = worldUnit.GetComponent<GraphComponent>();
		if (component == null)
		{
			return false;
		}
		component.OperateAI(operateType.value);
		return true;
	}
}
