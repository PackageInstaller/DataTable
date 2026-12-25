using System;
using UnityEngine;

namespace MarchingBytes;

public class PoolObject : MonoBehaviour
{
	public string poolName;

	public bool isPooled;

	public event Action<int> EventOnScrollCellIndex;

	public void ScrollCellIndex(int p1)
	{
		if (EventOnScrollCellIndex != null)
		{
			EventOnScrollCellIndex(p1);
		}
	}
}
