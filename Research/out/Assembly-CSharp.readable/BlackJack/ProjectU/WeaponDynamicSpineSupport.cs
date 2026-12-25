using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU;

public class WeaponDynamicSpineSupport : MonoBehaviour
{
	private List<GameObject> m_childObjs;

	public void OnAttach()
	{
		if (m_childObjs == null)
		{
			m_childObjs = new List<GameObject>();
		}
		m_childObjs.Clear();
		Transform parent = transform.parent;
		for (int num = transform.childCount - 1; num >= 0; num--)
		{
			GameObject gameObject = transform.GetChild(num).gameObject;
			m_childObjs.Add(gameObject);
			gameObject.transform.SetParent(parent);
		}
	}

	public void UnInit()
	{
		if (m_childObjs == null)
		{
			return;
		}
		foreach (GameObject childObj in m_childObjs)
		{
			childObj.transform.SetParent(transform);
		}
	}
}
