namespace Azur.Gameplay.WorldGraph.AzurGraphOwner;

public class AzurFsmGraphOwnerCreateData : AzurGraphOwnerCreateDataBase
{
	public override EAzurGraphOwnerType GetGraphType()
	{
		return EAzurGraphOwnerType.Fsm;
	}
}
