namespace Azur.Gameplay.WorldGraph;

public abstract class GraphOwnerAnimSetParamBase : GraphOperateData
{
	public int entityId;

	public override EOperateType GetOperateType()
	{
		return EOperateType.GraphAnim;
	}

	public abstract EGraphAnimOperateType GraphAnimOperateType();

	protected override void OnClear()
	{
		entityId = 0;
	}
}
