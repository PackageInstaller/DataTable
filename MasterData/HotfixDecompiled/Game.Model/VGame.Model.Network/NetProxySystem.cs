namespace VGame.Model.Network
{
	[FriendOf(typeof(NetTransportComponent))]
	public static class NetProxySystem
	{
		[EntitySystem]
		public class VGame_Model_Network_NetTransportComponent_AwakeSystem : AwakeSystem<NetTransportComponent>
		{
			protected override void Awake(NetTransportComponent self)
			{
				NetProxySystem.Awake((NetTransportComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this NetTransportComponent self)
		{
			self.CONNECTION_CLS_TYPES.Add(ExprUtility.Multiply((-1691519837), (0)), typeof(GCloudConnection));
			self._connectionDict = new Dictionary<int, GCloudConnection>();
			self._connectionsArr = new List<GCloudConnection>();
			self._typeProvider = new MessageTypeProvider();
			int num = ExprUtility.Multiply((-1691519837), (0));
			TraceRt.ViewEnter((462903856));
			MessageRouter router = ((Entity)(self)).AddChild<MessageRouter>((((byte)num)) != 0);
			TraceRt.ViewExit();
			self._router = router;
			self._messageQueue = new MessageQueue(self._router);
		}
	}
}
