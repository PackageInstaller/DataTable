namespace GCloud
{
	public class TDirRoleInfo : ApolloBufferBase
	{
		public string OpenId;

		public int TreeId;

		public int LeafId;

		public ulong LastLoginTime;

		public ulong RoleId;

		public int RoleLevel;

		public string RoleName;

		public string UserData;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(OpenId);
			writer.Write(TreeId);
			writer.Write(LeafId);
			writer.Write(LastLoginTime);
			writer.Write(RoleId);
			writer.Write(RoleLevel);
			writer.Write(RoleName);
			writer.Write(UserData);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref OpenId);
			reader.Read(ref TreeId);
			reader.Read(ref LeafId);
			reader.Read(ref LastLoginTime);
			reader.Read(ref RoleId);
			reader.Read(ref RoleLevel);
			reader.Read(ref RoleName);
			reader.Read(ref UserData);
		}
	}
}
