using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace BlackJack.ProjectU.UI;

public class GuideMaskCenterButton : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	public Action<PointerEventData> actionOnPointerClick;

	public Action<PointerEventData> actionOnPointerDown;

	public Action<PointerEventData> actionOnPointerUp;

	private GameObject m_obj;

	private List<IPointerClickHandler> m_clickHandlerList = new List<IPointerClickHandler>();

	private List<IPointerDownHandler> m_downHandlerList = new List<IPointerDownHandler>();

	private List<IPointerUpHandler> m_upHandlerList = new List<IPointerUpHandler>();

	private List<IPointerClickHandler> m_tempClickHandlerList = new List<IPointerClickHandler>();

	private List<IPointerDownHandler> m_tempDownHandlerList = new List<IPointerDownHandler>();

	private List<IPointerUpHandler> m_tempUpHandlerList = new List<IPointerUpHandler>();

	public void RegisterButton(GameObject _1)
	{
		if (!(_1 == m_obj))
		{
			m_obj = _1;
			if (_1 != null)
			{
				_1.GetComponents(m_clickHandlerList);
				_1.GetComponents(m_downHandlerList);
				_1.GetComponents(m_upHandlerList);
			}
			else
			{
				m_clickHandlerList.Clear();
				m_downHandlerList.Clear();
				m_upHandlerList.Clear();
			}
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left)
		{
			m_tempClickHandlerList.AddRange(m_clickHandlerList);
			if (actionOnPointerClick != null)
			{
				actionOnPointerClick(_1);
			}
			for (int i = 0; i < m_tempClickHandlerList.Count; i++)
			{
				m_tempClickHandlerList.get_Item(i).OnPointerClick(_1);
			}
			m_tempClickHandlerList.Clear();
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left)
		{
			m_tempDownHandlerList.AddRange(m_downHandlerList);
			if (actionOnPointerDown != null)
			{
				actionOnPointerDown(_1);
			}
			for (int i = 0; i < m_tempDownHandlerList.Count; i++)
			{
				m_tempDownHandlerList.get_Item(i).OnPointerDown(_1);
			}
			m_tempDownHandlerList.Clear();
		}
	}

	public void OnPointerUp(PointerEventData _1)
	{
		if (_1.button == PointerEventData.InputButton.Left)
		{
			m_tempUpHandlerList.AddRange(m_upHandlerList);
			if (actionOnPointerUp != null)
			{
				actionOnPointerUp(_1);
			}
			for (int i = 0; i < m_tempUpHandlerList.Count; i++)
			{
				m_tempUpHandlerList.get_Item(i).OnPointerUp(_1);
			}
			m_tempUpHandlerList.Clear();
		}
	}
}
