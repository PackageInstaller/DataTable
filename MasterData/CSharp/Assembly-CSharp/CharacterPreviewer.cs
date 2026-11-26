using System.Collections;
using Cinemachine;
using UnityEngine;

public class CharacterPreviewer : MonoBehaviour
{
	public static string CAMERA_PREFAB = "Assets/ResourcesAssets/Program/Camera/pre_previewVirtualCamera.prefab";

	public float moveRange = 1.5f;

	public float speed = 1f;

	public float cameraAxisSpeed = 500f;

	public float farClipPlane = 5000f;

	public Vector3 zoomRange = new Vector3(8f, 1.25f, 1f);

	private float normalFov = 60f;

	private Vector3 moveVector = Vector3.zero;

	private GameObject camera;

	private GameObject virtualCameraPrefab;

	private float normalZoomValue = 0.8f;

	private float normalZoomSpeed = 1f;

	private CinemachineVirtualCamera vc;

	private CinemachinePOV pov;

	private CinemachineFramingTransposer cft;

	private Transform target;

	private bool isFaceZooming;

	private float faceZoomValue;

	public float zoomAnimTime = 0.5f;

	private bool isFaceInAnim;

	private float m_curAnimTime;

	public float delayZoomTime = 0.12f;

	private float m_curDelayTime;

	private float maxZoomFov = 30f;

	private float minZoomFov = 20f;

	private void Awake()
	{
		if (target == null)
		{
			CreateTarget();
		}
		camera = Object.Instantiate(virtualCameraPrefab);
		vc = camera.GetComponent<CinemachineVirtualCamera>();
		vc.Follow = target;
		vc.LookAt = target;
		vc.m_Lens.FarClipPlane = farClipPlane;
		vc.m_Lens.FieldOfView = normalFov;
		pov = vc.GetCinemachineComponent<CinemachinePOV>();
		pov.m_VerticalAxis.m_MaxSpeed = cameraAxisSpeed;
		pov.m_HorizontalAxis.m_MaxSpeed = cameraAxisSpeed;
		cft = vc.GetCinemachineComponent<CinemachineFramingTransposer>();
		cft.m_CameraDistance = Mathf.Lerp(zoomRange.x, zoomRange.y, normalZoomValue);
	}

	protected void Update()
	{
		if (isFaceInAnim)
		{
			return;
		}
		if ((bool)pov)
		{
			bool mouseButton = Input.GetMouseButton(0);
			pov.m_VerticalAxis.m_MaxSpeed = (mouseButton ? cameraAxisSpeed : 0f);
			pov.m_HorizontalAxis.m_MaxSpeed = (mouseButton ? cameraAxisSpeed : 0f);
		}
		if ((bool)cft)
		{
			float axis = Input.GetAxis("Mouse ScrollWheel");
			if (axis != 0f)
			{
				if (!isFaceZooming)
				{
					normalZoomValue += normalZoomSpeed * axis;
					normalZoomValue = Mathf.Clamp(normalZoomValue, 0f, 1f);
					cft.m_CameraDistance = Mathf.Lerp(zoomRange.x, zoomRange.y, normalZoomValue);
				}
				else
				{
					faceZoomValue += normalZoomSpeed * axis * 0.5f;
					faceZoomValue = Mathf.Clamp(faceZoomValue, 0f, 1f);
					cft.m_CameraDistance = Mathf.Lerp(zoomRange.y, zoomRange.z, faceZoomValue);
					vc.m_Lens.FieldOfView = Mathf.Lerp(maxZoomFov, minZoomFov, faceZoomValue);
				}
			}
			if (cft.m_CameraDistance == zoomRange.y && axis > 0f)
			{
				m_curDelayTime += Time.deltaTime;
				if (m_curDelayTime >= delayZoomTime)
				{
					StartCoroutine("ZoomInWithTarget");
					m_curDelayTime = 0f;
				}
			}
			if (cft.m_CameraDistance == zoomRange.y && axis < 0f)
			{
				m_curDelayTime += Time.deltaTime;
				if (m_curDelayTime >= delayZoomTime)
				{
					StartCoroutine("ZoomOutWithTarget");
					m_curDelayTime = 0f;
				}
			}
		}
		CameraOffset();
	}

	private void CreateTarget()
	{
		target = new GameObject("Camera Target").transform;
		target.transform.position = transform.position;
		target.SetParent(transform);
	}

	private void CameraOffset()
	{
		if (Input.GetKey(KeyCode.W))
		{
			moveVector += Vector3.up * 1f * Time.deltaTime;
		}
		else if (Input.GetKey(KeyCode.S))
		{
			moveVector += Vector3.down * 1f * Time.deltaTime;
		}
		else if (Input.GetKey(KeyCode.A))
		{
			moveVector += -camera.transform.right * 1f * Time.deltaTime;
		}
		else if (Input.GetKey(KeyCode.D))
		{
			moveVector += camera.transform.right * 1f * Time.deltaTime;
		}
		moveVector = Vector3.ClampMagnitude(moveVector, moveRange);
		target.position = transform.position + moveVector;
	}

	private IEnumerator ZoomInWithTarget()
	{
		isFaceInAnim = true;
		float time = 0f;
		while (time < zoomAnimTime)
		{
			time += Time.deltaTime;
			vc.m_Lens.FieldOfView = Mathf.Lerp(normalFov, maxZoomFov, time / zoomAnimTime);
			yield return 0;
		}
		isFaceInAnim = false;
		isFaceZooming = true;
	}

	private IEnumerator ZoomOutWithTarget()
	{
		isFaceInAnim = true;
		float time = 0f;
		while (time < zoomAnimTime)
		{
			time += Time.deltaTime;
			vc.m_Lens.FieldOfView = Mathf.Lerp(maxZoomFov, normalFov, time / zoomAnimTime);
			yield return 0;
		}
		isFaceInAnim = false;
		isFaceZooming = false;
	}
}
