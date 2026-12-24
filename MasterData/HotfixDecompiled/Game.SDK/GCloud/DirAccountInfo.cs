namespace GCloud
{
	public class DirAccountInfo : ApolloBufferBase
	{
		public string openid;

		public int tree_id;

		public int leaf_id;

		public long login_time;

		public long role_id;

		public int role_level;

		public string role_name;

		public string user_data;

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(openid);
			writer.Write(tree_id);
			writer.Write(leaf_id);
			writer.Write(login_time);
			writer.Write(role_id);
			writer.Write(role_level);
			writer.Write(role_name);
			writer.Write(user_data);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref openid);
			reader.Read(ref tree_id);
			reader.Read(ref leaf_id);
			reader.Read(ref login_time);
			reader.Read(ref role_id);
			reader.Read(ref role_level);
			reader.Read(ref role_name);
			reader.Read(ref user_data);
		}
	}
}
