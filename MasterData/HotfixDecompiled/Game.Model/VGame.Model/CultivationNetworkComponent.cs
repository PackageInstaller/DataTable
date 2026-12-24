namespace VGame.Model
{
	[ComponentOf(typeof(CultivationComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Persistent)]
	public class CultivationNetworkComponent : Entity, IAwake, IReset
	{
	}
}
