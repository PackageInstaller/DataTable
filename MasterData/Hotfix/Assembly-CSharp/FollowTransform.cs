using System;
using System.Collections.Generic;
using UnityEngine;

public class FollowTransform : MonoBehaviour
{
	public static bool fixedUpdate;

	private Transform _self;

	private Transform _target;

	private Transform _targetRot;

	private float _posSmoothTime;

	private float _rotSmoothTime;

	private Vector3 _speedForPosition;

	private static List<FollowTransform> _defaultPool = new List<FollowTransform>();

	private static bool _outerUpdate;

	public static void Follow(Transform self, Transform target, float posSmooth = 0f, float rotSmooth = 0f, Transform rotTarget = null)
	{
		FollowTransform followTransform = Find(self);
		if (followTransform != null && (followTransform._self != self || followTransform._target != target || followTransform._posSmoothTime != posSmooth || followTransform._rotSmoothTime != rotSmooth || followTransform.enabled != (target != null) || followTransform._targetRot != rotTarget))
		{
			followTransform._self = self;
			followTransform._target = target;
			followTransform._posSmoothTime = posSmooth;
			followTransform._rotSmoothTime = rotSmooth;
			followTransform._targetRot = rotTarget;
			followTransform.enabled = target != null;
			followTransform.LateUpdate();
		}
	}

	private static FollowTransform Find(Transform self)
	{
		FollowTransform followTransform = self.GetComponent<FollowTransform>();
		if (followTransform == null)
		{
			followTransform = self.gameObject.AddComponent<FollowTransform>();
		}
		return followTransform;
	}

	public static Action<float> EnterOuterUpdate()
	{
		_outerUpdate = true;
		return OuterUpdateExec;
	}

	public static void ExitOuterUpdate()
	{
		_outerUpdate = false;
	}

	private void Awake()
	{
		_defaultPool.Add(this);
	}

	private void OnDesotry()
	{
		_defaultPool.Remove(this);
	}

	private void LateUpdate()
	{
		if (!_outerUpdate && !fixedUpdate)
		{
			Tick(Time.deltaTime);
		}
	}

	private void FixedUpdate()
	{
		if (!_outerUpdate && fixedUpdate)
		{
			Tick(Time.deltaTime);
		}
	}

	private static void OuterUpdateExec(float deltaTime)
	{
		for (int i = 0; i < _defaultPool.Count; i++)
		{
			_defaultPool.get_Item(i).Tick(deltaTime);
		}
	}

	private void Tick(float deltaTime)
	{
		if (_self != null && _target != null)
		{
			_self.position = ((_posSmoothTime > 0f) ? Vector3.SmoothDamp(_self.position, _target.position, ref _speedForPosition, _posSmoothTime) : _target.position);
			Transform transform = ((_targetRot != null) ? _targetRot : _target);
			_self.rotation = ((_rotSmoothTime > 0f) ? Quaternion.Slerp(_self.rotation, transform.rotation, _rotSmoothTime) : transform.rotation);
		}
	}
}
