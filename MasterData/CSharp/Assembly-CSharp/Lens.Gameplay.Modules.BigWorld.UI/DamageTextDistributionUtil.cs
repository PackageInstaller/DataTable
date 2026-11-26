using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextDistributionUtil
{
	private static Dictionary<int, DamageTextDistribution> m_distribution = new Dictionary<int, DamageTextDistribution>(20);

	public static void Reset()
	{
		if (m_distribution == null)
		{
			return;
		}
		foreach (DamageTextDistribution value in m_distribution.Values)
		{
			ClassManager.Free(value);
		}
		m_distribution.Clear();
	}

	public static DamageTextDistribution GetDamageTextDistributionInfo(int damageTextId)
	{
		if (m_distribution.TryGetValue(damageTextId, out var value))
		{
			return value;
		}
		value = ClassManager.Get<DamageTextDistribution>();
		m_distribution.Add(damageTextId, value);
		return value;
	}
}
