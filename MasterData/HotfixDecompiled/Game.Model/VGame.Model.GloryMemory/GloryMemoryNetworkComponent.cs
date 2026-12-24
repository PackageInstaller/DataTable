namespace VGame.Model.GloryMemory
{
	[ComponentOf(typeof(GloryMemoryComponent))]
	[SystemDomainSubComponent(ESystemDomainComponentLifetime.Persistent)]
	public class GloryMemoryNetworkComponent : Entity, IAwake, IReset
	{
	}
}
