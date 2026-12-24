namespace GCloud
{
	public class CategoryNode : TreeNodeBase
	{
		public CategoryNode()
			: base(TreeNodeType.Category)
		{
		}

		public override void WriteTo(ApolloBufferWriter write)
		{
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
		}
	}
}
