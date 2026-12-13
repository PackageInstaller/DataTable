using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Guide;
using BlackJack.ProjectU.Utility;
using Cinemachine;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectBoxUnitySceneUIController : UIControllerBase
{
	public const int MinDisplayBoxAmount = 4;

	private CinemachineSmoothPath m_path;

	private List<ULRCollectBoxItemController> m_itemCtrlList = new List<ULRCollectBoxItemController>();

	private List<MyCinemachineDollyCart> m_cartsList = new List<MyCinemachineDollyCart>();

	private LineRenderer m_lineRenderer;

	private int m_totalBoxAmount;

	private int m_unlockedBoxAmount;

	private List<ULRBoxInfo> m_unlockedBoxInfoList = new List<ULRBoxInfo>();

	private ULRCollectBoxItemController m_activeBoxCtrl;

	public ULRCollectBoxDisplaySetting m_setting;

	private bool m_isInited;

	private bool m_isEnterULRBox;

	private float m_idleTimer;

	private float m_spawnPos;

	private float m_interval;

	private float m_rotateRange;

	private Vector3 m_mousePos;

	private Vector3 m_currentMousePos;

	private bool m_isMouseDown;

	private bool m_isMouseUp;

	private bool m_isDragging;

	private bool m_isSlowingDown;

	private bool m_isPinning;

	private bool m_isIdle = true;

	private bool m_isSlowlyRotating;

	private float m_rotateDistance;

	private float m_pinningDistance;

	private float m_currPinningDistance;

	private bool m_flag;

	private bool m_dragAudioPlaying;

	private Quaternion m_quaternionA;

	private Quaternion m_quaternionB;

	private Quaternion m_quaternionO;

	private Vector3 m_posA;

	private Vector3 m_posB;

	private Vector3 m_posO;

	[Header("轨道GO")]
	[AutoBind("./TrackRoot/Track", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_dollyTrack;

	[Header("典藏盒预制件")]
	[AutoBind("./TrackRoot/TrackObj", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_trackObjPrefab;

	[Header("典藏盒激活特效")]
	[AutoBind("./TrackRoot/Fx_DianCangshu_02", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ulrBoxFX;

	[Header("场景相机")]
	[AutoBind("./MainCamera", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_sceneCamera;

	private float m_rotateSpeed => m_setting.m_rotateSpeed * 0.001f;

	public event Action<int> EventOnSelectBox;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_lineRenderer = m_dollyTrack.GetComponent<LineRenderer>();
		m_path = m_dollyTrack.GetComponent<CinemachineSmoothPath>();
		m_setting = GetComponent<ULRCollectBoxDisplaySetting>();
		m_ulrBoxFX.SetActiveSafely(_1: false);
		m_trackObjPrefab.SetActiveSafely(_1: false);
	}

	public void Initialize(int _1, List<ULRBoxInfo> _1)
	{
		InitBoxInfo(_1);
		InitTrackInfo();
		SpawnULRBox();
		m_isInited = true;
	}

	public void Tick()
	{
		if (m_isInited)
		{
			TickInput();
			TickPosition();
			TicKBox();
		}
	}

	public void SelectULRBox(int _1)
	{
		if (!Singleton<GuideManager>.Instance.isGuiding && _1 >= 0 && !m_isEnterULRBox && !m_isDragging)
		{
			int iD = GetFrontBox().GetID();
			if (_1 != iD || m_isSlowlyRotating)
			{
				Debug.Log("切换典藏盒：id = " + _1);
				MoveBoxToFront(_1);
			}
			else
			{
				Debug.Log("进入典藏盒：id = " + _1);
				m_isEnterULRBox = true;
				StartCoroutine(EnterULRBox(_1));
			}
		}
	}

	public void MoveBoxToFront(int _1)
	{
		if (_1 < 0)
		{
			return;
		}
		m_isMouseDown = false;
		m_isDragging = false;
		m_isSlowingDown = false;
		m_isSlowlyRotating = false;
		if (m_isIdle)
		{
			m_isIdle = false;
			if ((bool)m_activeBoxCtrl)
			{
				m_activeBoxCtrl.ScaleDown();
			}
		}
		m_isPinning = true;
		ActiveULRBox(_1);
		CalcPinningDistance(_1);
		AudioPlayUtility.Stop3DSound("UI_Collection_ButtonClick_Loop", null, 500);
		m_dragAudioPlaying = false;
	}

	public void ActiveULRBox(int _1)
	{
		if (m_activeBoxCtrl != null)
		{
			m_activeBoxCtrl.ShowActiveFX(_1: false);
		}
		ULRCollectBoxItemController uLRBoxCtrl = GetULRBoxCtrl(_1);
		uLRBoxCtrl.ShowActiveFX();
		m_activeBoxCtrl = uLRBoxCtrl;
	}

	public int GetActiveULRBoxID()
	{
		return m_activeBoxCtrl.GetID();
	}

	private void InitBoxInfo(List<ULRBoxInfo> _1)
	{
		m_unlockedBoxInfoList = _1;
		m_unlockedBoxAmount = _1.Count;
		m_totalBoxAmount = Math.Max(m_unlockedBoxAmount, 4);
	}

	private void InitTrackInfo()
	{
		m_interval = 1f / (float)m_totalBoxAmount;
		m_rotateRange = Mathf.Min(0.2f, m_interval);
		m_quaternionA = GetQuaternionAtPos(1f - m_rotateRange);
		m_quaternionB = GetQuaternionAtPos(m_rotateRange);
		m_quaternionO = m_path.EvaluateOrientationAtUnit(0f, CinemachinePathBase.PositionUnits.Normalized);
		Vector3 vector = m_path.EvaluatePositionAtUnit(0f, CinemachinePathBase.PositionUnits.Normalized);
		Vector3 lookRotation = m_sceneCamera.transform.position - vector;
		m_quaternionO.SetLookRotation(lookRotation);
		m_posA = m_path.EvaluatePositionAtUnit(1f - m_rotateRange, CinemachinePathBase.PositionUnits.Normalized);
		m_posB = m_path.EvaluatePositionAtUnit(m_rotateRange, CinemachinePathBase.PositionUnits.Normalized);
		m_posO = vector + lookRotation.normalized * 2f;
	}

	private void TickInput()
	{
		if (!Singleton<GuideManager>.Instance.isGuiding)
		{
			if (m_isEnterULRBox)
			{
				m_isMouseDown = false;
				m_isMouseUp = true;
			}
			else if (!TickFingerInput())
			{
				TickMouseInput();
			}
		}
	}

	private bool TickFingerInput()
	{
		if (Input.touchCount >= 1)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Began)
			{
				m_mousePos = touch.position;
				m_isMouseDown = true;
				m_isMouseUp = false;
			}
			else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				m_isMouseDown = false;
				m_isMouseUp = true;
			}
			return true;
		}
		return false;
	}

	private void TickMouseInput()
	{
		if (Input.touchCount <= 0)
		{
			if (Input.GetMouseButtonDown(0))
			{
				m_mousePos = Input.mousePosition;
				m_isMouseDown = true;
				m_isMouseUp = false;
			}
			if (Input.GetMouseButtonUp(0))
			{
				m_isMouseDown = false;
				m_isMouseUp = true;
			}
		}
	}

	private void TickPosition()
	{
		if (m_isMouseDown && !m_isDragging)
		{
			m_currentMousePos = GetMousePosition();
			if (m_mousePos != m_currentMousePos)
			{
				m_isDragging = true;
				m_isSlowingDown = false;
				m_isPinning = false;
				m_isSlowlyRotating = false;
			}
		}
		if (m_isDragging)
		{
			if (m_isIdle)
			{
				m_isIdle = false;
				m_activeBoxCtrl.ScaleDown();
			}
			m_currentMousePos = GetMousePosition();
			float num = Mathf.Clamp((m_mousePos.x - m_currentMousePos.x) * 1000f / (float)Screen.width, 0f - m_setting.m_maxRotateSpeed, m_setting.m_maxRotateSpeed) * m_rotateSpeed;
			m_rotateDistance = num * Time.deltaTime;
			Rotate(m_rotateDistance);
			m_mousePos = m_currentMousePos;
			if (!m_dragAudioPlaying)
			{
				AudioPlayUtility.PlaySoundIndependently("UI_Collection_ButtonClick_Loop");
				m_dragAudioPlaying = true;
			}
		}
		if (m_isMouseUp && m_isDragging)
		{
			m_isDragging = false;
			m_dragAudioPlaying = false;
			m_isSlowingDown = true;
			AudioPlayUtility.Stop3DSound("UI_Collection_ButtonClick_Loop", null, 500);
		}
		if (m_isSlowingDown)
		{
			m_rotateDistance *= 1f - m_setting.m_slowDownAcceleration * Time.deltaTime;
			Rotate(m_rotateDistance);
			if (Mathf.Abs(m_rotateDistance) * 1000f <= m_setting.m_slowDownSpeed)
			{
				m_isSlowingDown = false;
				m_isPinning = true;
				CalcPinningDistance();
			}
		}
		if (m_isPinning)
		{
			float num2 = m_pinningDistance - m_currPinningDistance;
			int num3 = ((num2 > 0f) ? 1 : (-1));
			float num4 = Mathf.Max(Mathf.Abs(num2), 0.01f) * Time.deltaTime * m_setting.m_pinningSpeed;
			Rotate((float)num3 * num4);
			m_currPinningDistance += (float)num3 * num4;
			if (Mathf.Abs(m_currPinningDistance) >= Mathf.Abs(m_pinningDistance))
			{
				m_isIdle = true;
				m_isPinning = false;
				m_idleTimer = 0f;
			}
		}
		if (m_isIdle)
		{
			if (Singleton<GuideManager>.Instance.isGuiding)
			{
				if ((bool)m_activeBoxCtrl)
				{
					m_activeBoxCtrl.ScaleUp();
				}
				return;
			}
			if (m_idleTimer < m_setting.m_idleTimeInterval)
			{
				m_idleTimer += Time.deltaTime;
				if ((bool)m_activeBoxCtrl)
				{
					m_activeBoxCtrl.ScaleUp();
				}
			}
			else
			{
				m_idleTimer -= m_setting.m_idleTimeInterval;
				m_isIdle = false;
				m_isSlowlyRotating = true;
				m_activeBoxCtrl.ScaleDown();
			}
		}
		if (m_isSlowlyRotating)
		{
			Rotate(Time.deltaTime * m_setting.m_idleRotateSpeed * 0.001f);
		}
		foreach (MyCinemachineDollyCart carts in m_cartsList)
		{
			carts.Tick();
		}
	}

	private Vector3 GetMousePosition()
	{
		if (Input.touchCount <= 0)
		{
			return Input.mousePosition;
		}
		return Input.GetTouch(0).position;
	}

	private void TicKBox()
	{
		foreach (ULRCollectBoxItemController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.GetID() > 0)
			{
				itemCtrl.Tick();
			}
		}
	}

	private void Rotate(float _1)
	{
		foreach (MyCinemachineDollyCart carts in m_cartsList)
		{
			carts.m_Position += _1;
		}
	}

	private void CalcPinningDistance()
	{
		ULRCollectBoxItemController frontBox = GetFrontBox();
		if (frontBox.GetID() < 0 && m_activeBoxCtrl != null)
		{
			CalcPinningDistance(m_activeBoxCtrl.GetID());
			return;
		}
		m_currPinningDistance = 0f;
		float position = frontBox.GetPosition();
		float num = (float)Mathf.RoundToInt(position / m_interval) * m_interval;
		m_pinningDistance = num - position;
		ActiveULRBox(frontBox.GetID());
	}

	private void CalcPinningDistance(int _1)
	{
		m_currPinningDistance = 0f;
		float position = m_itemCtrlList.Find((ULRCollectBoxItemController uLRCollectBoxItemController) => uLRCollectBoxItemController.GetID() == _1).GetPosition();
		if (position <= 0.5f)
		{
			m_pinningDistance = 0f - position;
		}
		else
		{
			m_pinningDistance = 1f - position;
		}
	}

	private ULRCollectBoxItemController GetULRBoxCtrl(int _1)
	{
		return m_itemCtrlList.Find((ULRCollectBoxItemController uLRCollectBoxItemController) => uLRCollectBoxItemController.GetID() == _1);
	}

	private ULRCollectBoxItemController GetFrontBox()
	{
		foreach (ULRCollectBoxItemController itemCtrl in m_itemCtrlList)
		{
			int num = Mathf.RoundToInt(itemCtrl.GetPosition() / m_interval);
			if (num == 0 || num == m_totalBoxAmount)
			{
				return itemCtrl;
			}
		}
		return null;
	}

	private IEnumerator EnterULRBox(int _1)
	{
		m_activeBoxCtrl = GetULRBoxCtrl(_1);
		if ((bool)m_activeBoxCtrl)
		{
			m_activeBoxCtrl.ScaleUp();
		}
		yield return null;
		yield return m_activeBoxCtrl.ShowBoxOpenFX(() =>
		{
			if (EventOnSelectBox != null)
			{
				EventOnSelectBox(_1);
			}
		});
	}

	private ULRCollectBoxItemController GetNearUnlockBox(ULRCollectBoxItemController _1)
	{
		ULRCollectBoxItemController result = null;
		float num = float.MaxValue;
		foreach (ULRCollectBoxItemController itemCtrl in m_itemCtrlList)
		{
			if (itemCtrl.GetID() > 0 && Mathf.Abs(itemCtrl.GetPosition() - _1.GetPosition()) < num && itemCtrl != _1)
			{
				result = itemCtrl;
			}
		}
		return result;
	}

	private void SpawnULRBox()
	{
		int num = 0;
		foreach (ULRBoxInfo unlockedBoxInfo in m_unlockedBoxInfoList)
		{
			SpawnOneULRBox(unlockedBoxInfo, num);
			m_spawnPos += m_interval;
			num++;
		}
		if (m_unlockedBoxAmount < m_totalBoxAmount)
		{
			for (int i = m_unlockedBoxAmount; i < m_totalBoxAmount; i++)
			{
				SpawnOneULRBox(null, num);
				m_spawnPos += m_interval;
				num++;
			}
		}
	}

	private void SpawnOneULRBox(ULRBoxInfo _1, int _1)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_trackObjPrefab, m_dollyTrack.transform);
		Vector3 position = m_path.EvaluatePositionAtUnit((float)_1 / (float)m_totalBoxAmount, CinemachinePathBase.PositionUnits.Normalized);
		Quaternion quaternionAtPos = GetQuaternionAtPos((float)_1 / (float)m_totalBoxAmount);
		gameObject.transform.position = position;
		gameObject.transform.rotation = quaternionAtPos;
		gameObject.SetActiveSafely(_1: true);
		MyCinemachineDollyCart component = gameObject.GetComponent<MyCinemachineDollyCart>();
		m_cartsList.Add(component);
		component.m_Path = m_path;
		component.m_Position = m_spawnPos;
		component.m_Speed = 0f;
		ULRCollectBoxItemController uLRCollectBoxItemController = GameObjectUtility.AddControllerToGameObject<ULRCollectBoxItemController>(gameObject, "./Dummy");
		uLRCollectBoxItemController.Init(this, _1, m_ulrBoxFX, m_rotateRange, m_quaternionA, m_quaternionB, m_quaternionO, m_posA, m_posB, m_posO);
		m_itemCtrlList.Add(uLRCollectBoxItemController);
	}

	private void DrawTrackPath()
	{
		float num = 0.1f;
		if (!(m_path == null) && !(m_lineRenderer == null))
		{
			int num2 = Mathf.CeilToInt(m_path.MaxUnit(CinemachinePathBase.PositionUnits.Distance) / num);
			m_lineRenderer.positionCount = num2;
			for (int i = 0; i < num2; i++)
			{
				float pos = (float)i * num;
				Vector3 position = m_path.EvaluatePositionAtUnit(pos, CinemachinePathBase.PositionUnits.Distance);
				m_lineRenderer.SetPosition(i, position);
			}
		}
	}

	private Quaternion GetQuaternionAtPos(float _1)
	{
		return m_path.EvaluateOrientationAtUnit(_1, CinemachinePathBase.PositionUnits.Normalized);
	}

	private void SpawnSpheres()
	{
		foreach (MyCinemachineDollyCart carts in m_cartsList)
		{
			Vector3 position = carts.transform.position;
			SpawnOneSphere(position);
		}
	}

	private void SpawnOneSphere(Vector3 _1)
	{
		GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
		gameObject.SetParent(m_dollyTrack);
		gameObject.GetComponent<MeshRenderer>().materials[0].color = Color.red;
		gameObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
		gameObject.transform.position = _1;
	}
}
