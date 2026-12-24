namespace GCloud
{
	public class TreeCollection : ApolloBufferBase
	{
		private List<TreeInfo> treeList = new List<TreeInfo>();

		public List<TreeInfo> TreeList
		{
			get
			{
				if (treeList == null)
				{
					treeList = new List<TreeInfo>();
				}
				return treeList;
			}
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(TreeList);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref treeList);
		}
	}
}
