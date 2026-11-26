using Azur.Gameplay.Config;

namespace Azur.Gameplay.WorldGraph;

public class GraphOwnerInitVariableData : GraphOperateData
{
	public IPropertyVariable propertyVariable;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	protected override void OnClear()
	{
		propertyVariable = null;
	}

	public override EOperateType GetOperateType()
	{
		return EOperateType.GraphVariable;
	}
}
