using Lens.Gameplay.Modules.BigWorld.NodeCanvas.BehaviourTrees;

namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurSubBehaviourTreeGraphOwnerCreateData : AzurGraphOwnerCreateDataBase
{
	public BehaviourTreeOwner parentGraphOwner;

	public override EAzurGraphOwnerType GetGraphType()
	{
		return EAzurGraphOwnerType.SubBehaviourTree;
	}

	protected override void OnClear()
	{
		parentGraphOwner = null;
	}
}
