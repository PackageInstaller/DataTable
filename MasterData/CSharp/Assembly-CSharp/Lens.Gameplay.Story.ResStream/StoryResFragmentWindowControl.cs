using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Story.ResStream;

public class StoryResFragmentWindowControl
{
	private readonly struct IndexedWindow(int unitIndex, in ResWindowRecord window)
	{
		public readonly int unitIndex = unitIndex;

		public readonly float start = window.start;

		public readonly float end = window.end;
	}

	private const double k_PrefetchSeconds = 5.0;

	private const double k_UnloadLagSeconds = 2.0;

	private readonly List<IndexedWindow> m_Windows = new List<IndexedWindow>();

	private readonly List<int> m_PrewarmUnitIndices = new List<int>();

	private readonly List<int> m_ActiveWindows = new List<int>();

	private readonly Comparison<int> m_CompareExitOrder;

	private int[] m_ExitOrder;

	private int m_NextEnterIndex;

	private int m_NextExitIndex;

	private double m_LastUpdateTime = double.NegativeInfinity;

	public int FragmentId { get; }

	public int WindowCount => m_Windows.Count;

	public IReadOnlyList<int> PrewarmUnitIndices => m_PrewarmUnitIndices;

	public StoryResFragmentWindowControl(int fragmentId)
	{
		FragmentId = fragmentId;
		m_CompareExitOrder = CompareExitOrder;
	}

	public void AddWindow(int unitIndex, in ResWindowRecord window)
	{
		m_Windows.Add(new IndexedWindow(unitIndex, in window));
	}

	public void BuildRuntimeIndex()
	{
		m_Windows.Sort(CompareWindowStart);
		BuildExitOrder();
		BuildPrewarmUnits();
		ResetScan();
	}

	public void ResetScan()
	{
		m_NextEnterIndex = 0;
		m_NextExitIndex = 0;
		m_ActiveWindows.Clear();
		m_LastUpdateTime = double.NegativeInfinity;
	}

	public void CollectNeededUnits(double currentTime, List<int> output)
	{
		if (currentTime < m_LastUpdateTime)
		{
			ResetScan();
		}
		double num = currentTime + 5.0;
		while (m_NextEnterIndex < m_Windows.Count && (double)m_Windows.get_Item(m_NextEnterIndex).start <= num)
		{
			m_ActiveWindows.Add(m_NextEnterIndex);
			m_NextEnterIndex++;
		}
		while (m_NextExitIndex < m_ExitOrder.Length && (double)m_Windows.get_Item(m_ExitOrder[m_NextExitIndex]).end + 2.0 < currentTime)
		{
			m_ActiveWindows.Remove(m_ExitOrder[m_NextExitIndex]);
			m_NextExitIndex++;
		}
		m_LastUpdateTime = currentTime;
		for (int i = 0; i < m_ActiveWindows.Count; i++)
		{
			output.Add(m_Windows.get_Item(m_ActiveWindows.get_Item(i)).unitIndex);
		}
	}

	private void BuildExitOrder()
	{
		m_ExitOrder = new int[m_Windows.Count];
		for (int i = 0; i < m_ExitOrder.Length; i++)
		{
			m_ExitOrder[i] = i;
		}
		Array.Sort(m_ExitOrder, m_CompareExitOrder);
	}

	private void BuildPrewarmUnits()
	{
		m_PrewarmUnitIndices.Clear();
		for (int i = 0; i < m_Windows.Count; i++)
		{
			IndexedWindow indexedWindow = m_Windows.get_Item(i);
			if (!((double)indexedWindow.start > 5.0))
			{
				if (!m_PrewarmUnitIndices.Contains(indexedWindow.unitIndex))
				{
					m_PrewarmUnitIndices.Add(indexedWindow.unitIndex);
				}
				continue;
			}
			break;
		}
	}

	private int CompareExitOrder(int a, int b)
	{
		float end = m_Windows.get_Item(a).end;
		int num = end.CompareTo(m_Windows.get_Item(b).end);
		if (num == 0)
		{
			return a.CompareTo(b);
		}
		return num;
	}

	private static int CompareWindowStart(IndexedWindow a, IndexedWindow b)
	{
		float start = a.start;
		int num = start.CompareTo(b.start);
		if (num != 0)
		{
			return num;
		}
		start = a.end;
		num = start.CompareTo(b.end);
		if (num == 0)
		{
			int unitIndex = a.unitIndex;
			return unitIndex.CompareTo(b.unitIndex);
		}
		return num;
	}
}
