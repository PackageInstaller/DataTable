namespace IQIGame.Onigao.GamePlay;

public class NpcStateConditionNode : BehaviorTreeNode
{
	private readonly HomeLandNpcState _requiredState;

	public NpcStateConditionNode(HomeLandNpcState requiredState)
	{
		_requiredState = requiredState;
		nodeName = "NpcStateCondition";
	}

	public override NodeState Execute()
	{
		HomeLandNpcEntity homeLandNpcEntity = blackboard?.npcEntity;
		if (homeLandNpcEntity == null)
		{
			return NodeState.Failure;
		}
		HomeLandNpcState state = homeLandNpcEntity.State;
		if (!((_requiredState == HomeLandNpcState.Normal) ? (state == HomeLandNpcState.Normal) : ((state & _requiredState) == _requiredState)))
		{
			return NodeState.Failure;
		}
		return NodeState.Success;
	}
}
