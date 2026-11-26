namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurFlowGraphOwnerCreateData : AzurGraphOwnerCreateDataBase
{
	public override EAzurGraphOwnerType GetGraphType()
	{
		return EAzurGraphOwnerType.Flow;
	}
}
