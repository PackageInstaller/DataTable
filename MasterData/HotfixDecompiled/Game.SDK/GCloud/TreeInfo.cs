namespace GCloud
{
	public class TreeInfo : ApolloBufferBase
	{
		private List<NodeWrapper> nodeList = new List<NodeWrapper>();

		public List<NodeWrapper> NodeList
		{
			get
			{
				if (nodeList == null)
				{
					nodeList = new List<NodeWrapper>();
				}
				return nodeList;
			}
		}

		public int TreeId
		{
			get
			{
				if (NodeList != null && NodeList.Count > 0)
				{
					for (int i = 0; i < NodeList.Count; i++)
					{
						NodeWrapper nodeWrapper = NodeList[i];
						if (nodeWrapper != null && nodeWrapper.IsRoot())
						{
							TreeNodeBase node = nodeWrapper.GetNode();
							if (node != null)
							{
								return node.Id;
							}
						}
					}
				}
				return -1;
			}
		}

		public override void WriteTo(ApolloBufferWriter writer)
		{
			writer.Write(NodeList);
		}

		public override void ReadFrom(ApolloBufferReader reader)
		{
			reader.Read(ref nodeList);
		}
	}
}
