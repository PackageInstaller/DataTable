using System;
using CustomGamePlay;
using Dreamteck;
using Dreamteck.Splines;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

namespace CSnap.Core;

public class SplineNavmeshFollower : SplineTracer
{
	public enum ESplineNavMeshFollowerState
	{
		InActive,
		Active
	}

	[HideInInspector]
	public SplineFollower.Wrap wrapMode;

	[HideInInspector]
	public SplineFollower.FollowMode followMode;

	[HideInInspector]
	public bool autoStartPosition;

	[SerializeField]
	[HideInInspector]
	[FormerlySerializedAs("follow")]
	private bool _follow = true;

	[SerializeField]
	[HideInInspector]
	[Range(0f, 1f)]
	private double _startPosition;

	[HideInInspector]
	public bool preserveUniformSpeedWithOffset;

	[SerializeField]
	[HideInInspector]
	private float _followSpeed = 1f;

	[SerializeField]
	[HideInInspector]
	private float _followDuration = 1f;

	[SerializeField]
	[HideInInspector]
	private FollowerSpeedModifier _speedModifier = new FollowerSpeedModifier();

	[SerializeField]
	[HideInInspector]
	private SplineFollower.FloatEvent _unityOnEndReached;

	[SerializeField]
	[HideInInspector]
	private SplineFollower.FloatEvent _unityOnBeginningReached;

	private double lastClippedPercent = -1.0;

	private NavMeshAgent _navmeshAgent;

	[SerializeField]
	[HideInInspector]
	protected SplineNavMeshTransformModule _navMeshMotion;

	public float followSpeed
	{
		get
		{
			return _followSpeed;
		}
		set
		{
			if (_followSpeed == value)
			{
				return;
			}
			_followSpeed = value;
			_ = _direction;
			if (!Mathf.Approximately(_followSpeed, 0f))
			{
				if (_followSpeed < 0f)
				{
					direction = Spline.Direction.Backward;
				}
				if (_followSpeed > 0f)
				{
					direction = Spline.Direction.Forward;
				}
			}
		}
	}

	public override Spline.Direction direction
	{
		get
		{
			return base.direction;
		}
		set
		{
			base.direction = value;
			if (_direction == Spline.Direction.Forward)
			{
				if (_followSpeed < 0f)
				{
					_followSpeed = 0f - _followSpeed;
				}
			}
			else if (_followSpeed > 0f)
			{
				_followSpeed = 0f - _followSpeed;
			}
		}
	}

	public float followDuration
	{
		get
		{
			return _followDuration;
		}
		set
		{
			if (_followDuration != value)
			{
				if (value < 0f)
				{
					value = 0f;
				}
				_followDuration = value;
			}
		}
	}

	public bool follow
	{
		get
		{
			return _follow;
		}
		set
		{
			if (_follow != value)
			{
				if (autoStartPosition)
				{
					Project(GetTransform().position, ref evalResult);
					SetPercent(evalResult.percent);
				}
				_follow = value;
			}
		}
	}

	public FollowerSpeedModifier speedModifier => _speedModifier;

	public ESplineNavMeshFollowerState State { get; private set; }

	public Vector3 Destination { get; private set; }

	public SplineNavMeshTransformModule navMeshMotion
	{
		get
		{
			if (_navMeshMotion == null)
			{
				_navMeshMotion = new SplineNavMeshTransformModule();
			}
			return _navMeshMotion;
		}
	}

	public event Action<double> onEndReached;

	public event Action<double> onBeginningReached;

	public SplineNavmeshFollower()
	{
		buildOnAwake = true;
		autoStartPosition = true;
	}

	protected override void Awake()
	{
		base.Awake();
		State = ESplineNavMeshFollowerState.InActive;
	}

	public void InitStart()
	{
		_navmeshAgent = GetComponent<NavMeshAgent>();
		Destination = AIUtility.InvalidLocation.ToVector3();
		State = ESplineNavMeshFollowerState.Active;
		if (_follow && autoStartPosition)
		{
			_result = spline.Project(GetTransform().position);
		}
	}

	protected override void LateRun()
	{
		base.LateRun();
	}

	protected override void PostBuild()
	{
		base.PostBuild();
		Evaluate(_result.percent, ref _result);
	}

	protected override void ApplyMotion()
	{
	}

	public void Follow()
	{
		switch (followMode)
		{
		case SplineFollower.FollowMode.Uniform:
		{
			double percent = result.percent;
			if (!_speedModifier.useClippedPercent)
			{
				UnclipPercent(ref percent);
			}
			float speed = _speedModifier.GetSpeed(Mathf.Abs(_followSpeed), percent);
			Destination = Move(Time.deltaTime * speed);
			break;
		}
		case SplineFollower.FollowMode.Time:
			if ((double)_followDuration == 0.0)
			{
				Destination = Move(0.0);
			}
			else
			{
				Destination = Move((double)Time.deltaTime / (double)_followDuration);
			}
			break;
		}
	}

	public void Restart(double startPosition = 0.0)
	{
		SetPercent(startPosition);
	}

	public override void SetPercent(double percent, bool checkTriggers = false, bool handleJunctions = false)
	{
		base.SetPercent(percent, checkTriggers, handleJunctions);
		lastClippedPercent = percent;
		if (handleJunctions)
		{
			InvokeNodes();
		}
	}

	public override void SetDistance(float distance, bool checkTriggers = false, bool handleJunctions = false)
	{
		base.SetDistance(distance, checkTriggers, handleJunctions);
		lastClippedPercent = ClipPercent(_result.percent);
		if (samplesAreLooped && clipFrom == clipTo && distance > 0f && lastClippedPercent == 0.0)
		{
			lastClippedPercent = 1.0;
		}
		if (handleJunctions)
		{
			InvokeNodes();
		}
	}

	public Vector3 Move(double percent)
	{
		if (percent == 0.0)
		{
			return AIUtility.InvalidLocation.ToVector3();
		}
		if (sampleCount <= 1)
		{
			return AIUtility.InvalidLocation.ToVector3();
		}
		Evaluate(_result.percent, ref _result);
		double num = _result.percent;
		if (wrapMode == SplineFollower.Wrap.Default && lastClippedPercent >= 1.0 && num == 0.0)
		{
			num = 1.0;
		}
		double num2 = num + ((_direction == Spline.Direction.Forward) ? percent : (0.0 - percent));
		bool flag = false;
		bool flag2 = false;
		lastClippedPercent = num2;
		if (_direction == Spline.Direction.Forward && num2 >= 1.0)
		{
			if (num < 1.0)
			{
				flag = true;
			}
			switch (wrapMode)
			{
			case SplineFollower.Wrap.Default:
				num2 = 1.0;
				break;
			case SplineFollower.Wrap.Loop:
				CheckTriggers(num, 1.0);
				CheckNodes(num, 1.0);
				while (num2 > 1.0)
				{
					num2--;
				}
				num = 0.0;
				break;
			case SplineFollower.Wrap.PingPong:
				num2 = DMath.Clamp01(1.0 - (num2 - 1.0));
				num = 1.0;
				direction = Spline.Direction.Backward;
				break;
			}
		}
		else if (_direction == Spline.Direction.Backward && num2 <= 0.0)
		{
			if (num > 0.0)
			{
				flag2 = true;
			}
			switch (wrapMode)
			{
			case SplineFollower.Wrap.Default:
				num2 = 0.0;
				break;
			case SplineFollower.Wrap.Loop:
				CheckTriggers(num, 0.0);
				CheckNodes(num, 0.0);
				for (; num2 < 0.0; num2++)
				{
				}
				num = 1.0;
				break;
			case SplineFollower.Wrap.PingPong:
				num2 = DMath.Clamp01(0.0 - num2);
				num = 0.0;
				direction = Spline.Direction.Forward;
				break;
			}
		}
		CheckTriggers(num, num2);
		CheckNodes(num, num2);
		Evaluate(num2, ref _result);
		GetPositionAndRotation(out var position, out var _);
		if (flag)
		{
			if (onEndReached != null)
			{
				onEndReached(num);
			}
			if (_unityOnEndReached != null)
			{
				_unityOnEndReached.Invoke((float)num);
			}
		}
		else if (flag2)
		{
			if (onBeginningReached != null)
			{
				onBeginningReached(num);
			}
			if (_unityOnBeginningReached != null)
			{
				_unityOnBeginningReached.Invoke((float)num);
			}
		}
		InvokeTriggers();
		InvokeNodes();
		return position;
	}

	protected void GetPositionAndRotation(out Vector3 position, out Quaternion rotation)
	{
		position = Vector3.zero;
		rotation = Quaternion.identity;
		if (sampleCount != 0)
		{
			ModifySample(ref _result, ref _finalResult);
			if (_dontLerpDirection)
			{
				double percent = UnclipPercent(_result.percent);
				spline.GetSamplingValues(percent, out var index, out var _);
				_finalResult.forward = spline.get_Item(index).forward;
				_finalResult.up = spline.get_Item(index).up;
			}
			navMeshMotion.targetUser = this;
			navMeshMotion.splineResult = _finalResult;
			if (applyDirectionRotation)
			{
				navMeshMotion.direction = _direction;
			}
			else
			{
				navMeshMotion.direction = Spline.Direction.Forward;
			}
			if (_physicsMode == PhysicsMode.Transform)
			{
				position = navMeshMotion.GetPosition(_navmeshAgent.transform.position);
				rotation = navMeshMotion.GetRotation(_navmeshAgent.transform.rotation);
			}
			else
			{
				Debug.LogError($"{_physicsMode}更新模式没有编写Case，检查一下");
			}
		}
	}

	public Vector3 Move(float distance)
	{
		bool flag = false;
		bool flag2 = false;
		float moved = 0f;
		double percent = _result.percent;
		double num = DoTravel(_result.percent, distance, out moved);
		if (percent != num)
		{
			CheckTriggers(percent, num);
			CheckNodes(percent, num);
		}
		if (direction == Spline.Direction.Forward)
		{
			if (num >= 1.0)
			{
				if (percent < 1.0)
				{
					flag = true;
				}
				switch (wrapMode)
				{
				case SplineFollower.Wrap.Loop:
					num = DoTravel(0.0, Mathf.Abs(distance - moved), out moved);
					CheckTriggers(0.0, num);
					CheckNodes(0.0, num);
					break;
				case SplineFollower.Wrap.PingPong:
					direction = Spline.Direction.Backward;
					num = DoTravel(1.0, distance - moved, out moved);
					CheckTriggers(1.0, num);
					CheckNodes(1.0, num);
					break;
				}
			}
		}
		else if (num <= 0.0)
		{
			if (percent > 0.0)
			{
				flag2 = true;
			}
			switch (wrapMode)
			{
			case SplineFollower.Wrap.Loop:
				num = DoTravel(1.0, distance - moved, out moved);
				CheckTriggers(1.0, num);
				CheckNodes(1.0, num);
				break;
			case SplineFollower.Wrap.PingPong:
				direction = Spline.Direction.Forward;
				num = DoTravel(0.0, Mathf.Abs(distance - moved), out moved);
				CheckTriggers(0.0, num);
				CheckNodes(0.0, num);
				break;
			}
		}
		Evaluate(num, ref _result);
		GetPositionAndRotation(out var position, out var _);
		if (flag)
		{
			if (onEndReached != null)
			{
				onEndReached(percent);
			}
			if (_unityOnEndReached != null)
			{
				_unityOnEndReached.Invoke((float)percent);
			}
		}
		else if (flag2)
		{
			if (onBeginningReached != null)
			{
				onBeginningReached(percent);
			}
			if (_unityOnBeginningReached != null)
			{
				_unityOnBeginningReached.Invoke((float)percent);
			}
		}
		InvokeTriggers();
		InvokeNodes();
		return position;
	}

	protected virtual double DoTravel(double start, float distance, out float moved)
	{
		moved = 0f;
		double num = 0.0;
		if (preserveUniformSpeedWithOffset && _motion.hasOffset)
		{
			return TravelWithOffset(start, distance, _direction, _motion.offset, out moved);
		}
		return Travel(start, distance, _direction, out moved);
	}
}
