using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Utility;

public class GameObjectBindLit : MonoBehaviour
{
	[SerializeField]
	private List<GameObject> m_objList = new List<GameObject>();

	public GameObject GetValue(int _1)
	{
		if (_1 >= 0 && _1 < m_objList.Count)
		{
			return m_objList.get_Item(_1);
		}
		return null;
	}

	public T GetComponent<T>(int _1) where T : Component
	{
		GameObject value = GetValue(_1);
		if (value == null)
		{
			return null;
		}
		return value.GetComponent<T>();
	}
}
