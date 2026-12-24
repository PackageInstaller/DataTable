namespace VGame.Battle.Function
{
	[FriendOf(typeof(RouterAddressComponent))]
	public static class RouterAddressComponentSystem
	{
		public class RouterAddressComponentAwakeSystem : AwakeSystem<RouterAddressComponent>
		{
			protected override void Awake(RouterAddressComponent self)
			{
			}
		}

		public static IPEndPoint GetAddress(this RouterAddressComponent self, string host, int port)
		{
			return new IPEndPoint(NetworkHelper.GetHostAddress((string)(host)), port);
		}
	}
}
