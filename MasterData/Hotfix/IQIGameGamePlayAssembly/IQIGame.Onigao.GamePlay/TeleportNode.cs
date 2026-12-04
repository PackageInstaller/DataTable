using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class TeleportNode : BehaviorTreeNode
{
	private Vector2Int _targetPosition;

	private int _targetFloor;

	private string _effectPath;

	public TeleportNode(Vector2Int targetPosition, int targetFloor, string effectPath = "")
	{
		_targetPosition = targetPosition;
		_targetFloor = targetFloor;
		_effectPath = effectPath;
		nodeName = "Teleport";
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
		npcEntity.currentPhysicalPos = HomeLandUtils.GridToWorld(_targetPosition);
		npcEntity.npcData.floor = _targetFloor;
		npcEntity.currentMeshPos = _targetPosition;
		if (npcEntity.isSuccessfullyLoaded && npcEntity.transform != null)
		{
			npcEntity.transform.position = npcEntity.currentPhysicalPos;
		}
		string.IsNullOrEmpty(_effectPath);
		return NodeState.Success;
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
