using UnityEngine;

namespace CSnap.Client.Extension.V2;

[DisallowMultipleComponent]
[AddComponentMenu("VFX/Extensions/VFXBulletEndPosUpdateExtension")]
public class VFXBulletEndPosUpdateExtension : VFXExtensionBase, IVFXExtensionUpdate
{
	private Vector3 _endPosition = Vector3.zero;

	private Vector3 _startPosition = Vector3.zero;

	private float _totalLerpTime;

	private float _totalLerpTimeHandle;

	private bool _isOnUpdate;

	private Transform _cachedTransform;

	public void SetUpdate(bool state)
	{
		if (_isOnUpdate != state)
		{
			_isOnUpdate = state;
		}
	}

	public void SetEndUpdatePosition(Vector3 startPosition, Vector3 endPosition, float lerpTime)
	{
		if (!float.IsNaN(endPosition.x) && !float.IsNaN(endPosition.y) && !float.IsNaN(endPosition.z) && !float.IsNaN(startPosition.x) && !float.IsNaN(startPosition.y) && !float.IsNaN(startPosition.z))
		{
			_endPosition = endPosition;
			_totalLerpTime = lerpTime;
			_totalLerpTimeHandle = 0f;
			_startPosition = startPosition;
			_cachedTransform = transform;
			_isOnUpdate = true;
		}
	}

	public override void OnDispose()
	{
		_isOnUpdate = false;
	}

	public void OnUpdate(float delta)
	{
		if (_isOnUpdate)
		{
			_totalLerpTimeHandle += delta;
			float t = _totalLerpTimeHandle / _totalLerpTime;
			Vector3 position = Vector3.Lerp(_startPosition, _endPosition, t);
			_cachedTransform.position = position;
		}
	}
}
