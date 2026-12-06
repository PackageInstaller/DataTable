using UnityEngine;

public class KeepCameraHorizontalFov : MonoBehaviour
{
	private Camera _cam;

	private float _modifiedFov = -1f;

	private void Awake()
	{
	}

	private void Start()
	{
		_cam = GetComponent<Camera>();
	}

	private void LateUpdate()
	{
		if (!(_cam == null) && _modifiedFov != _cam.fieldOfView)
		{
			float num = Camera.HorizontalToVerticalFieldOfView(Camera.VerticalToHorizontalFieldOfView(_cam.fieldOfView, GUIRoot.BASE_PIXEL_X / GUIRoot.BASE_PIXEL_Y_MAX), _cam.aspect);
			_cam.fieldOfView = num;
			_modifiedFov = num;
		}
	}
}
