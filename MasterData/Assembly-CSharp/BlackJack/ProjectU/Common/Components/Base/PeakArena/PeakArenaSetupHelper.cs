using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base.PeakArena;

public static class PeakArenaSetupHelper
{
	public static bool _0024Uwc(IEnumerable<int> _1, IEnumerable<int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataPeakArenaSetupInfo setupConfig = ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSetupInfo().FirstOrDefault().Value;
		if (setupConfig == null)
		{
			return true;
		}
		if (_1 != null && _1.Any((int item) => setupConfig.BoxExclusiveCharIds.Contains(item)))
		{
			_1 = 8974;
			return false;
		}
		if (_1 != null && _1.Any((int item) => setupConfig.BoxExclusiveReinforceIds.Contains(item)))
		{
			_1 = 8974;
			return false;
		}
		return true;
	}
}
