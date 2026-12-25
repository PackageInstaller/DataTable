using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOldWorldClassicBase : IGamePlayerComp, IGamePlayerOldWorldClassicBase
{
	event Action<GameFunctionType> EventOnWeeklyTreasureBoxGet;

	bool _0024PJe(GameFunctionType p1);

	void _0024qJe(GameFunctionType p1);
}
