using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharacterClayUnitySceneUIController : UIControllerBase
{
	private float m_rotateSpeed = 1f;

	[SerializeField]
	private float m_zoomSpeed = 10f;

	[SerializeField]
	[Range(1f, 10f)]
	private float m_moveSpeedFactor = 1f;

	private float m_maxZoomFactor = 1.2f;

	private float m_minZoomFactor = 0.8f;

	private float m_preDistance;

	private float m_currDistance;

	private Vector3 m_mousePos;

	private Vector3 m_currentPos;

	private bool m_isMouseDown;

	private bool m_isDragging;

	private bool m_isZooming;

	private bool m_isDoubleFinger;

	private float m_initScale;

	private float m_currentScale;

	private float m_targetScale;

	private float m_maxScale;

	private float m_minScale;

	private bool m_isSlowingDown;

	private bool m_isReset;

	private bool m_isCameraRotate;

	private const float ResetTimeInterval = 1f;

	private float m_resetTimer;

	private Vector3 m_currRotation;

	[Header("黏土预制件")]
	[AutoBind("./3DRoot/CharacterClay", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_clayTransform;

	[AutoBind("./3DRoot", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_3dRoot;

	[Header("场景相机")]
	[AutoBind("./SceneCamera", AutoBindAttribute.InitState.NotInit, false)]
	public Camera m_sceneCamera;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
	}

	public void UpdateView(int _1)
	{
		string uLRClayAsset = ConfigDataLoader.Instance.GetConfigDataULRBoxOtherInfo(_1).ULRClayAsset;
		if (uLRClayAsset != null)
		{
			GameObject asset = AssetUtility.GetAsset<GameObject>(uLRClayAsset);
			asset.transform.SetParent(m_3dRoot);
			m_clayTransform = asset.transform;
		}
	}

	public void Tick()
	{
		TickInput();
		TickRotation();
	}

	public void ResetRotation()
	{
		ResetState();
		if (!m_isReset)
		{
			m_resetTimer = 0f;
			m_isReset = true;
		}
	}

	public void RotateCamera()
	{
		m_isCameraRotate = !m_isCameraRotate;
		float z = (m_isCameraRotate ? (-90f) : 0f);
		m_sceneCamera.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, z));
	}

	private void Init()
	{
		m_initScale = (m_currentScale = 1f);
		m_maxScale = m_currentScale * m_maxZoomFactor;
		m_minScale = m_currentScale * m_minZoomFactor;
	}

	private void TickInput()
	{
		TickFingerInput();
	}

	private void TickMouseInput()
	{
		if (Input.GetMouseButtonDown(0))
		{
			m_mousePos = Input.mousePosition;
			m_isMouseDown = true;
		}
		if (Input.GetMouseButtonUp(0))
		{
			if (m_isDragging)
			{
				m_isDragging = false;
				m_isSlowingDown = true;
			}
			m_isMouseDown = false;
		}
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if ((double)axis > 1E-05 || (double)axis < -1E-05)
		{
			m_isReset = false;
			m_isZooming = true;
			float value = m_currentScale + axis;
			m_targetScale = Mathf.Clamp(value, m_minScale, m_maxScale);
		}
	}

	private void TickFingerInput()
	{
		if (Input.touchCount == 1 && !m_isDoubleFinger)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Began)
			{
				ResetState();
				m_isMouseDown = true;
				m_mousePos = touch.position;
			}
			else if (touch.phase == TouchPhase.Moved)
			{
				m_isDragging = true;
			}
			else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				m_isMouseDown = false;
				if (m_isDragging)
				{
					m_isDragging = false;
					m_isSlowingDown = true;
				}
			}
			return;
		}
		if (Input.touchCount == 2 && !m_isDoubleFinger)
		{
			ResetState();
			m_isDoubleFinger = true;
			Touch touch2 = Input.GetTouch(0);
			Touch touch3 = Input.GetTouch(1);
			m_preDistance = (m_currDistance = (touch2.position - touch3.position).magnitude);
		}
		if (Input.touchCount == 0)
		{
			m_isDoubleFinger = false;
		}
		if (Input.touchCount != 2)
		{
			return;
		}
		Touch touch4 = Input.GetTouch(0);
		Touch touch5 = Input.GetTouch(1);
		if (touch4.phase == TouchPhase.Moved || touch5.phase == TouchPhase.Moved)
		{
			m_currDistance = (touch4.position - touch5.position).magnitude;
			float num = Mathf.Clamp(m_currDistance - m_preDistance, -0.1f, 0.1f);
			if (Mathf.Abs(num) > 1E-05f)
			{
				m_isZooming = true;
				m_isReset = false;
				float value = m_currentScale + num;
				m_targetScale = Mathf.Clamp(value, m_minScale, m_maxScale);
				m_preDistance = m_currDistance;
			}
		}
	}

	private void TickRotation()
	{
		if (m_isMouseDown && !m_isDragging)
		{
			m_currentPos = Input.mousePosition;
			if (m_mousePos != m_currentPos)
			{
				m_isDragging = true;
			}
		}
		if (m_isDragging)
		{
			m_isReset = false;
			m_currentPos = Input.mousePosition;
			Vector2 vector = GetDeltaMove(m_currentPos - m_mousePos) * m_moveSpeedFactor;
			float num = 0f;
			num = ((!m_isCameraRotate) ? ((0f - vector.x) * m_rotateSpeed * Time.deltaTime) : ((0f - vector.y) * m_rotateSpeed * Time.deltaTime));
			m_currRotation = new Vector3(num, 0f, 0f);
			Rotate(m_currRotation);
			m_mousePos = m_currentPos;
		}
		if (m_isSlowingDown)
		{
			m_currRotation *= 1f - 10f * Time.deltaTime;
			Rotate(m_currRotation);
			if (m_currRotation.magnitude < 0.2f)
			{
				m_isSlowingDown = false;
			}
		}
		if (m_isZooming)
		{
			if ((double)Mathf.Abs(m_targetScale - m_currentScale) > 1E-05)
			{
				m_currentScale = Mathf.Lerp(m_currentScale, m_targetScale, Time.deltaTime * m_zoomSpeed);
				m_clayTransform.localScale = Vector3.one * m_currentScale;
			}
			else
			{
				m_isZooming = false;
			}
		}
		if (m_isReset)
		{
			m_resetTimer += Time.deltaTime;
			if (m_resetTimer >= 1f)
			{
				m_resetTimer = 0f;
				m_isReset = false;
			}
			float t = m_resetTimer / 1f;
			m_clayTransform.rotation = Quaternion.Lerp(m_clayTransform.rotation, Quaternion.identity, t);
			m_currentScale = Mathf.Lerp(m_currentScale, m_initScale, t);
			m_clayTransform.localScale = Vector3.one * m_currentScale;
		}
	}

	private void Rotate(Vector3 _1)
	{
		Quaternion quaternion = Quaternion.Euler(new Vector3(0f, _1.x, 0f));
		m_clayTransform.rotation *= quaternion;
	}

	private void ResetState()
	{
		m_isMouseDown = false;
		m_isDragging = false;
		m_isSlowingDown = false;
		m_isZooming = false;
		m_isReset = false;
	}

	protected Vector2 GetDeltaMove(Vector2 _1)
	{
		return new Vector2(_1.x * 1920f / (float)Screen.width, _1.y * 1080f / (float)Screen.height);
	}
}
