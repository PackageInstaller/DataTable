using System;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

namespace Lens.Gameplay.Tools;

[RequireComponent(typeof(CinemachinePath))]
public class SplitCurveController : MonoBehaviour
{
	[HideInInspector]
	public Transform targetTransform;

	[HideInInspector]
	public Transform rootTransform;

	[HideInInspector]
	public string worldItemName;

	[HideInInspector]
	public string worldItemId;

	[HideInInspector]
	public int curvePlayType;

	[HideInInspector]
	public string curvePlayTypeName;

	[HideInInspector]
	public string TestAnimatorConfigPath = "Config/Animation/Unit/ast_char_common_1.asset";

	[HideInInspector]
	public List<SplitCurveInfo> CurveInfo = new List<SplitCurveInfo>();

	[HideInInspector]
	public List<CustomEvent> CurveEvent = new List<CustomEvent>();

	private CustomCart m_cart;

	private Transform m_cargo;

	private SplitCurveInfo m_curCurveInfo;

	private Dictionary<int, bool> EventTriggerResults = new Dictionary<int, bool>();

	private bool m_IsStart;

	private float m_curTime;

	private Action<int, string> m_EventAction;

	private Action m_startAction;

	private Action m_endAction;

	private float m_biasValue = 0.0001f;

	private bool m_IsEditor;

	public CustomCart Cart => m_cart;

	private void Awake()
	{
		InitCart();
	}

	public void InitCart()
	{
		m_cart = transform.GetComponentInChildren<CustomCart>();
		if (m_cart == null)
		{
			GameObject gameObject = new GameObject("Cart", typeof(CustomCart));
			m_cart = gameObject.GetComponent<CustomCart>();
			m_cart.transform.SetParent(transform);
		}
		m_cart.Path = GetComponent<CinemachinePath>();
		m_cart.Position = 0f;
		m_cart.Speed = 0f;
		m_cart.PositionUnits = CinemachinePathBase.PositionUnits.Distance;
		m_cart.CustomRotationType = CustomRotationType.KeepSelf;
		m_cart.UpdateMethod = UpdateMethod.Update;
	}

	private void InitEventData(bool status)
	{
		for (int i = 0; i < CurveEvent.Count; i++)
		{
			EventTriggerResults.set_Item(i, status);
		}
	}

	private void Update()
	{
		if (!m_IsStart)
		{
			return;
		}
		if (m_cart.Position + m_biasValue < m_cart.Path.PathLength || !EventIsAllTrigger())
		{
			TriggerEvent(m_cart.Position, m_curTime);
			SplitCurveInfo curCurveInfo = GetCurCurveInfo();
			m_curCurveInfo = curCurveInfo;
			m_cart.Position = m_curCurveInfo.animationCurve.Evaluate(m_curTime);
			Transform transform = m_cart.transform;
			if ((bool)m_cargo)
			{
				m_cargo.position = transform.position;
				m_cargo.rotation = transform.rotation;
			}
			if (m_cart.Path.Looped && m_cart.Position + m_biasValue >= m_cart.Path.PathLength)
			{
				m_cart.Position -= m_cart.Path.PathLength;
				m_curTime = 0f;
				InitEventData(status: false);
			}
			m_curTime += Time.deltaTime;
		}
		else
		{
			EndMove();
		}
	}

	private SplitCurveInfo GetCurCurveInfo()
	{
		SplitCurveInfo splitCurveInfo = null;
		for (int i = 0; i < CurveInfo.Count; i++)
		{
			SplitCurveInfo splitCurveInfo2 = CurveInfo.get_Item(i);
			if (m_cart.Position >= splitCurveInfo2.startPosition && m_cart.Position < splitCurveInfo2.endPosition)
			{
				splitCurveInfo = splitCurveInfo2;
				break;
			}
		}
		if (splitCurveInfo == null)
		{
			splitCurveInfo = CurveInfo.get_Item(CurveInfo.Count - 1);
		}
		return splitCurveInfo;
	}

	private void TriggerEvent(float position, float time)
	{
		for (int i = 0; i < CurveEvent.Count; i++)
		{
			CustomEvent customEvent = CurveEvent.get_Item(i);
			if (customEvent.PosType == 0)
			{
				if (!EventTriggerResults.get_Item(i) && position >= customEvent.Position)
				{
					EventTriggerResults.set_Item(i, true);
					ProcessEvent(customEvent);
				}
			}
			else if (customEvent.PosType == 1 && !EventTriggerResults.get_Item(i) && time >= customEvent.Position)
			{
				EventTriggerResults.set_Item(i, true);
				ProcessEvent(customEvent);
			}
		}
	}

	private void ProcessEvent(CustomEvent customEvent)
	{
		m_EventAction?.Invoke(customEvent.EventType, customEvent.EventValue);
		string[] array = new string[8] { "posType:", null, null, null, null, null, null, null };
		CustomEventPosType posType = (CustomEventPosType)customEvent.PosType;
		array[1] = posType.ToString();
		array[2] = " pos:";
		array[3] = customEvent.Position.ToString();
		array[4] = " type:";
		array[5] = customEvent.EventType.ToString();
		array[6] = " value:";
		array[7] = customEvent.EventValue;
		Debug.Log(string.Concat(array));
	}

	private bool EventIsAllTrigger()
	{
		bool flag = true;
		foreach (bool value in EventTriggerResults.Values)
		{
			flag = value;
			if (!flag)
			{
				break;
			}
		}
		return flag;
	}

	public void RemoveEvent()
	{
		m_startAction = null;
		m_endAction = null;
		m_EventAction = null;
	}

	public void AddEvent(Action startAction, Action endAction, Action<int, string> action)
	{
		m_startAction = startAction;
		m_endAction = endAction;
		m_EventAction = action;
	}

	public void SetCargo(GameObject go)
	{
		if ((bool)go)
		{
			m_cargo = go.transform;
		}
		else
		{
			m_cargo = null;
		}
	}

	public void StartMove(bool isEditor = false)
	{
		m_IsEditor = isEditor;
		InitEventData(status: false);
		m_IsStart = true;
		m_cart.Position = 0f;
		m_curTime = 0f;
		m_startAction?.Invoke();
	}

	public void EndMove()
	{
		m_IsStart = false;
		m_cart.Position = 0f;
		m_curTime = 0f;
		m_endAction?.Invoke();
		RemoveEvent();
	}

	public void SetCartRotationType(int value)
	{
		m_cart.CustomRotationType = (CustomRotationType)value;
	}
}
