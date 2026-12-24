namespace GCloud
{
	public class GConndInitInfo : ConnectorInitInfo
	{
		public ulong UnitID;

		public string ServiceName;

		public GConndInitInfo(ulong id, string name)
		{
			UnitID = id;
			ServiceName = name;
			InfoType = 1u;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			base.WriteTo(writer);
			writer.Write(UnitID);
			writer.Write(ServiceName);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			base.ReadFrom(reader);
			reader.Read(ref UnitID);
			reader.Read(ref ServiceName);
		}
	}
}
