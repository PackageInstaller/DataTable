using GameLogic.Helper;
using UnityEngine;

[ExecuteInEditMode]
public class NailItLightHeightUnderCamera : MonoBehaviour
{
	private Vector3 _oriPosition = Vector3.zero;

	private Quaternion _oriRotation = Quaternion.identity;

	private bool _inited;

	private Transform _lastTrans;

	private void LateUpdate()
	{
		if (!_inited)
		{
			init();
		}
		else
		{
			nail();
		}
	}

	private void nail()
	{
		if (!transform.position.y.AlmostSame(_oriPosition.y))
		{
			transform.position = new Vector3(transform.position.x, _oriPosition.y, transform.position.z);
		}
		if (transform.rotation != _oriRotation)
		{
			transform.rotation = _oriRotation;
		}
	}

	private void init()
	{
		if (transform.parent != null && transform.parent.parent != null && _lastTrans != transform.parent.parent)
		{
			_lastTrans = transform.parent.parent;
			if (transform.parent.parent.GetComponents<SmoothTransform>() != null)
			{
				_oriPosition = transform.position;
				_oriRotation = transform.rotation;
				_inited = true;
			}
		}
	}
}
