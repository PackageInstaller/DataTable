namespace GCloud
{
	public class G6InitInfo : ConnectorInitInfo
	{
		public G6InitInfo()
		{
			InfoType = 23u;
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
