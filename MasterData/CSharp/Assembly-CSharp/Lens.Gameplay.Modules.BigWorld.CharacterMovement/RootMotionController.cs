using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

[RequireComponent(typeof(Animator))]
public class RootMotionController : MonoBehaviour
{
	protected Animator _animator;

	protected Vector3 _rootMotionDeltaPosition;

	protected Quaternion _rootMotionDeltaRotation;

	protected float _rootMotionTime;

	public float offsetValue = 1f;

	private bool m_applyRootMotion;

	public bool selfApplyRootMotion;

	public virtual void FlushAccumulatedDeltas()
	{
		_rootMotionDeltaPosition = Vector3.zero;
		_rootMotionDeltaRotation = Quaternion.identity;
		_rootMotionTime = 0f;
	}

	public virtual Quaternion ConsumeRootMotionRotation()
	{
		Quaternion rootMotionDeltaRotation = _rootMotionDeltaRotation;
		_rootMotionDeltaRotation = Quaternion.identity;
		return rootMotionDeltaRotation;
	}

	public virtual Vector3 GetRootMotionVelocity(float deltaTime = 0f)
	{
		if (deltaTime < 0.01f)
		{
			deltaTime = Math.Max(_rootMotionTime, Time.deltaTime);
		}
		return _rootMotionDeltaPosition / deltaTime;
	}

	public virtual Vector3 ConsumeRootMotionVelocity(float deltaTime = 0f)
	{
		Vector3 rootMotionVelocity = GetRootMotionVelocity(deltaTime);
		_rootMotionDeltaPosition = Vector3.zero;
		_rootMotionTime = 0f;
		return rootMotionVelocity;
	}

	public virtual void Awake()
	{
		if (!TryGetComponent<Animator>(out _animator))
		{
			Debug.LogError("RootMotionController: There is no 'Animator' attached to the '" + name + "' game object.\nPlease attach a 'Animator' to the '" + name + "' game object");
		}
	}

	public virtual void Start()
	{
		_rootMotionDeltaPosition = Vector3.zero;
		_rootMotionDeltaRotation = Quaternion.identity;
		_rootMotionTime = 0f;
	}

	public virtual void OnAnimatorMove()
	{
		if (selfApplyRootMotion)
		{
			transform.position += _animator.deltaPosition * offsetValue;
			transform.rotation *= _animator.deltaRotation;
		}
		else if (m_applyRootMotion)
		{
			_rootMotionDeltaPosition += _animator.deltaPosition * offsetValue;
			_rootMotionDeltaRotation = _animator.deltaRotation * _rootMotionDeltaRotation;
			_rootMotionTime += Time.deltaTime;
		}
	}

	public void SetApplyRootMotion(bool apply)
	{
		m_applyRootMotion = apply;
	}
}
