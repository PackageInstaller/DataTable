namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurBehaviourTreeGraphOwnerCreateData : AzurGraphOwnerCreateDataBase
{
	public override EAzurGraphOwnerType GetGraphType()
	{
		return EAzurGraphOwnerType.BehaviourTree;
	}
}
