using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class InteractActionNode : BehaviorTreeNode
{
	private enum InteractStage
	{
		MoveToTarget,
		PerformInteract,
		WaitDuration
	}

	private int _targetEntityId;

	private HomeLandInteractType _interactType;

	private BaseHomeLandEntity _targetEntity;

	private HomeLandInteractComponent _interactComponent;

	private Vector2Int _interactPos;

	private NodeState _currentState = NodeState.Running;

	private InteractStage _currentStage;

	private const float InteractArriveDistance = 0.25f;

	public InteractActionNode(int targetEntityId, HomeLandInteractType interactType, float interactDuration = 2f, float moveSpeed = 3f)
	{
		_targetEntityId = targetEntityId;
		_interactType = interactType;
		nodeName = "InteractAction";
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
		if (!npcEntity.isSuccessfullyLoaded)
		{
			return NodeState.Running;
		}
		return _currentStage switch
		{
			InteractStage.MoveToTarget => MoveToInteractTarget(npcEntity), 
			InteractStage.PerformInteract => PerformInteract(npcEntity), 
			InteractStage.WaitDuration => WaitInteractDuration(npcEntity), 
			_ => NodeState.Failure, 
		};
	}

	private NodeState MoveToInteractTarget(HomeLandNpcEntity npcEntity)
	{
		if (_targetEntity == null)
		{
			if (!FindInteractTarget(npcEntity))
			{
				return NodeState.Failure;
			}
			if (_targetEntity == null || !_targetEntity.isSuccessfullyLoaded)
			{
				return NodeState.Running;
			}
			_interactComponent = _targetEntity.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
			if (_interactComponent == null)
			{
				ResetTarget();
				return NodeState.Failure;
			}
			_interactPos = _interactComponent.GetTriggerLogicPos();
			if (_interactPos == HomelandConstant.CantTriggerPos)
			{
				_targetEntity = null;
				return NodeState.Running;
			}
		}
		HomeLandAutoNavigationComponent component = npcEntity.GetComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent);
		if (component == null)
		{
			ResetTarget();
			return NodeState.Failure;
		}
		if (npcEntity.currentMeshPos == _interactPos)
		{
			if (!_interactComponent.TryGetRealTriggerPos(_interactPos, out var realPos))
			{
				ResetTarget();
				return NodeState.Failure;
			}
			if (Vector3.Distance(npcEntity.currentPhysicalPos, realPos) > 0.25f)
			{
				if (!component.isNavigating)
				{
					return StartNavigateToInteractPosition(npcEntity, component, realPos);
				}
				return NodeState.Running;
			}
			_currentStage = InteractStage.PerformInteract;
			return NodeState.Running;
		}
		if (!component.isNavigating)
		{
			if (!_interactComponent.TryGetRealTriggerPos(_interactPos, out var realPos2))
			{
				ResetTarget();
				return NodeState.Failure;
			}
			return StartNavigateToInteractPosition(npcEntity, component, realPos2);
		}
		if (!_interactComponent.CanInteractPos(_interactPos, npcEntity.id))
		{
			component.StopNavigate(force: true, breakNavPath: true);
			ResetTarget();
			return NodeState.Failure;
		}
		return NodeState.Running;
	}

	private NodeState StartNavigateToInteractPosition(HomeLandNpcEntity npcEntity, HomeLandAutoNavigationComponent navigation, Vector3 realPosition)
	{
		if (navigation.NavigateToInteractPosition(realPosition, OnArriveAtInteractPosition))
		{
			return NodeState.Running;
		}
		if (Vector3.Distance(npcEntity.currentPhysicalPos, realPosition) <= 0.25f)
		{
			_currentStage = InteractStage.PerformInteract;
			return NodeState.Running;
		}
		ResetTarget();
		return NodeState.Failure;
	}

	private void OnArriveAtInteractPosition()
	{
		_currentStage = InteractStage.PerformInteract;
	}

	private NodeState PerformInteract(HomeLandNpcEntity npcEntity)
	{
		if (_targetEntity == null)
		{
			return NodeState.Failure;
		}
		if (!_interactComponent.Interact(npcEntity, _interactPos))
		{
			ResetTarget();
			return NodeState.Failure;
		}
		HomeLandAutoNavigationComponent component = npcEntity.GetComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent);
		if (component != null && component.isNavigating)
		{
			component.StopNavigate();
		}
		npcEntity.StartWork(_targetEntity, _interactType).Forget();
		_currentStage = InteractStage.WaitDuration;
		return NodeState.Running;
	}

	private NodeState WaitInteractDuration(HomeLandNpcEntity npcEntity)
	{
		if (npcEntity.workType == HomeLandInteractType.None)
		{
			ResetTarget();
			return NodeState.Success;
		}
		return NodeState.Running;
	}

	private bool TrySetupTarget(HomeLandNpcEntity npcEntity, BaseHomeLandEntity targetEntity)
	{
		if (targetEntity == null || targetEntity.Floor != npcEntity.Floor || !targetEntity.canInteract)
		{
			return false;
		}
		if (!targetEntity.isSuccessfullyLoaded)
		{
			return false;
		}
		_interactComponent = targetEntity.GetComponent<HomeLandInteractComponent>(ETComponentType.HomeLandInteractComponent);
		if (_interactComponent == null || _interactComponent.interactType != _interactType)
		{
			return false;
		}
		_interactPos = _interactComponent.GetTriggerLogicPos();
		return _interactPos != HomelandConstant.CantTriggerPos;
	}

	private bool FindInteractTarget(HomeLandNpcEntity npcEntity)
	{
		HomeLandEntityCtrl entityCtrl = Singleton<HomeLandModule>.Instance.homeLandController.entityCtrl;
		BaseHomeLandEntity targetEntity = ((_targetEntityId > 0) ? entityCtrl.GetEntityById(_targetEntityId) : entityCtrl.GetRandomInteractFurnitureEntity(npcEntity.Floor, npcEntity.id, _interactType));
		if (!TrySetupTarget(npcEntity, targetEntity))
		{
			ResetTarget();
			return false;
		}
		_targetEntity = targetEntity;
		return true;
	}

	public override void OnEnter()
	{
		_currentState = NodeState.Running;
		ResetTarget();
		base.OnEnter();
	}

	public override void OnExit()
	{
		HomeLandNpcEntity homeLandNpcEntity = blackboard?.npcEntity;
		if (homeLandNpcEntity != null)
		{
			HomeLandAutoNavigationComponent component = homeLandNpcEntity.GetComponent<HomeLandAutoNavigationComponent>(ETComponentType.HomeLandAutoNavigationComponent);
			if (component != null && component.isNavigating)
			{
				component.StopNavigate(force: true, breakNavPath: true);
			}
			homeLandNpcEntity.ExitInteractTarget();
		}
		ResetTarget();
		base.OnExit();
	}

	private void ResetTarget()
	{
		_targetEntity = null;
		_interactComponent = null;
		_interactPos = HomelandConstant.CantTriggerPos;
		_currentStage = InteractStage.MoveToTarget;
	}

	public override void OnReset()
	{
		base.OnReset();
		_currentState = NodeState.Running;
		ResetTarget();
		_interactComponent = null;
		_interactPos = HomelandConstant.CantTriggerPos;
	}
}
