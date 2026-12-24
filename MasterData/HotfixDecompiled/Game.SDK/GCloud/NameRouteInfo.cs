namespace GCloud
{
	public class NameRouteInfo : RouteInfoBase
	{
		public string ServiceName;

		public NameRouteInfo(string serviceName)
			: base(RouteType.Name)
		{
			ServiceName = serviceName;
		}

		public NameRouteInfo()
			: base(RouteType.Name)
		{
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			base.WriteTo(writer);
			writer.Write(ServiceName);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			base.ReadFrom(reader);
			reader.Read(ref ServiceName);
		}

		protected override RouteInfoBase onCopyInstance()
		{
			return new NameRouteInfo
			{
				ServiceName = ServiceName
			};
		}
	}
}
