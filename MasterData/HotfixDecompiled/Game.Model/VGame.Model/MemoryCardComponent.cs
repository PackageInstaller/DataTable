namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.MemoryCard)]
	public class MemoryCardComponent : Entity, IAwake, IReset
	{
		public const string Module = "MemoryCard";

		public StagedMemoryCardInfo StagedMemoryCard { get; set; }
	}
}
