using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct StarGraphContainer
{
	[Serializable]
	public struct Edge
	{
		public int to;

		public int weight;

		public int next;
	}

	[SerializeField]
	private List<int> head;

	[SerializeField]
	private List<Edge> edges;

	public List<int> Head => head;

	public List<Edge> Edges => edges;

	public void LDLOOKIHCMO(int FEJNILNCPEL, int BHPNAHLMIHE, int IEPEBCKJHKF = 0)
	{
		if (edges != null && head != null)
		{
			Edge item = new Edge
			{
				to = BHPNAHLMIHE,
				weight = IEPEBCKJHKF,
				next = head.get_Item(FEJNILNCPEL)
			};
			head.set_Item(FEJNILNCPEL, edges.Count);
			edges.Add(item);
		}
	}

	public int NDNBFKLGFAA(int FEJNILNCPEL)
	{
		if (edges == null || head == null)
		{
			return 0;
		}
		if (FEJNILNCPEL >= head.Count)
		{
			return 0;
		}
		int num = 0;
		for (int num2 = head.get_Item(FEJNILNCPEL); num2 != -1; num2 = edges.get_Item(num2).next)
		{
			num++;
		}
		return num;
	}

	public void LPGHBBNLIFA(int HLBJLOBABKL)
	{
		head = new List<int>();
		edges = new List<Edge>();
		head.Clear();
		edges.Clear();
		for (int i = 0; i < HLBJLOBABKL; i++)
		{
			head.Add(-1);
		}
	}

	public bool HPIFEMHEEMJ()
	{
		return head != null;
	}
}
