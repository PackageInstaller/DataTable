using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloseSelfUIWhenClickOut : MonoBehaviour
{
	public bool m_isOpen;

	public List<RaycastResult> m_raycastResults = new List<RaycastResult>();

	public PointerEventData m_pointerEventData;

	public Coroutine m_checkClickCoroutine;

	public EventSystem m_eventSystem;

	public List<GameObject> m_selfUIObjs = new List<GameObject>();

	public event Action EventOnCloseUI;

	public void OpenUI()
	{
		if (!m_isOpen)
		{
			gameObject.SetActiveSafely(_1: true);
			Singleton<EventManager>.Instance._0024MNb(EventID.GlobalFingerClick, OnFingerClick);
			m_isOpen = true;
		}
	}

	public void Close()
	{
		m_isOpen = false;
		Singleton<EventManager>.Instance._0024pNb(EventID.GlobalFingerClick, OnFingerClick);
		m_checkClickCoroutine = null;
		m_eventSystem = null;
		if (EventOnCloseUI != null)
		{
			EventOnCloseUI();
		}
	}

	public void AddSelfUIFromRoot(GameObject _1)
	{
		Graphic[] componentsInChildren = _1.GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (graphic.raycastTarget)
			{
				m_selfUIObjs.Add(graphic.gameObject);
			}
		}
	}

	public void TryAddSelfObj(GameObject _1)
	{
		if (!m_selfUIObjs.Contains(_1))
		{
			m_selfUIObjs.Add(_1);
		}
	}

	private void OnFingerClick()
	{
		m_eventSystem = EventSystem.current;
		m_pointerEventData = new PointerEventData(m_eventSystem);
		if (UIManager.Instance.IsGlobalUIInputEnable() && DunHuangHelper.IsButtonDown())
		{
			if (Input.touchCount > 0)
			{
				m_pointerEventData.position = Input.GetTouch(0).position;
			}
			else
			{
				m_pointerEventData.position = Input.mousePosition;
			}
			if (!CheckHasClickSelfUI())
			{
				Close();
			}
		}
	}

	private bool CheckHasClickSelfUI()
	{
		if (m_eventSystem == null)
		{
			Debug.LogError("eventSystem==null");
			return false;
		}
		if (m_pointerEventData == null)
		{
			Debug.LogError("m_pointerEventData==null");
			return false;
		}
		if (m_raycastResults == null)
		{
			Debug.LogError("m_raycastResults==null");
			return false;
		}
		m_eventSystem.RaycastAll(m_pointerEventData, m_raycastResults);
		if (m_raycastResults.Count == 0)
		{
			return false;
		}
		foreach (RaycastResult raycastResult in m_raycastResults)
		{
			foreach (GameObject selfUIObj in m_selfUIObjs)
			{
				if (raycastResult.gameObject == selfUIObj)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnDisable()
	{
		if (m_isOpen)
		{
			Close();
		}
	}
}
