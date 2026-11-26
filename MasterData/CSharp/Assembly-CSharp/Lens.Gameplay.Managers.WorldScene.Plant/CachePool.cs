using System.Collections.Generic;
using Unity.Profiling;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class CachePool
{
	private static readonly IntervalStartComparer s_intervalComparer = new IntervalStartComparer();

	private static readonly ProfilerMarker s_FetchMarker = new ProfilerMarker("[CachePool] - Fetch");

	private static readonly ProfilerMarker s_RemoveMarker = new ProfilerMarker("[CachePool] - Remove");

	private static readonly ProfilerMarker s_SearchMarker = new ProfilerMarker("[CachePool] - Search");

	public List<Interval> Intervals = new List<Interval>(128);

	public void Init(int bufferCount)
	{
		Intervals.Clear();
		Intervals.Add(new Interval(0, bufferCount, used: false));
	}

	public Interval Fetch(int count)
	{
		using (s_FetchMarker.Auto())
		{
			for (int i = 0; i < Intervals.Count; i++)
			{
				Interval interval = Intervals.get_Item(i);
				if (interval.Count == count)
				{
					Intervals.RemoveAt(i);
					return interval;
				}
				if (interval.Count > count)
				{
					Interval result = interval.Sub(count);
					Intervals.set_Item(i, interval);
					return result;
				}
			}
			return new Interval(-1, 0, used: false);
		}
	}

	public void Remove(Interval interval)
	{
		using (s_RemoveMarker.Auto())
		{
			if (interval.Start < 0)
			{
				return;
			}
			int num = Intervals.BinarySearch(interval, s_intervalComparer);
			if (num < 0)
			{
				num = ~num;
			}
			interval.Used = false;
			bool flag = num > 0;
			bool flag2 = num < Intervals.Count;
			bool flag3 = false;
			bool flag4 = false;
			if (flag)
			{
				Interval interval2 = Intervals.get_Item(num - 1);
				if (!interval2.Used && interval2.Start + interval2.Count >= interval.Start)
				{
					interval2.Append(interval);
					interval = interval2;
					Intervals.set_Item(num - 1, interval2);
					flag3 = true;
				}
			}
			if (flag2)
			{
				Interval other = Intervals.get_Item(num);
				if (!other.Used && interval.Start + interval.Count >= other.Start)
				{
					interval.Append(other);
					if (flag3)
					{
						Intervals.set_Item(num - 1, interval);
						Intervals.RemoveAt(num);
					}
					else
					{
						Intervals.set_Item(num, interval);
					}
					flag4 = true;
				}
			}
			if (!flag3 && !flag4)
			{
				Intervals.Insert(num, interval);
			}
		}
	}
}
