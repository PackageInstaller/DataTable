using Azur.Gameplay.Core.Pool;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("操作行为树", 0)]
[Description("操作行为树")]
public class OperateBehaviourTree : CommonOneBaseAction
{
	[Name("操作类型", 0)]
	public BBParameter<GraphOwnerOperateData.OperateType> operateType = GraphOwnerOperateData.OperateType.Stop;

	protected override bool OnPlay()
	{
		GraphOwnerOperateData graphOwnerOperateData = PoolManager.Instance.FastGet<GraphOwnerOperateData>();
		graphOwnerOperateData.graphOwnerType = GraphOwnerOperateData.GraphOwnerType.behaviourTree;
		graphOwnerOperateData.operateType = GraphOwnerOperateData.OperateType.Stop;
		entity.entity.Transmit(ETransmitType.GraphOwnerOperate, graphOwnerOperateData);
		graphOwnerOperateData.OnReset();
		PoolManager.Instance.FastRecycle(graphOwnerOperateData);
		return true;
	}
}
