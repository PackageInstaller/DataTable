using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextCompare : IComparer<DamageText>
{
	public int Compare(DamageText x, DamageText y)
	{
		if (x.priority != y.priority)
		{
			return y.priority.CompareTo(x.priority);
		}
		return x.objIndex.CompareTo(y.objIndex);
	}
}
