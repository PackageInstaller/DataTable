namespace GCloud
{
	public class NameDataRouteInfo : RouteInfoBase
	{
		public string ServiceName;

		public string UserData;

		public NameDataRouteInfo(string serviceName, string userData)
			: base(RouteType.NameData)
		{
			ServiceName = serviceName;
			UserData = userData;
		}

		public NameDataRouteInfo()
			: base(RouteType.NameData)
		{
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			base.WriteTo(writer);
			writer.Write(ServiceName);
			writer.Write(UserData);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			base.ReadFrom(reader);
			reader.Read(ref ServiceName);
			reader.Read(ref UserData);
		}

		protected override RouteInfoBase onCopyInstance()
		{
			return new NameDataRouteInfo
			{
				ServiceName = ServiceName,
				UserData = UserData
			};
		}
	}
}
