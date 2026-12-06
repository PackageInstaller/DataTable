using System;
using UnityEngine;

namespace TinyCeleste._05_MyTool._05_ArrayList2;

[Serializable]
public class ArrayList2<T> where T : class
{
	[SerializeField]
	private T[] m_Array;

	private Vector2Int m_Capacity;

	private Vector2Int m_OriginIndex;

	public ArrayList2(Vector2Int HGBFLAPDKOG)
	{
		m_Capacity = HGBFLAPDKOG;
		LKOHKMFOGEE();
	}

	private Vector2Int IFIPECFHLFD(Vector2Int PALPIPNMDNF)
	{
		return PALPIPNMDNF + m_OriginIndex;
	}

	private void FOAMNNDJENH(Vector2Int GEADBKBDNAA)
	{
		Vector2Int vector2Int = IFIPECFHLFD(GEADBKBDNAA);
		Vector2Int originIndex = m_OriginIndex;
		Vector2Int vector2Int2 = default;
		if (vector2Int.x >= m_Capacity.x)
		{
			vector2Int2.x = vector2Int.x - m_Capacity.x + 1;
		}
		else if (vector2Int.x < 0)
		{
			vector2Int2.x = -vector2Int.x;
			originIndex.x -= vector2Int2.x;
		}
		if (vector2Int.y >= m_Capacity.y)
		{
			vector2Int2.y = vector2Int.x - m_Capacity.y + 1;
		}
		else if (vector2Int.y < 0)
		{
			vector2Int2.y = -vector2Int.y;
			originIndex.y -= vector2Int2.y;
		}
		Vector2Int capacity = m_Capacity + vector2Int2;
		T[] array = new T[capacity.x * capacity.y];
		for (int i = 0; i < capacity.x; i++)
		{
			for (int j = 0; j < capacity.y; j++)
			{
				array[i + j * capacity.x] = GMBACJEEACH(new Vector2Int(i, j) - originIndex);
			}
		}
		m_Array = array;
		m_Capacity = capacity;
		m_OriginIndex = originIndex;
	}

	private void LKOHKMFOGEE()
	{
		m_Array = new T[m_Capacity.x * m_Capacity.y];
	}

	public ArrayList2()
	{
		m_Capacity = new Vector2Int(2, 2);
		m_OriginIndex = new Vector2Int(0, 0);
		LKOHKMFOGEE();
	}

	private Vector2Int GGDELJDCGHH(Vector2Int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE -= m_OriginIndex;
	}

	private bool KAFOJPGCGJC(Vector2Int PALPIPNMDNF)
	{
		Vector2Int vector2Int = IFIPECFHLFD(PALPIPNMDNF);
		if (vector2Int.x >= 0 && vector2Int.x < m_Capacity.x && vector2Int.y >= 0)
		{
			return vector2Int.y >= m_Capacity.y;
		}
		return true;
	}

	public T GMBACJEEACH(Vector2Int PALPIPNMDNF)
	{
		if (KAFOJPGCGJC(PALPIPNMDNF))
		{
			return null;
		}
		Vector2Int vector2Int = IFIPECFHLFD(PALPIPNMDNF);
		return m_Array[vector2Int.x + vector2Int.y * m_Capacity.x];
	}

	public void FEFCMDCNIAL(Vector2Int PALPIPNMDNF, T BPNAMLNEDMJ)
	{
		if (KAFOJPGCGJC(PALPIPNMDNF))
		{
			FOAMNNDJENH(PALPIPNMDNF);
		}
		Vector2Int vector2Int = IFIPECFHLFD(PALPIPNMDNF);
		m_Array[vector2Int.x + vector2Int.y * m_Capacity.x] = BPNAMLNEDMJ;
	}
}
