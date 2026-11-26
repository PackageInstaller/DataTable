namespace Azur.Gameplay.WorldGraph.AzurGraph;

public class AzurFsmGraphCreateData : AzurGraphCreateDataBase
{
	public override EAzurGraphOwnerType GetGraphType()
	{
		return EAzurGraphOwnerType.Fsm;
	}
}
