namespace GCloud
{
	public abstract class TreeNodeBase : ApolloBufferBase
	{
		public int Id;

		public int ParentId;

		public string Name;

		public TreeNodeTag Tag;

		public TdirCustomData CustomData;

		private TreeNodeType type;

		public TreeNodeType Type => type;

		public TreeNodeBase(TreeNodeType type)
		{
			this.type = type;
		}

		public bool IsCategory()
		{
			return type == TreeNodeType.Category;
		}

		public bool IsLeaf()
		{
			return type == TreeNodeType.Leaf;
		}

		public bool IsRoot()
		{
			if (IsCategory())
			{
				return ParentId == -1;
			}
			return false;
		}

		protected override void BeforeEncode(ApolloBufferWriter writer)
		{
			writer.Write(type);
			writer.Write(Id);
			writer.Write(ParentId);
			writer.Write(Name);
			writer.Write(Tag);
			writer.Write(CustomData);
		}

		protected override void BeforeDecode(ApolloBufferReader reader)
		{
			reader.Read(ref type);
			reader.Read(ref Id);
			reader.Read(ref ParentId);
			reader.Read(ref Name);
			reader.Read(ref Tag);
			reader.Read(ref CustomData);
		}
	}
}
