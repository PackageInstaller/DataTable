namespace Azur.Gameplay.WorldGraph.AzurGraph;

public class AzurFlowGraphCreateData : AzurGraphCreateDataBase
{
	public override EAzurGraphOwnerType GetGraphType()
	{
		return EAzurGraphOwnerType.Flow;
	}
}
