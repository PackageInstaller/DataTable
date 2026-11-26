namespace Azur.Gameplay.WorldGraph.AzurGraph;

public class AzurBehaviourTreeGraphCreateData : AzurGraphCreateDataBase
{
	public override EAzurGraphOwnerType GetGraphType()
	{
		return EAzurGraphOwnerType.BehaviourTree;
	}
}
