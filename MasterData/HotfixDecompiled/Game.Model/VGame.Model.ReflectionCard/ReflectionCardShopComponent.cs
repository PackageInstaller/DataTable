namespace VGame.Model.ReflectionCard
{
	[ComponentOf(typeof(CrossDomainComponent))]
	[SystemDomainCrossComponent(new ESystemDomainType[]
	{
		ESystemDomainType.Cultivation,
		ESystemDomainType.FairPVP
	})]
	public class ReflectionCardShopComponent : Entity, IAwake
	{
		public const string Module = "ReflectionCardShop";

		public EReflectionCardShopType ShopType;

		public int Points;

		public int Level;

		public int RefreshedCount;

		public int MaxRefreshCount;

		public bool IsUpgradeUnlocked;

		public int UpgradedCount;

		public int MaxUpgradeCount;

		public int NextUpgradeCost;

		public List<ReflectionShopCardData> ShopCards;

		public List<ReflectionShopCardData> BackpackCards;
	}
}
