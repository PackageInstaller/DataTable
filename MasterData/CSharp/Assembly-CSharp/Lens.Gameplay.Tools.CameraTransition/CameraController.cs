using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.Tools.CameraTransition;

[ExecuteAlways]
public class CameraController : MonoBehaviour
{
	public float cameraFOV;

	public Vector3 cameraPosition;

	public Quaternion cameraQua;

	public int controllerEnable;

	[SerializeField]
	private Camera m_camera;

	private bool isControl;

	public Camera camera
	{
		get
		{
			if (m_camera == null)
			{
				if (!Application.isPlaying)
				{
					m_camera = Camera.main;
					if (m_camera == null)
					{
						Debug.LogError("请在场景中添加主相机");
					}
				}
				else
				{
					m_camera = CameraManager.mainCamera;
					if (m_camera == null)
					{
						m_camera = Camera.main;
					}
				}
			}
			return m_camera;
		}
	}

	public void StarControl()
	{
		isControl = true;
		if (!Application.isPlaying)
		{
			if (camera != null)
			{
				CinemachineBrain component = camera.GetComponent<CinemachineBrain>();
				if (!component.IsNull())
				{
					component.enabled = false;
				}
			}
		}
		else if (camera != null && !CameraManager.GetTactics().IsNull())
		{
			CameraManager.GetMainCameraBrain().enabled = false;
		}
	}

	public void StopControl()
	{
		isControl = false;
		if (!Application.isPlaying)
		{
			if (camera != null)
			{
				CinemachineBrain component = camera.GetComponent<CinemachineBrain>();
				if (!component.IsNull())
				{
					component.enabled = true;
				}
			}
		}
		else if (camera != null && !CameraManager.GetTactics().IsNull())
		{
			CameraManager.GetMainCameraBrain().enabled = true;
		}
	}

	public void UpdateCamera()
	{
		if (controllerEnable == 1 && isControl && camera != null)
		{
			camera.fieldOfView = cameraFOV;
			transform.localPosition = cameraPosition;
			transform.localRotation = cameraQua;
			camera.transform.position = transform.position;
			camera.transform.rotation = transform.rotation;
		}
	}

	public void Update()
	{
		if (!Application.isPlaying)
		{
			UpdateCamera();
		}
	}

	private void LateUpdate()
	{
		UpdateCamera();
	}

	private void OnEnable()
	{
		StarControl();
	}

	private void OnDisable()
	{
		StopControl();
	}
}
