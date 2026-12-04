using System.Collections.Generic;

namespace IQIGame.Onigao.GamePlay;

public abstract class CompositeNode : BehaviorTreeNode
{
	public abstract IReadOnlyList<BehaviorTreeNode> Children { get; }

	public abstract void AddChild(BehaviorTreeNode childNode);
}
