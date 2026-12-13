using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompPrestigeBase : IGamePlayerComp, IGamePlayerPrestigeBase
{
	event Action<DistrictType, PrestigeLevel> EventOnPrestigeLevelUp;

	event Action<DistrictType> EventOnDistrictOpen;

	event Action<DistrictType> EventOnDistrictClosed;

	bool _0024Vke(DistrictType _1, int _1, GameFunctionType _1, string _1 = null);
}
