using System.Collections.Generic;
using Cinemachine;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Tools;
using Lens.Gameplay.World.Tools;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.Home;

[ExecuteInEditMode]
public class HomeBlockArea : MonoBehaviour
{
	public Transform editArea;

	public Transform cropArea;

	public Transform virtualCamera;

	private Transform virtualPoint;

	public RectTransform homeGridShowRoot;

	public RectTransform editRoot;

	public RectTransform curItemRoot;

	public RectTransform areaLight;

	public float moveSpeed = 20f;

	private CinemachineVirtualCamera m_virtualCamera;

	private Vector3 m_souPos;

	private float m_souDis;

	private Transform m_virtualPoint;

	public static LJoystick joystick;

	private HomeBlockEditMapData mapData = new HomeBlockEditMapData();

	private static EventSystem uiEventSystem;

	public float distanceMin = 3f;

	public float distanceMax = 50f;

	private CinemachineFramingTransposer camerabody;

	[SerializeField]
	private bool m_canControlAxis = true;

	private Ray lookRay;

	private Vector2 m_dir = Vector2.zero;

	public bool canControl
	{
		get
		{
			return m_canControlAxis;
		}
		set
		{
			m_canControlAxis = value;
		}
	}

	private void Awake()
	{
		if (Application.isPlaying)
		{
			m_virtualPoint = transform.Find("virtualPoint");
			m_virtualPoint = (m_virtualPoint ? m_virtualPoint : new GameObject("virtualPoint").transform);
			m_virtualPoint.SetParent(transform);
			virtualCamera.localPosition = Vector3.zero;
			Vector3 localPosition = virtualCamera.localPosition;
			localPosition.y = editArea.localPosition.y + 8f;
			m_virtualPoint.localPosition = localPosition;
			m_virtualCamera = virtualCamera.GetComponent<CinemachineVirtualCamera>();
			m_virtualCamera.LookAt = m_virtualPoint;
			m_virtualCamera.Follow = m_virtualPoint;
			CinemachinePOV cinemachineComponent = m_virtualCamera.GetCinemachineComponent<CinemachinePOV>();
			cinemachineComponent.m_HorizontalAxis.m_InputAxisName = string.Empty;
			cinemachineComponent.m_VerticalAxis.m_InputAxisName = string.Empty;
			m_souDis = Vector3.Distance(virtualCamera.localPosition, m_virtualPoint.localPosition);
			camerabody = m_virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
			camerabody.m_CameraDistance = m_souDis;
			homeGridShowRoot.GetComponent<Canvas>().worldCamera = Camera.main;
		}
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
		if (!Application.isPlaying)
		{
			editArea = transform.ForceFind("editArea");
			virtualCamera = transform.ForceFind("virtualCamera");
			virtualCamera.PickComponent<CinemachineVirtualCamera>();
		}
	}

	public void On_DragHandle(Gesture gesture)
	{
		if (!m_canControlAxis)
		{
			return;
		}
		if ((bool)gesture.GetCurrentFirstPickedUIElement())
		{
			m_dir = Vector2.zero;
			On_DragEndHandle(gesture);
			return;
		}
		Vector2 deltaPosition = gesture.deltaPosition;
		float num = deltaPosition.x * 100f / (float)Screen.width * camerabody.m_CameraDistance;
		float num2 = deltaPosition.y * 100f / (float)Screen.height * camerabody.m_CameraDistance;
		if ((double)Mathf.Abs(num) <= 0.05)
		{
			num = 0f;
		}
		if ((double)Mathf.Abs(num2) <= 0.05)
		{
			num2 = 0f;
		}
		m_dir = -new Vector2(num, num2).normalized;
		alignViewPoint();
		m_dir = Vector2.zero;
	}

	public void On_DragEndHandle(Gesture gesture)
	{
	}

	private void Update()
	{
		if (Input.GetKey(KeyCode.W))
		{
			m_dir.y = 1f;
		}
		else if (Input.GetKey(KeyCode.S))
		{
			m_dir.y = -1f;
		}
		else
		{
			m_dir.y = 0f;
		}
		if (Input.GetKey(KeyCode.A))
		{
			m_dir.x = -1f;
		}
		else if (Input.GetKey(KeyCode.D))
		{
			m_dir.x = 1f;
		}
		else
		{
			m_dir.x = 0f;
		}
		if (Input.mouseScrollDelta.y != 0f)
		{
			PinchHandle(Input.mouseScrollDelta.y);
		}
	}

	private void alignViewPoint()
	{
		Vector2 vector = m_dir * Time.deltaTime * moveSpeed;
		Vector3 right = virtualCamera.right;
		right.y = 0f;
		right = right.normalized;
		right *= vector.x;
		Vector3 forward = virtualCamera.forward;
		forward.y = 0f;
		forward = forward.normalized;
		forward *= vector.y;
		Vector3 localPosition = m_virtualPoint.localPosition;
		localPosition += right + forward;
		m_virtualPoint.localPosition = localPosition;
	}

	public void On_PinchHandle(Gesture gesture)
	{
		if (!gesture.IsOverUIElement())
		{
			PinchHandle(gesture.deltaPinch);
		}
	}

	private void PinchHandle(float deltaPinch)
	{
		if (m_canControlAxis && deltaPinch != 0f && !(Input.mousePosition.x > (float)Screen.width) && !(Input.mousePosition.y > (float)Screen.height) && !(Input.mousePosition.y <= 0f) && !(Input.mousePosition.x <= 0f) && !IsScreenPositionOverUI(new Vector2(Input.mousePosition.x, Input.mousePosition.y)))
		{
			CinemachineFramingTransposer cinemachineComponent = m_virtualCamera.GetCinemachineComponent<CinemachineFramingTransposer>();
			float value = cinemachineComponent.m_CameraDistance - deltaPinch;
			cinemachineComponent.m_CameraDistance = Mathf.Clamp(value, distanceMin, distanceMax);
		}
	}

	private static bool IsScreenPositionOverUI(Vector2 position)
	{
		uiEventSystem = EventSystem.current;
		if (uiEventSystem != null)
		{
			PointerEventData pointerEventData = new PointerEventData(uiEventSystem);
			pointerEventData.position = position;
			List<RaycastResult> list = new List<RaycastResult>();
			uiEventSystem.RaycastAll(pointerEventData, list);
			if (list.Count > 0)
			{
				return true;
			}
			return false;
		}
		return false;
	}

	public void SetHomeGridShow(bool isShow)
	{
		homeGridShowRoot.gameObject.ActiveTrans(isShow);
	}

	public void AreaTranslate(bool isActive)
	{
		homeGridShowRoot.gameObject.ActiveTrans(isActive);
		if (isActive)
		{
			m_canControlAxis = true;
			ScreenTouch.On_Drag -= On_DragHandle;
			ScreenTouch.On_Drag += On_DragHandle;
			ScreenTouch.On_DragEnd -= On_DragEndHandle;
			ScreenTouch.On_DragEnd += On_DragEndHandle;
			ScreenTouch.On_Pinch -= On_PinchHandle;
			ScreenTouch.On_Pinch += On_PinchHandle;
		}
		else
		{
			m_canControlAxis = false;
			ScreenTouch.On_Drag -= On_DragHandle;
			ScreenTouch.On_DragEnd -= On_DragEndHandle;
			ScreenTouch.On_Pinch -= On_PinchHandle;
		}
		virtualCamera.gameObject.ActiveTrans(isActive);
	}

	public void Reset()
	{
		m_virtualPoint.localPosition = m_souPos;
	}

	public void SetMap(Vector3 pos, Vector3 rot, int width, int height, List<int> mapIdList)
	{
		mapData.pos = pos;
		mapData.width = width;
		mapData.height = height;
		mapData.rot = rot;
		mapData.mapIdList = mapIdList;
		SetEditArea();
		m_souPos = new Vector3(width / 2, 0f, height / 2);
		Reset();
	}

	public void SetEditArea()
	{
		transform.localPosition = mapData.pos;
		transform.localEulerAngles = mapData.rot;
		homeGridShowRoot.sizeDelta = new Vector2(mapData.width, mapData.height);
	}

	public bool GetGameObjectWithRay(Ray ray, int mask, out GameObject obj)
	{
		lookRay = ray;
		if (Physics.Raycast(ray, out var hitInfo, 100f, mask))
		{
			obj = hitInfo.collider.gameObject;
			return true;
		}
		obj = null;
		return false;
	}

	public void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawRay(lookRay);
		Gizmos.DrawLine(lookRay.origin, lookRay.GetPoint(100f));
	}

	public void OnDestroy()
	{
		ScreenTouch.On_Drag -= On_DragHandle;
		ScreenTouch.On_DragEnd -= On_DragEndHandle;
		ScreenTouch.On_Pinch -= On_PinchHandle;
	}
}
