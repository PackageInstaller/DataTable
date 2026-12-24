namespace GCloud
{
	public class NodeWrapper : ApolloBufferBase
	{
		public TreeNodeType Type;

		public CategoryNode Category;

		public LeafNode Leaf;

		public TreeNodeBase GetNode()
		{
			if (IsCategory())
			{
				return Category;
			}
			if (IsLeaf())
			{
				return Leaf;
			}
			return null;
		}

		public bool IsCategory()
		{
			return Type == TreeNodeType.Category;
		}

		public bool IsLeaf()
		{
			return Type == TreeNodeType.Leaf;
		}

		public bool IsRoot()
		{
			if (IsCategory())
			{
				return Category.IsRoot();
			}
			return false;
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(Type);
			switch (Type)
			{
			case TreeNodeType.Category:
				writer.Write(Category);
				break;
			case TreeNodeType.Leaf:
				writer.Write(Leaf);
				break;
			}
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			int v = 0;
			reader.Read(ref v);
			Type = (TreeNodeType)v;
			switch (Type)
			{
			case TreeNodeType.Category:
				Category = new CategoryNode();
				reader.Read(ref Category);
				break;
			case TreeNodeType.Leaf:
				Leaf = new LeafNode();
				reader.Read(ref Leaf);
				break;
			}
		}
	}
}
