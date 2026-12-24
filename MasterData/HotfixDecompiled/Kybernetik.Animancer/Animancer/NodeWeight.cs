namespace Animancer
{
	public readonly struct NodeWeight
	{
		public readonly AnimancerNode Node;

		public readonly float StartingWeight;

		public NodeWeight(AnimancerNode node)
		{
			Node = node;
			StartingWeight = node.Weight;
		}

		public NodeWeight(AnimancerNode node, float startingWeight)
		{
			Node = node;
			StartingWeight = startingWeight;
		}

		public NodeWeight(NodeWeight copyFrom, CloneContext context)
		{
			Node = context.GetOrCreateCloneOrOriginal(copyFrom.Node);
			StartingWeight = copyFrom.StartingWeight;
		}

		public void AppendDescription(StringBuilder text, float targetWeight)
		{
			if (Node == null)
			{
				text.Append("Null: ").Append(StartingWeight).Append(" -> ")
					.Append(targetWeight);
			}
			else
			{
				text.Append(Node.GetPath()).Append(": ").Append(StartingWeight)
					.Append(" -> ")
					.Append(Node.Weight)
					.Append(" -> ")
					.Append(targetWeight);
			}
		}
	}
}
