namespace GCloud
{
	public class TconndInitInfo : ConnectorInitInfo
	{
		public TconndInitInfo()
		{
			InfoType = 0u;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			base.WriteTo(writer);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			base.ReadFrom(reader);
		}
	}
}
