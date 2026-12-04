using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class BornActionNode : BehaviorTreeNode
{
	private Vector2Int _spawnPosition;

	public BornActionNode(Vector2Int spawnPosition)
	{
		_spawnPosition = spawnPosition;
		nodeName = "BornAction";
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
		npcEntity.currentPhysicalPos = HomeLandUtils.GridToWorld(_spawnPosition);
		npcEntity.currentMeshPos = _spawnPosition;
		return NodeState.Success;
	}

	public override void OnReset()
	{
		base.OnReset();
		_spawnPosition = Vector2Int.zero;
	}
}
