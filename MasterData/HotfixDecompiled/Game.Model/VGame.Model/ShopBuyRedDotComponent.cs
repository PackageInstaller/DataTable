namespace VGame.Model
{
	[ComponentOf(typeof(Scene))]
	public class ShopBuyRedDotComponent : Entity, IAwake, IDestroy
	{
		public ShopBuyRedDotStore Store;

		public ulong LoadedUid;

		public bool PendingSave;

		public bool SuppressPush;

		public int SuppressToken;
	}
}
