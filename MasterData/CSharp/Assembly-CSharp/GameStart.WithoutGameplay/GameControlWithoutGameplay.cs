using System;
using System.Collections.Generic;
using Lens.Framework.UI;
using Lens.Gameplay.Story;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace GameStart.WithoutGameplay;

public class GameControlWithoutGameplay : MonoBehaviour
{
	[SerializeField]
	private Camera m_Camera;

	public float moveSpeedFactor = 1f;

	public float rotateSpeedFactor = 1f;

	public float shiftSpeedUpFactor = 3f;

	public float cameraDistance = 2f;

	public Vector3 cameraLookAtOffset = new Vector3(0f, 1.5f, 0f);

	private float m_CameraYaw;

	private float m_CameraPitch;

	private bool m_StartUpdate;

	public Canvas canvas;

	private bool isMobile;

	[NonSerialized]
	public bool EnableSecondTouch;

	public LJoystick joystick;

	public LButton dash;

	public LButton up;

	public LButton down;

	private bool m_IsDashing;

	private bool m_IsUp;

	private bool m_IsDown;

	private List<RectTransform> m_UIRectTrans;

	public void SetCamera(Camera camera)
	{
		if ((bool)camera)
		{
			m_Camera = camera;
			m_StartUpdate = true;
		}
	}

	private void Awake()
	{
		DisableMagicaCloth();
		InitInput();
	}

	private void DisableMagicaCloth()
	{
		MagicaBoneCloth[] componentsInChildren = transform.GetComponentsInChildren<MagicaBoneCloth>(includeInactive: true);
		foreach (MagicaBoneCloth obj in componentsInChildren)
		{
			if (StoryManager.IsEditingMode)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			else
			{
				UnityEngine.Object.Destroy(obj);
			}
		}
		MagicaBoneSpring[] componentsInChildren2 = transform.GetComponentsInChildren<MagicaBoneSpring>(includeInactive: true);
		foreach (MagicaBoneSpring obj2 in componentsInChildren2)
		{
			if (StoryManager.IsEditingMode)
			{
				UnityEngine.Object.DestroyImmediate(obj2);
			}
			else
			{
				UnityEngine.Object.Destroy(obj2);
			}
		}
	}

	private void Update()
	{
		if (m_StartUpdate)
		{
			UpdateMove();
			if (isMobile)
			{
				UpdateCameraInputMobile();
			}
			else
			{
				UpdateCameraInputPC();
			}
		}
	}

	private void LateUpdate()
	{
		if (m_StartUpdate)
		{
			UpdateCameraPos();
		}
	}

	private Vector3 GetDirectionPC()
	{
		Vector3 zero = Vector3.zero;
		if (Input.GetKey(KeyCode.W))
		{
			zero += Vector3.forward;
		}
		if (Input.GetKey(KeyCode.S))
		{
			zero += Vector3.back;
		}
		if (Input.GetKey(KeyCode.A))
		{
			zero += Vector3.left;
		}
		if (Input.GetKey(KeyCode.D))
		{
			zero += Vector3.right;
		}
		if (Input.GetKey(KeyCode.Q))
		{
			zero += Vector3.down;
		}
		if (Input.GetKey(KeyCode.E))
		{
			zero += Vector3.up;
		}
		return zero;
	}

	private bool GetDashingPC()
	{
		return Input.GetKey(KeyCode.LeftShift);
	}

	private void UpdateMove()
	{
		Vector3 zero = Vector3.zero;
		zero = ((!isMobile) ? GetDirectionPC() : GetDirectionMobile());
		if (Mathf.Approximately(zero.sqrMagnitude, 0f))
		{
			return;
		}
		zero.Normalize();
		zero = Quaternion.Euler(m_CameraPitch, m_CameraYaw, 0f) * zero;
		Vector2 vector = zero;
		vector.y = 0f;
		if (isMobile)
		{
			if (GetDashingMobile())
			{
				zero *= shiftSpeedUpFactor;
			}
		}
		else if (GetDashingPC())
		{
			zero *= shiftSpeedUpFactor;
		}
		transform.position += zero * (Time.deltaTime * moveSpeedFactor);
		transform.rotation = Quaternion.Euler(0f, m_CameraYaw, 0f);
	}

	private void UpdateCameraInputPC()
	{
		if (Input.GetKey(KeyCode.Mouse0) || Input.GetKey(KeyCode.Mouse1))
		{
			m_CameraYaw += Input.GetAxis("Mouse X") * rotateSpeedFactor;
			m_CameraPitch -= Input.GetAxis("Mouse Y") * rotateSpeedFactor;
			if (m_CameraYaw > 180f)
			{
				m_CameraYaw -= 360f;
			}
			if (m_CameraYaw < -180f)
			{
				m_CameraYaw += 360f;
			}
			m_CameraPitch = Mathf.Clamp(m_CameraPitch, -89.9f, 89.9f);
		}
	}

	private void UpdateCameraPos()
	{
		Vector3 vector = transform.position + cameraLookAtOffset;
		m_Camera.transform.position = vector - Quaternion.Euler(m_CameraPitch, m_CameraYaw, 0f) * Vector3.forward * cameraDistance;
		m_Camera.transform.LookAt(vector);
	}

	private void InitInput()
	{
		isMobile = Application.isMobilePlatform;
		canvas.gameObject.SetActive(isMobile);
		dash.onDown.AddListener(OnDashDown);
		dash.onUp.AddListener(OnDashUp);
		up.onDown.AddListener(OnUpDown);
		up.onUp.AddListener(OnUpUp);
		down.onDown.AddListener(OnDownDown);
		down.onUp.AddListener(OnDownUp);
		m_UIRectTrans = new List<RectTransform>
		{
			joystick.GetComponent<RectTransform>(),
			dash.GetComponent<RectTransform>(),
			up.GetComponent<RectTransform>(),
			down.GetComponent<RectTransform>()
		};
	}

	private void OnDashDown()
	{
		m_IsDashing = true;
	}

	private void OnDashUp()
	{
		m_IsDashing = false;
	}

	private void OnUpUp()
	{
		m_IsUp = false;
	}

	private void OnUpDown()
	{
		m_IsUp = true;
	}

	private void OnDownUp()
	{
		m_IsDown = false;
	}

	private void OnDownDown()
	{
		m_IsDown = true;
	}

	private Vector3 GetDirectionMobile()
	{
		Vector3 zero = Vector3.zero;
		zero.x += joystick.Direction.x;
		zero.z += joystick.Direction.y;
		if (m_IsUp)
		{
			zero += Vector3.up;
		}
		if (m_IsDown)
		{
			zero += Vector3.down;
		}
		return zero;
	}

	private bool GetDashingMobile()
	{
		return m_IsDashing;
	}

	private void UpdateCameraInputMobile()
	{
		if (!isMobile || Input.touchCount == 0)
		{
			return;
		}
		Touch touch = Input.GetTouch(0);
		if (IsTouchOnUI(touch.position))
		{
			if (!EnableSecondTouch || Input.touchCount <= 1)
			{
				return;
			}
			touch = Input.GetTouch(1);
			if (IsTouchOnUI(touch.position))
			{
				return;
			}
		}
		m_CameraYaw += touch.deltaPosition.x * rotateSpeedFactor * Time.deltaTime;
		m_CameraPitch -= touch.deltaPosition.y * rotateSpeedFactor * Time.deltaTime;
		if (m_CameraYaw > 180f)
		{
			m_CameraYaw -= 360f;
		}
		if (m_CameraYaw < -180f)
		{
			m_CameraYaw += 360f;
		}
		m_CameraPitch = Mathf.Clamp(m_CameraPitch, -89.9f, 89.9f);
	}

	private bool IsTouchOnUI(Vector2 touchPosition)
	{
		for (int i = 0; i < m_UIRectTrans.Count; i++)
		{
			if (RectTransformUtility.RectangleContainsScreenPoint(m_UIRectTrans.get_Item(i), touchPosition, null))
			{
				return true;
			}
		}
		return false;
	}
}
