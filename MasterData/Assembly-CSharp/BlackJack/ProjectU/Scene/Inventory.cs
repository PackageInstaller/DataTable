using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class Inventory<T> : MonoBehaviour
{
	[SerializeField]
	private T[] m_items = new T[0];

	public T this[int p1] => m_items[p1];

	public int Count => m_items.Length;

	public T Get(int p1)
	{
		if (p1 >= 0 && p1 < m_items.Length)
		{
			return m_items[p1];
		}
		return default;
	}
}
