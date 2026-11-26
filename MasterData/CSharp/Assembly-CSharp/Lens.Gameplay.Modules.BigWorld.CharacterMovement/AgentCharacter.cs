using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class AgentCharacter : Character
{
	public delegate void ArrivedEventHandler();

	[Space(15f)]
	[Tooltip("Should the agent brake automatically to avoid overshooting the destination point? \nIf true, the agent will brake automatically as it nears the destination.")]
	[SerializeField]
	private bool _autoBraking = true;

	[Tooltip("Distance from target position to start braking.")]
	[SerializeField]
	private float _brakingDistance;

	[Tooltip("Stop within this distance from the target position.")]
	[SerializeField]
	private float _stoppingDistance = 1f;

	private NewNavMeshAgent _agent;

	protected bool _mouseButtonPressed;

	protected NewNavMeshAgent agent
	{
		get
		{
			if (_agent == null)
			{
				TryGetComponent<NewNavMeshAgent>(out _agent);
			}
			return _agent;
		}
	}

	public bool autoBraking
	{
		get
		{
			return _autoBraking;
		}
		set
		{
			_autoBraking = value;
			agent.autoBraking = _autoBraking;
		}
	}

	public float brakingDistance
	{
		get
		{
			return _brakingDistance;
		}
		set
		{
			_brakingDistance = Mathf.Max(0.0001f, value);
		}
	}

	public float brakingRatio
	{
		get
		{
			if (!autoBraking)
			{
				return 1f;
			}
			if (!agent.hasPath)
			{
				return 1f;
			}
			return Mathf.Clamp(agent.remainingDistance / brakingDistance, 0.1f, 1f);
		}
	}

	public float stoppingDistance
	{
		get
		{
			return _stoppingDistance;
		}
		set
		{
			_stoppingDistance = Mathf.Max(0f, value);
			if (agent != null)
			{
				agent.stoppingDistance = _stoppingDistance;
			}
		}
	}

	protected InputAction mousePositionInputAction { get; set; }

	protected InputAction mouseClickInputAction { get; set; }

	public event ArrivedEventHandler Arrived;

	protected virtual Vector2 GetMousePosition()
	{
		if (mousePositionInputAction != null)
		{
			return mousePositionInputAction.ReadValue<Vector2>();
		}
		return Vector2.zero;
	}

	protected virtual void OnMouseClick(InputAction.CallbackContext context)
	{
		_mouseButtonPressed = context.started || context.performed;
	}

	public virtual void OnArrive()
	{
		Arrived?.Invoke();
	}

	protected override void OnMovementModeChanged(MovementMode prevMovementMode, int prevCustomMode)
	{
		base.OnMovementModeChanged(prevMovementMode, prevCustomMode);
		if (IsDisabled())
		{
			StopMovement();
		}
	}

	public virtual NewNavMeshAgent GetNavMeshAgent()
	{
		return agent;
	}

	protected virtual void SyncNavMeshAgent()
	{
		agent.angularSpeed = rotationRate;
		agent.speed = GetMaxSpeed();
		agent.acceleration = GetMaxAcceleration();
		agent.velocity = GetVelocity();
		agent.nextPosition = GetPosition();
		agent.radius = characterMovement.radius;
		agent.height = (IsCrouching() ? crouchedHeight : unCrouchedHeight);
	}

	public virtual bool HasPath()
	{
		return agent.hasPath;
	}

	public virtual bool IsPathFollowing()
	{
		if (agent.hasPath)
		{
			return !agent.isStopped;
		}
		return false;
	}

	public virtual void MoveToLocation(Vector3 location, Action arriveCallback)
	{
		if ((location - GetPosition()).projectedOnPlane(GetUpVector()).sqrMagnitude >= MathLib.Square(stoppingDistance))
		{
			agent.SetDestinationWithNavMesh(location, null, arriveCallback);
		}
	}

	public virtual void StopMovement()
	{
		agent.ResetPath();
		SetMovementDirection(Vector3.zero);
	}

	protected virtual void PathFollowing()
	{
		if (IsDisabled() || !IsPathFollowing())
		{
			return;
		}
		if (agent.remainingDistance <= stoppingDistance)
		{
			StopMovement();
			OnArrive();
			return;
		}
		Vector3 desiredVelocity = agent.desiredVelocity.projectedOnPlane(GetUpVector()) * brakingRatio;
		if (desiredVelocity.sqrMagnitude < MathLib.Square(minAnalogWalkSpeed))
		{
			desiredVelocity = desiredVelocity.normalized * minAnalogWalkSpeed;
		}
		SetMovementDirection(desiredVelocity.normalized * ComputeAnalogInputModifier(desiredVelocity));
	}

	protected override void Move()
	{
		PathFollowing();
		base.Move();
	}

	protected override void InitPlayerInput()
	{
		base.InitPlayerInput();
		if (!(inputActions == null))
		{
			mousePositionInputAction = inputActions.get_Item("Mouse Position");
			mousePositionInputAction?.Enable();
			mouseClickInputAction = inputActions.get_Item("Mouse Click");
			if (mouseClickInputAction != null)
			{
				mouseClickInputAction.started += OnMouseClick;
				mouseClickInputAction.performed += OnMouseClick;
				mouseClickInputAction.canceled += OnMouseClick;
				mouseClickInputAction.Enable();
			}
		}
	}

	protected override void DeinitPlayerInput()
	{
		base.DeinitPlayerInput();
		if (mousePositionInputAction != null)
		{
			mousePositionInputAction.Disable();
			mousePositionInputAction = null;
		}
		if (mouseClickInputAction != null)
		{
			mouseClickInputAction.started -= OnMouseClick;
			mouseClickInputAction.performed -= OnMouseClick;
			mouseClickInputAction.canceled -= OnMouseClick;
			mouseClickInputAction.Disable();
			mouseClickInputAction = null;
		}
	}

	protected override void HandleInput()
	{
		if (inputActions == null)
		{
			return;
		}
		if (_mouseButtonPressed)
		{
			Vector2 mousePosition = GetMousePosition();
			Ray ray = camera.ScreenPointToRay(mousePosition);
			LayerMask collisionLayers = characterMovement.collisionLayers;
			if (Physics.Raycast(queryTriggerInteraction: characterMovement.triggerInteraction, ray: ray, hitInfo: out var hitInfo, maxDistance: float.PositiveInfinity, layerMask: collisionLayers))
			{
				MoveToLocation(hitInfo.point, null);
			}
		}
		else if (!IsPathFollowing())
		{
			base.HandleInput();
		}
	}

	protected override void OnReset()
	{
		base.OnReset();
		autoBraking = true;
		brakingDistance = 2f;
		stoppingDistance = 1f;
	}

	protected override void OnOnValidate()
	{
		base.OnOnValidate();
		brakingDistance = _brakingDistance;
		stoppingDistance = _stoppingDistance;
	}

	protected override void OnAwake()
	{
		base.OnAwake();
		agent.autoBraking = autoBraking;
		agent.stoppingDistance = stoppingDistance;
		agent.updatePosition = false;
		agent.updateRotation = false;
		agent.updateUpAxis = false;
	}

	protected override void OnLateUpdate()
	{
		SyncNavMeshAgent();
	}
}
