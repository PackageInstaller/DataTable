namespace IQIGame.Onigao.GamePlay;

public class BaseBubbleNode : BehaviorTreeNode
{
	protected int bubbleCid;

	public override NodeState Execute()
	{
		return NodeState.Success;
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (bubbleCid > 0)
		{
			blackboard.npcEntity?.ShowBubble(bubbleCid);
		}
	}
}
