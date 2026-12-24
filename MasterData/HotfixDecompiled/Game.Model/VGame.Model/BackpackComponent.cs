namespace VGame.Model
{
	[ComponentOf(typeof(SystemDomainComponent))]
	[SystemDomainMainComponent(ESystemDomainType.Backpack)]
	public class BackpackComponent : Entity, IAwake, IReset
	{
		public const string Module = "Backpack";

		public Dictionary<int, ItemData> VirtualItems { get; set; }

		public List<ItemData> BagItemsList { get; set; }

		public Action<int, long, long> OnVirtualItemCountChanged { get; set; }
	}
}
