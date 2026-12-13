using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOldWorldClassicBase : IGamePlayerComp, IGamePlayerOldWorldClassicBase
{
	event Action<GameFunctionType> EventOnWeeklyTreasureBoxGet;

	bool _0024AIe(GameFunctionType _1);

	void _0024bIe(GameFunctionType _1);
}
