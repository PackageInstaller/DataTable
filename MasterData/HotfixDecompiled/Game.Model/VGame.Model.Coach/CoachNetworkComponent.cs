namespace VGame.Model.Coach
{
	[ComponentOf(typeof(CoachComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Persistent)]
	public class CoachNetworkComponent : Entity, IAwake, IReset
	{
	}
}
