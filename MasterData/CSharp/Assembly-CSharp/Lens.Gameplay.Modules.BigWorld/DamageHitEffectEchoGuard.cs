using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class DamageHitEffectEchoGuard
{
	private const float MaxLifetime = 5f;

	private const int MaxRecordCount = 4096;

	private static readonly Dictionary<ulong, float> s_Pending = new Dictionary<ulong, float>(64);

	private static readonly Queue<(ulong UniqueId, float RecordTime)> s_Order = new Queue<(ulong, float)>(64);

	public static void Record(ulong uniqueId)
	{
		if (uniqueId != 0L)
		{
			float unscaledTime = Time.unscaledTime;
			Purge(unscaledTime);
			if (s_Pending.Count >= 4096)
			{
				Clear();
			}
			s_Pending.set_Item(uniqueId, unscaledTime);
			s_Order.Enqueue((uniqueId, unscaledTime));
		}
	}

	public static bool Consume(ulong uniqueId)
	{
		if (uniqueId == 0L)
		{
			return false;
		}
		Purge(Time.unscaledTime);
		return s_Pending.Remove(uniqueId);
	}

	public static void Clear()
	{
		s_Pending.Clear();
		s_Order.Clear();
	}

	private static void Purge(float now)
	{
		while (s_Order.Count > 0)
		{
			(ulong, float) tuple = s_Order.Peek();
			if (!(now - tuple.Item2 <= 5f))
			{
				s_Order.Dequeue();
				if (s_Pending.TryGetValue(tuple.Item1, out var value) && value == tuple.Item2)
				{
					s_Pending.Remove(tuple.Item1);
				}
				continue;
			}
			break;
		}
	}
}
