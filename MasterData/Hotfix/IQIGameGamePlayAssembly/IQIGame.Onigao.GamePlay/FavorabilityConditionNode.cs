namespace IQIGame.Onigao.GamePlay;

public class FavorabilityConditionNode : BehaviorTreeNode
{
	private int _targetNpcId;

	private int _minFavorability;

	private int _maxFavorability;

	private bool _useRange;

	public FavorabilityConditionNode(int targetNpcId, int minFavorability)
	{
		_targetNpcId = targetNpcId;
		_minFavorability = minFavorability;
		_useRange = false;
		nodeName = "FavorabilityCondition";
	}

	public FavorabilityConditionNode(int targetNpcId, int minFavorability, int maxFavorability)
	{
		_targetNpcId = targetNpcId;
		_minFavorability = minFavorability;
		_maxFavorability = maxFavorability;
		_useRange = true;
		nodeName = "FavorabilityCondition";
	}

	public override void Init(BehaviorTreeBlackboard blackboard)
	{
		base.Init(blackboard);
	}

	public override NodeState Execute()
	{
		if (blackboard == null)
		{
			return NodeState.Failure;
		}
		HomeLandNpcEntity npcEntity = blackboard.npcEntity;
		if (npcEntity == null)
		{
			return NodeState.Failure;
		}
		if (npcEntity.npcData == null)
		{
			return NodeState.Failure;
		}
		int favorability = GetFavorability(npcEntity, _targetNpcId);
		if (_useRange)
		{
			if (favorability >= _minFavorability && favorability <= _maxFavorability)
			{
				return NodeState.Success;
			}
			return NodeState.Failure;
		}
		if (favorability >= _minFavorability)
		{
			return NodeState.Success;
		}
		return NodeState.Failure;
	}

	private int GetFavorability(HomeLandNpcEntity npcEntity, int targetNpcId)
	{
		return npcEntity.npcData.happiness;
	}
}
