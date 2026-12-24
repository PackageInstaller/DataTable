namespace GCloud
{
	public class ZoneRouteInfo : RouteInfoBase
	{
		public uint TypeId;

		public uint ZoneId;

		public ZoneRouteInfo()
			: base(RouteType.Zone)
		{
			TypeId = 0u;
			ZoneId = 0u;
		}

		public ZoneRouteInfo(uint typeId, uint zoneId)
			: base(RouteType.Zone)
		{
			TypeId = typeId;
			ZoneId = zoneId;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			base.WriteTo(writer);
			writer.Write(TypeId);
			writer.Write(ZoneId);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			base.ReadFrom(reader);
			reader.Read(ref TypeId);
			reader.Read(ref ZoneId);
		}

		protected override RouteInfoBase onCopyInstance()
		{
			return new ZoneRouteInfo
			{
				TypeId = TypeId,
				ZoneId = ZoneId
			};
		}
	}
}
