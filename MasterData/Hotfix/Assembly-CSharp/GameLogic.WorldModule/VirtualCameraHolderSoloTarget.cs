using Cinemachine;
using UnityEngine;

namespace GameLogic.WorldModule;

public class VirtualCameraHolderSoloTarget : VirtualCameraHolder
{
	public AnimationCurve curve;

	private float _minDis;

	private float _maxDis;

	private CapsuleCollider _followCollider;

	private CapsuleCollider _lookAtCollider;

	public override void Tick(float deltaTime)
	{
		base.Tick(deltaTime);
		SetFollow();
		SetLookAt();
		if (curve == null || !(_vcam.Follow != null) || !(_vcam.LookAt != null))
		{
			return;
		}
		if (_followCollider == null && _followCC != null && _lookAtCC != null)
		{
			_followCollider = _followCC.GetComponent<CapsuleCollider>();
			_lookAtCollider = _lookAtCC.GetComponent<CapsuleCollider>();
		}
		float num = Vector3.Distance(_vcam.LookAt.position, _vcam.Follow.position);
		num -= _followCombaterRadius + _lookAtCombaterRadius;
		if (_followCollider != null && _lookAtCollider != null)
		{
			_followCollider.isTrigger = num >= 0f;
			_lookAtCollider.isTrigger = num >= 0f;
		}
		if (num < 0f)
		{
			_vcam.LookAt = null;
		}
		if (_minDis == 0f)
		{
			Keyframe[] keys = curve.keys;
			if (keys.Length >= 2)
			{
				_minDis = keys[0].time;
				_maxDis = keys[keys.Length - 1].time;
			}
		}
		if (_minDis > 0f && _maxDis > 0f)
		{
			num = Mathf.Clamp(num, _minDis, _maxDis);
			float screenY = curve.Evaluate(num);
			CinemachineFramingTransposer cinemachineComponent = _vcam.GetCinemachineComponent<CinemachineFramingTransposer>();
			if (cinemachineComponent != null)
			{
				cinemachineComponent.m_ScreenY = screenY;
			}
		}
	}
}
