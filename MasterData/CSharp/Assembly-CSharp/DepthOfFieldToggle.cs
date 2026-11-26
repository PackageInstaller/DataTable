using UnityEngine;
using UnityEngine.Rendering.Azur;

public class DepthOfFieldToggle : MonoBehaviour
{
	public VolumeProfile depthOfFieldAssets;

	private GameObject _depthOfFieldGameObject;

	private void OnEnable()
	{
		if (!_depthOfFieldGameObject)
		{
			_depthOfFieldGameObject = new GameObject("DepthOfField", typeof(Volume));
			Volume component = _depthOfFieldGameObject.GetComponent<Volume>();
			component.profile = depthOfFieldAssets;
			component.priority = 120f;
		}
		_depthOfFieldGameObject.SetActive(value: true);
	}

	private void OnDisable()
	{
		if (_depthOfFieldGameObject != null)
		{
			_depthOfFieldGameObject.SetActive(value: false);
		}
	}

	private void OnDestroy()
	{
		if ((bool)_depthOfFieldGameObject)
		{
			Object.Destroy(_depthOfFieldGameObject);
		}
	}
}
