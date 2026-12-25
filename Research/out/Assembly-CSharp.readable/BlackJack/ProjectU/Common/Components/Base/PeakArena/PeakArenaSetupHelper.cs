using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.PeakArena;

public static class PeakArenaSetupHelper
{
	public static bool _0024Pxc(IEnumerable<int> p1, IEnumerable<int> p2, out int p3)
	{
		p3 = 0;
		ConfigDataPeakArenaSetupInfo setupConfig = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSetupInfo().FirstOrDefault().Value;
		if (setupConfig == null)
		{
			return true;
		}
		if (p1 != null && p1.Any((int item) => setupConfig.BoxExclusiveCharIds.Contains(item)))
		{
			p3 = 8974;
			return false;
		}
		if (p2 != null && p2.Any((int item) => setupConfig.BoxExclusiveReinforceIds.Contains(item)))
		{
			p3 = 8974;
			return false;
		}
		return true;
	}
}
