using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MoveToMapPointNode : BaseBubbleNode
{
	private Vector2Int _targetPosition;

	private NodeState _currentState = NodeState.Running;

	private bool _isRandomPosition;

	public MoveToMapPointNode(Vector2Int targetMeshPos)
	{
		_targetPosition = targetMeshPos;
		_isRandomPosition = targetMeshPos == HomelandConstant.CantTriggerPos;
		nodeName = "MoveToMapPoint";
	}

	public override NodeState Execute()
	{
		if (blackboard == null)
		{
			return NodeState.Failure;
		}
		HomeLandNpcEntity npcEntity = blackboard.npcEntity;
		if (npcEntity == null || !npcEntity.isSuccessfullyLoaded)
		{
			return NodeState.Failure;
		}
		HomeLandAutoNavigationComponent component = npcEntity.GetComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent);
		if (component == null)
		{
			return NodeState.Failure;
		}
		if (npcEntity.currentMeshPos == _targetPosition)
		{
			_currentState = NodeState.Success;
			return _currentState;
		}
		if (component.isNavigating)
		{
			_currentState = NodeState.Running;
			return _currentState;
		}
		Vector2Int vector2Int = _targetPosition;
		if (_isRandomPosition || vector2Int == HomelandConstant.CantTriggerPos)
		{
			vector2Int = HomeLandUtils.GetRandomCanArrivePoint(blackboard.npcEntity.Floor);
			if (vector2Int == HomelandConstant.CantTriggerPos)
			{
				_currentState = NodeState.Failure;
				return _currentState;
			}
			_targetPosition = vector2Int;
		}
		if (!component.NavigateTo(vector2Int, OnArrive))
		{
			_currentState = NodeState.Failure;
			return _currentState;
		}
		_currentState = NodeState.Running;
		return _currentState;
	}

	private void OnArrive()
	{
		_currentState = NodeState.Success;
	}

	public override void OnEnter()
	{
		_currentState = NodeState.Running;
		if (_isRandomPosition)
		{
			_targetPosition = HomelandConstant.CantTriggerPos;
		}
		base.OnEnter();
	}

	public override void OnReset()
	{
		base.OnReset();
		_currentState = NodeState.Running;
		if (_isRandomPosition)
		{
			_targetPosition = HomelandConstant.CantTriggerPos;
		}
	}
}
