using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class FollowControl : MonoBehaviour, ITimeline
{
	[Serializable]
	public class ShakeLevel
	{
		public float speed = 1f;

		public Vector3 offset = Vector3.one;

		public AnimationCurve curve;
	}

	private enum ECloseupState
	{
		None,
		Closeuping,
		Delaying,
		Backing
	}

	public Transform leftBottom;

	public Transform rightTop;

	public Transform skillTarget;

	public CinemachineVirtualCamera followVirtualCamera;

	public CinemachineVirtualCamera fixedCamera;

	public float fixedTime = 1f;

	public float fixedEaseTime = 2f;

	public Transform battleCenter;

	public float transitionTime;

	public float delayTimeAddition;

	public int remFov;

	public float groupFrameSizeRelate = 1f;

	public List<ShakeLevel> shakeLevels = new List<ShakeLevel>();

	private bool m_shake;

	private ShakeLevel m_curShake;

	private float m_curShakeTime;

	private Vector3 m_curPreShakePos;

	private float m_defaultFov;

	private ECloseupState m_state;

	private CinemachineGroupComposer m_groupComposer;

	private float m_curClosingTime;

	private bool m_fixed;

	private float m_fixedTime;

	private GameObject m_gameObject;

	private float m_delayTime;

	private bool m_closeupCanExit;

	private bool m_autoFree = true;

	bool ITimeline.autoFree
	{
		get
		{
			return m_autoFree;
		}
		set
		{
			m_autoFree = value;
		}
	}

	public float freeTime { get; set; }

	float ITimeline.duration { get; set; }

	long ITimeline.index { get; set; }

	bool ITimeline.canBreak { get; set; }

	GameObject ITimeline.gameObject
	{
		get
		{
			return m_gameObject;
		}
		set
		{
		}
	}

	void ITimeline.Dispatch(ETimelineCycleType cycleType, ETimelineEventType type, object str)
	{
	}

	void ITimeline.Create()
	{
		m_gameObject = gameObject;
		if (m_groupComposer == null)
		{
			m_groupComposer = followVirtualCamera.GetCinemachineComponent<CinemachineGroupComposer>();
		}
	}

	void ITimeline.AddEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
	}

	void ITimeline.RemoveEvent(ETimelineCycleType type, TimelineEventHandler handler)
	{
	}

	void ITimeline.Bind(Transform trans, ETimelineBindType bindType, Vector3 offset, Vector3 eulerOffset, bool canBreak, Dictionary<string, UnityEngine.Object> genericBinding, TimelineHandler onTimelineOver)
	{
		switch (bindType)
		{
		case ETimelineBindType.Local:
			transform.SetParent(trans);
			transform.localPosition = Vector3.zero + offset;
			break;
		case ETimelineBindType.Origin:
			transform.SetParent(null);
			break;
		default:
			transform.SetParent(null);
			if (trans != null)
			{
				transform.position = trans.position + offset;
			}
			break;
		}
		((ITimeline)this).canBreak = canBreak;
	}

	void ITimeline.ForceFree()
	{
	}

	void ITimeline.Pause()
	{
		gameObject.SetActive(value: false);
	}

	void ITimeline.Resume()
	{
		gameObject.SetActive(value: true);
	}

	void ITimeline.Play()
	{
	}

	void ITimeline.Stop()
	{
	}

	void ITimeline.Evaluate(float time)
	{
	}

	void ITimeline.SetUpdateMode(ETimelineUpdateMode mode)
	{
	}

	void ITimeline.SetTime(float time)
	{
	}

	void ITimeline.Validate()
	{
	}

	private void OnEnable()
	{
		m_defaultFov = followVirtualCamera.m_Lens.FieldOfView;
	}

	private void Update()
	{
		if (m_fixed && Time.time - m_fixedTime > fixedTime)
		{
			fixedCamera.Priority = 1;
			fixedCamera.gameObject.SetActive(value: false);
			m_fixed = false;
		}
		if (m_state != ECloseupState.None)
		{
			if (m_state == ECloseupState.Closeuping)
			{
				if (Time.time - m_curClosingTime >= transitionTime)
				{
					m_state = ECloseupState.Delaying;
				}
			}
			else if (m_state == ECloseupState.Delaying)
			{
				if (Time.time - m_curClosingTime >= m_delayTime + transitionTime + delayTimeAddition && m_closeupCanExit)
				{
					m_state = ECloseupState.Backing;
				}
			}
			else if (Time.time - m_curClosingTime >= m_delayTime + transitionTime + transitionTime + delayTimeAddition)
			{
				if (m_groupComposer != null)
				{
					m_groupComposer.m_GroupFramingSize -= groupFrameSizeRelate;
				}
				m_state = ECloseupState.None;
				m_closeupCanExit = false;
			}
		}
		if (m_shake)
		{
			new Vector3(m_curShake.curve.Evaluate(m_curShake.speed * m_curShakeTime) * m_curShake.offset.x, m_curShake.curve.Evaluate(m_curShake.speed * m_curShakeTime) * m_curShake.offset.y, m_curShake.curve.Evaluate(m_curShake.speed * m_curShakeTime) * m_curShake.offset.z);
			if (m_curShakeTime >= 1f)
			{
				m_curShakeTime = 0f;
				m_curPreShakePos = Vector3.zero;
				m_shake = false;
			}
			else
			{
				m_curShakeTime += Time.deltaTime;
			}
		}
	}

	public void ForceFixedCamera(Vector3 position, Vector3 euler)
	{
		if (fixedCamera != null)
		{
			fixedCamera.Priority = 99;
			fixedCamera.gameObject.SetActive(value: true);
			fixedCamera.transform.position = position;
			fixedCamera.transform.eulerAngles = euler;
			m_fixed = true;
			m_fixedTime = Time.time;
		}
	}

	public void ForceStaticCamera(Vector3 position, Vector3 euler)
	{
		if (fixedCamera != null)
		{
			fixedCamera.Priority = 99;
			fixedCamera.gameObject.SetActive(value: true);
			fixedCamera.transform.position = position;
			fixedCamera.transform.eulerAngles = euler;
		}
	}

	public void Closeup(Vector3 position, float time)
	{
		if (m_state == ECloseupState.Delaying)
		{
			m_delayTime = time;
			m_curClosingTime = Time.time + transitionTime;
		}
		else if (m_state == ECloseupState.None)
		{
			if (m_groupComposer != null)
			{
				m_groupComposer.m_GroupFramingSize += groupFrameSizeRelate;
			}
			m_delayTime = time;
			m_curClosingTime = Time.time;
			m_state = ECloseupState.Closeuping;
		}
		else
		{
			m_delayTime = time;
		}
	}

	public void CloseupCanExit()
	{
		m_closeupCanExit = true;
	}

	public void Shake(int level)
	{
		if (level > 0 && level < shakeLevels.Count)
		{
			m_curShakeTime = 0f;
			m_curShake = shakeLevels.get_Item(level);
			m_shake = true;
		}
	}
}
