using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ScreenRecorderUI : PrefabControllerBase, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
{
	private Button m_screenRecordToggle;

	private GameObject m_recordIndicator;

	private Text m_recordTimerText;

	private float m_recordTime;

	private bool m_isPreviewing;

	private bool m_isOn;

	private void OnDisable()
	{
		m_isOn = false;
		ToggleScreenRecord(p1: false);
	}

	private void Awake()
	{
		m_isOn = false;
		ToggleScreenRecord();
	}

	public void Init(bool p1)
	{
		m_isOn = p1;
		m_recordIndicator = GameObjectUtility.FindChildGameObject(gameObject, "RecordingIndicator");
		m_recordTimerText = GameObjectUtility.FindChildComponent<Text>(gameObject, "TimeText");
		m_screenRecordToggle = GameObjectUtility.FindChildComponent<Button>(gameObject, "Button");
		m_screenRecordToggle.onClick.AddListener(OnScreenRecordToggleValueChanged);
		ToggleScreenRecord();
	}

	public void OnScreenRecordToggleValueChanged()
	{
		m_isOn = !m_isOn;
		ToggleScreenRecord();
	}

	private void ToggleScreenRecord(bool p1 = true)
	{
		if (!(m_recordIndicator == null))
		{
			CommonUIStateController component = gameObject.GetComponent<CommonUIStateController>();
			if ((bool)component & p1)
			{
				component.SetToUIStateExtra(m_isOn ? "Open" : "Close", p2: true);
			}
			m_recordIndicator.SetActiveSafely(m_isOn);
			m_recordTimerText.SetActiveSafely(m_isOn);
			if (m_isOn)
			{
				m_recordTime = 0f;
				m_recordTimerText.text = FormatRecordTimeString(m_recordTime);
				StartRecord();
			}
			else
			{
				StopRecord();
			}
		}
	}

	private string FormatRecordTimeString(float p1)
	{
		return $"{(int)m_recordTime / 60}:{(int)m_recordTime % 60}";
	}

	private void Update()
	{
		if (m_isOn)
		{
			m_recordTime += Time.deltaTime;
			if ((int)m_recordTime != (int)(m_recordTime - Time.deltaTime))
			{
				m_recordTimerText.text = FormatRecordTimeString(m_recordTime);
			}
		}
		UpdateScreenRecord();
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		SetDraggedPosition(p1);
	}

	public void OnDrag(PointerEventData p1)
	{
		SetDraggedPosition(p1);
	}

	public void OnEndDrag(PointerEventData p1)
	{
		SetDraggedPosition(p1);
	}

	private void SetDraggedPosition(PointerEventData p1)
	{
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (RectTransformUtility.ScreenPointToWorldPointInRectangle(component, p1.position, p1.pressEventCamera, out var worldPoint))
		{
			component.position = worldPoint;
		}
	}

	private void StartRecord()
	{
		Singleton<SDKProxy>.Instance.ScreenRecord(p1: true);
	}

	private void StopRecord()
	{
		Singleton<SDKProxy>.Instance.ScreenRecord(p1: false);
	}

	private void UpdateScreenRecord()
	{
	}
}
