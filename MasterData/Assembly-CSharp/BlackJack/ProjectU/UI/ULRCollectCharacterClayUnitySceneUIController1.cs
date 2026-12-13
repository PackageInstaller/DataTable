using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectCharacterClayUnitySceneUIController1 : UIControllerBase
{
	[SerializeField]
	private float m_rotateSpeed = 1f;

	[SerializeField]
	private float m_maxZoomFactor = 1.2f;

	[SerializeField]
	private float m_minZoomFactor = 0.8f;

	private Vector3 m_mousePos;

	private Vector3 m_currentPos;

	private bool m_isMouseDown;

	private bool m_isDragging;

	private bool m_isZooming;

	private float m_initFOV;

	private float m_currentFOV;

	private float m_targetFOV;

	private float m_maxFOV;

	private float m_minFOV;

	private bool m_isSlowingDown;

	private bool m_isReset;

	private bool m_isCameraRotate;

	private const float ResetTimeInterval = 1f;

	private float m_resetTimer;

	private Vector3 m_currRotation;

	[Header("黏土预制件")]
	[AutoBind("./3DRoot/CharacterClay", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_clayTransform;

	[Header("场景相机")]
	[AutoBind("./SceneCamera", AutoBindAttribute.InitState.NotInit, false)]
	public Camera m_sceneCamera;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		Init();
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
		m_initFOV = (m_currentFOV = m_sceneCamera.fieldOfView);
		m_maxFOV = m_currentFOV * m_maxZoomFactor;
		m_minFOV = m_currentFOV * m_minZoomFactor;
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
			m_isZooming = true;
			m_currentFOV = m_sceneCamera.fieldOfView;
			float value = m_currentFOV - axis * 50f;
			m_targetFOV = Mathf.Clamp(value, m_minFOV, m_maxFOV);
		}
	}

	private void TickFingerInput()
	{
		if (Input.touchCount == 1 && !m_isMouseDown)
		{
			m_isMouseDown = true;
			m_mousePos = Input.GetTouch(0).position;
		}
		if (Input.touchCount == 0 && m_isMouseDown)
		{
			m_isMouseDown = false;
			if (m_isDragging)
			{
				m_isDragging = false;
				m_isSlowingDown = true;
			}
		}
		_ = Input.touchCount;
		_ = 2;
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
			float num = 0f;
			num = ((!m_isCameraRotate) ? ((0f - (m_currentPos.x - m_mousePos.x)) * m_rotateSpeed * Time.deltaTime) : ((0f - (m_currentPos.y - m_mousePos.y)) * m_rotateSpeed * Time.deltaTime));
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
			m_isReset = false;
			if ((double)Mathf.Abs(m_targetFOV - m_currentFOV) > 1E-05)
			{
				m_currentFOV = Mathf.Lerp(m_currentFOV, m_targetFOV, Time.deltaTime * 10f);
				m_sceneCamera.fieldOfView = m_currentFOV;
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
			m_sceneCamera.fieldOfView = Mathf.Lerp(m_sceneCamera.fieldOfView, m_initFOV, t);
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
}
