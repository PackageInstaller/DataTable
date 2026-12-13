using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerPrestigeBase
{
	int _0024ixD(DistrictType _1);

	PrestigeLevel _0024IxD(DistrictType _1);

	bool _0024jxD(DistrictType _1);

	IEnumerable<DistrictPrestigeInfo> _0024JxD();
}
