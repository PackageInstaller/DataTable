namespace GCloud
{
	public class DirAccountInfoList : ApolloBufferBase
	{
		public List<DirAccountInfo> AccountInfos;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(AccountInfos);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref AccountInfos);
		}
	}
}
