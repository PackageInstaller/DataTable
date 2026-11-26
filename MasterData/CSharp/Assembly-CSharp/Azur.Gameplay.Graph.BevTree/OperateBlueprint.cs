using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("操作蓝图", 0)]
[Description("操作蓝图")]
public class OperateBlueprint : CommonOneBaseAction
{
	public BBParameter<GraphOwnerOperateData.OperateType> operateType = GraphOwnerOperateData.OperateType.Stop;

	protected override bool OnPlay()
	{
		GraphOwnerOperateData graphOwnerOperateData = ClassManager.Get<GraphOwnerOperateData>();
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.flow;
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
		entity.entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		ClassManager.Free(graphOwnerOperateData);
		return true;
	}
}
