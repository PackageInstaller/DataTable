using System;
using System.Collections.Generic;
using UnityEngine;

public class LogicMapTileManager : MonoBehaviour
{
	public string m_mapId;

	[SerializeField]
	private int m_width;

	[SerializeField]
	private int m_height;

	[SerializeField]
	public float m_attackPosX;

	[SerializeField]
	public float m_attackPosY;

	[SerializeField]
	public List<int> m_battleLockDir = new List<int>();

	public List<LogicTileContainer> m_tileContainers = new List<LogicTileContainer>();

	public int Height
	{
		get
		{
			return m_height;
		}
		set
		{
			m_height = Math.Max(0, value);
		}
	}

	public int Width
	{
		get
		{
			return m_width;
		}
		set
		{
			m_width = Math.Max(0, value);
		}
	}

	public void SetDefaultPosition()
	{
		transform.position = Vector3.zero;
	}
}
