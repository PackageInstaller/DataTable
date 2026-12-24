namespace GCloud
{
	public abstract class RouteInfoBase : ApolloBufferBase
	{
		public RouteType RouteType;

		public bool AllowLost;

		protected RouteInfoBase(RouteType routeType)
		{
			RouteType = routeType;
			AllowLost = true;
		}

		public RouteInfoBase CopyInstance()
		{
			RouteInfoBase routeInfoBase = onCopyInstance();
			if (routeInfoBase != null)
			{
				routeInfoBase.RouteType = RouteType;
				routeInfoBase.AllowLost = AllowLost;
			}
			return routeInfoBase;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write((int)RouteType);
			writer.Write(AllowLost);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref RouteType);
			reader.Read(ref AllowLost);
		}

		protected abstract RouteInfoBase onCopyInstance();

		public static RouteInfoBase CreateRouteInfo(RouteType routeType)
		{
			return routeType switch
			{
				RouteType.Server => (RouteInfoBase)new ServerRouteInfo(), 
				RouteType.Zone => new ZoneRouteInfo(), 
				RouteType.Name => new NameRouteInfo(), 
				RouteType.NameData => new NameDataRouteInfo(), 
				_ => null, 
			};
		}
	}
}
