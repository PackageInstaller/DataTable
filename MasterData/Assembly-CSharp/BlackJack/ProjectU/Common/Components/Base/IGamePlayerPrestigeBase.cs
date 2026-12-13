using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerPrestigeBase
{
	int _0024QRD(DistrictType _1);

	PrestigeLevel _0024rRD(DistrictType _1);

	bool _0024RRD(DistrictType _1);

	IEnumerable<DistrictPrestigeInfo> _0024sRD();
}
