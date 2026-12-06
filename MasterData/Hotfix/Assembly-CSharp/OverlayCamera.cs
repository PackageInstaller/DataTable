using Framework.Helper;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class OverlayCamera : MonoBehaviour
{
	public OverlayCameraType type;

	private Camera _camera;

	public Camera Camera => _camera;

	private void Awake()
	{
		_camera = GetComponent<Camera>();
		if (!(_camera == null))
		{
			_camera.GetUniversalAdditionalCameraData().renderType = CameraRenderType.Overlay;
			Singleton<OverlayCameraManager>.Get().AddOverlayCamera(this);
		}
	}

	private void OnDestroy()
	{
		Singleton<OverlayCameraManager>.Get()?.RemoveOverlayCamera(this);
	}
}
