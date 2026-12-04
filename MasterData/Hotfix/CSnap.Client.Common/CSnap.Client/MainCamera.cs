using Cinemachine;
using UnityEngine;

namespace CSnap.Client;

public class MainCamera : MonoBehaviour
{
	private Camera _uiCamera;

	public GameObject crosshairPostProcessing;

	private const float _lobbyNearClip = 0.3f;

	private const float _lobbyFarClip = 30f;

	public CinemachineBrain cineBrain;

	public static MainCamera inst { get; private set; }

	public Camera camera { get; private set; }

	public new Transform transform { get; private set; }

	public Camera UICamera
	{
		get
		{
			return _uiCamera;
		}
		set
		{
			_uiCamera = value;
		}
	}

	private void Awake()
	{
		inst = this;
		transform = base.transform;
		camera = gameObject.GetComponent<Camera>();
		camera.tag = "MainCamera";
		cineBrain = gameObject.GetComponent<CinemachineBrain>();
	}

	public void Show()
	{
		camera.cullingMask = -3145761;
	}

	public void Hide()
	{
		camera.cullingMask = 0;
	}

	public void SetCullingMaskLoading()
	{
		camera.cullingMask = 0;
		if (!(_uiCamera == null))
		{
			_uiCamera.cullingMask = 2097152;
		}
	}

	public void SetCullingMaskAddUI()
	{
		camera.cullingMask |= 0x20;
	}

	public void SetCullingMaskExceptUI()
	{
		camera.cullingMask = -33;
	}

	public void SetCullingMaskEverything()
	{
		camera.cullingMask = -3145761;
		if (!(_uiCamera == null))
		{
			_uiCamera.cullingMask = 2097184;
		}
	}

	public void SetLobbyNearClip()
	{
		camera.nearClipPlane = 0.3f;
		camera.farClipPlane = 30f;
	}

	public void SetCinemachine()
	{
		cineBrain.m_UpdateMethod = CinemachineBrain.UpdateMethod.LateUpdate;
	}
}
