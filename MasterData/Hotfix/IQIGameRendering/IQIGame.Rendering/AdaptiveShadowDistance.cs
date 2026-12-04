using UnityEngine;

namespace IQIGame.Rendering;

public sealed class AdaptiveShadowDistance
{
	private const float ShadowDistanceChangeThreshold = 0.01f;

	private Camera _camera;

	private float _maxDetectDistance = 12f;

	private float _minDetectDistance = 1.5f;

	private float _maxShadowDistance = 10f;

	private float _minShadowDistance = 2.5f;

	private float _currentShadowDistance;

	private bool _hasAppliedShadowDistance;

	public void SetSetting(LODSetting setting)
	{
		if (!(setting == null))
		{
			_maxDetectDistance = Mathf.Max(0f, setting.AdaptiveShadowMaxDetectDistance);
			_minDetectDistance = Mathf.Clamp(setting.AdaptiveShadowMinDetectDistance, 0f, _maxDetectDistance);
			_maxShadowDistance = Mathf.Max(0f, setting.AdaptiveShadowMaxDistance);
			_minShadowDistance = Mathf.Clamp(setting.AdaptiveShadowMinDistance, 0f, _maxShadowDistance);
			_hasAppliedShadowDistance = false;
		}
	}

	public bool TryEvaluate(Vector3 worldCenter, out float shadowDistance)
	{
		shadowDistance = 0f;
		Camera camera = GetCamera();
		if (camera == null)
		{
			return false;
		}
		float distance = Vector3.Distance(camera.transform.position, worldCenter);
		float num = EvaluateShadowDistance(distance);
		if (_hasAppliedShadowDistance && Mathf.Abs(_currentShadowDistance - num) <= 0.01f)
		{
			return false;
		}
		_currentShadowDistance = num;
		_hasAppliedShadowDistance = true;
		shadowDistance = num;
		return true;
	}

	private float EvaluateShadowDistance(float distance)
	{
		if (distance <= _minDetectDistance)
		{
			return _minShadowDistance;
		}
		if (distance >= _maxDetectDistance)
		{
			return _maxShadowDistance;
		}
		float num = _maxDetectDistance - _minDetectDistance;
		if (num <= Mathf.Epsilon)
		{
			return _minShadowDistance;
		}
		float t = (distance - _minDetectDistance) / num;
		return Mathf.Lerp(_minShadowDistance, _maxShadowDistance, t);
	}

	private Camera GetCamera()
	{
		if (_camera == null || !_camera.isActiveAndEnabled)
		{
			_camera = Camera.main;
		}
		return _camera;
	}
}
