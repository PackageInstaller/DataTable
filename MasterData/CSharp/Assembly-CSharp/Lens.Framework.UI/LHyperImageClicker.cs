using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

namespace Lens.Framework.UI;

[DisallowMultipleComponent]
public class LHyperImageClicker : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	private string m_id;

	private Func<UnityAction<string>> m_getter;

	public void Bind(string id, Func<UnityAction<string>> cbGetter)
	{
		m_id = id;
		m_getter = cbGetter;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (string.IsNullOrEmpty(m_id) || m_getter == null)
		{
			return;
		}
		UnityAction<string> unityAction = m_getter();
		if (unityAction == null)
		{
			return;
		}
		try
		{
			unityAction(m_id);
		}
		catch (Exception arg)
		{
			Debug.LogError($"[LHyperImageClicker] ImageClick callback error: {arg}");
		}
	}
}
