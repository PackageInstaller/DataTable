using System;

namespace Lens.Gameplay.Modules.BigWorld;

public class EffectHiddenData
{
	private const int kTypeCount = 8;

	private readonly int[] m_counts = new int[8];

	public EEffectHiddenType activeMask { get; private set; }

	public int this[EEffectHiddenType type]
	{
		get
		{
			int num = SingleBitIndex(type);
			if (num < 0)
			{
				return 0;
			}
			return m_counts[num];
		}
		set
		{
			int num = SingleBitIndex(type);
			if (num >= 0)
			{
				m_counts[num] = value;
				if (value > 0)
				{
					activeMask |= type;
				}
				else
				{
					activeMask &= ~type;
				}
			}
		}
	}

	public bool IsAnyActive(EEffectHiddenType group)
	{
		return (activeMask & group) != 0;
	}

	public void Clear()
	{
		Array.Clear(m_counts, 0, 8);
		activeMask = EEffectHiddenType.None;
	}

	public void ForEachActive(Action<EEffectHiddenType, int> callback)
	{
		for (int i = 0; i < 8; i++)
		{
			if (m_counts[i] > 0)
			{
				callback((EEffectHiddenType)(1 << i), m_counts[i]);
			}
		}
	}

	private static int SingleBitIndex(EEffectHiddenType type)
	{
		uint num = (uint)type;
		if (num == 0 || (num & (num - 1)) != 0)
		{
			return -1;
		}
		int num2 = 0;
		while ((num & 1) == 0)
		{
			num >>= 1;
			num2++;
		}
		if (num2 >= 8)
		{
			return -1;
		}
		return num2;
	}
}
