using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOldWorldClassicBase : IGamePlayerComp, IGamePlayerOldWorldClassicBase
{
	event Action<GameFunctionType> EventOnWeeklyTreasureBoxGet;

	bool _0024Oce(GameFunctionType _1);

	void _0024pce(GameFunctionType _1);
}
