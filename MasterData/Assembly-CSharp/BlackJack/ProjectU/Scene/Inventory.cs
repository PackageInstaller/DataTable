using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class Inventory<T> : MonoBehaviour
{
	[SerializeField]
	private T[] m_items = new T[0];

	public T this[int _1] => m_items[_1];

	public int Count => m_items.Length;

	public T Get(int _1)
	{
		if (_1 >= 0 && _1 < m_items.Length)
		{
			return m_items[_1];
		}
		return default;
	}
}
