namespace GCloud
{
	public class ServerRouteInfo : RouteInfoBase
	{
		public ulong ServerId;

		public ServerRouteInfo()
			: base(RouteType.Server)
		{
			ServerId = 0uL;
		}

		public ServerRouteInfo(ulong serverId)
			: base(RouteType.Server)
		{
			ServerId = serverId;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			base.WriteTo(writer);
			writer.Write(ServerId);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			base.ReadFrom(reader);
			reader.Read(ref ServerId);
		}

		protected override RouteInfoBase onCopyInstance()
		{
			return new ServerRouteInfo
			{
				ServerId = ServerId
			};
		}
	}
}
