using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.WorldGraph;

public class GraphOwnerSetVariableData : GraphOperateData
{
	public EGraphOwnerOperateVariableType OperateVariableType;

	public GraphOwner graphOwner;

	public override EOperateType GetOperateType()
	{
		return EOperateType.GraphVariable;
	}

	protected override void OnClear()
	{
		OperateVariableType = EGraphOwnerOperateVariableType.None;
		graphOwner = null;
	}
}
