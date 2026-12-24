namespace GCloud
{
	public class TDirRoleCollection : ApolloBufferBase
	{
		public List<TDirRoleInfo> RoleInfos;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(RoleInfos);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref RoleInfos);
		}
	}
}
