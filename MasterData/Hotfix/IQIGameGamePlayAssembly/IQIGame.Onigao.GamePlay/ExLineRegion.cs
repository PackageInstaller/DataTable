using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

[ExecuteAlways]
public class ExLineRegion : ExLineRegionBase
{
	[SerializeField]
	private Transform _bodyTransform;

	[SerializeField]
	private Transform _headTransform;

	private void Update()
	{
		if (!(_bodyTransform == null))
		{
			_bodyTransform.localEulerAngles = new Vector3(_bodyTransform.eulerAngles.x, Angle, _bodyTransform.eulerAngles.z);
			_bodyTransform.localScale = new Vector3(Width, _bodyTransform.localScale.y, Mathf.Max(Length - (float)(_headTransform ? 2 : 0), 0f));
			if ((bool)_headTransform)
			{
				_headTransform.localScale = new Vector3(Width, _headTransform.localScale.y, Mathf.Min(Length / 2f, 1f));
				_headTransform.position = _bodyTransform.position + _bodyTransform.forward * _bodyTransform.localScale.z;
				_headTransform.eulerAngles = _bodyTransform.eulerAngles;
			}
		}
	}
}
