namespace GCloud
{
	public class LeafNode : TreeNodeBase
	{
		public TreeNodeFlag Flag;

		public string Url;

		public TDirRoleCollection RoleCollection;

		public LeafNode()
			: base(TreeNodeType.Leaf)
		{
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Flag);
			writer.Write(Url);
			writer.Write(RoleCollection);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref Flag);
			reader.Read(ref Url);
			reader.Read(ref RoleCollection);
		}
	}
}
