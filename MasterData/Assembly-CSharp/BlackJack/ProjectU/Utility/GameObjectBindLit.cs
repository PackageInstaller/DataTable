using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class GameObjectBindLit : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> m_objList = new List<GameObject>();

	public GameObject GetValue(int p1)
	{
		if (p1 >= 0 && p1 < m_objList.Count)
		{
			return m_objList.get_Item(p1);
		}
		return null;
	}

	public T GetComponent<T>(int p1) where T : Component
	{
		GameObject value = GetValue(p1);
		if (value == null)
		{
			return null;
		}
		return value.GetComponent<T>();
	}
}
