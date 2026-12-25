using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompPrestigeBase : IGamePlayerComp, IGamePlayerPrestigeBase
{
	event Action<DistrictType, PrestigeLevel> EventOnPrestigeLevelUp;

	event Action<DistrictType> EventOnDistrictOpen;

	event Action<DistrictType> EventOnDistrictClosed;

	bool _0024KLe(DistrictType p1, int p2, GameFunctionType p3, string p4 = null);
}
