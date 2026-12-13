using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompResourceBase : IGamePlayerComp, IGamePlayerResourceBase
{
	event Action<int, bool> MonthCardValidEvent;

	void _0024Zee(int _1, DateTime _1);

	void _0024aEe(int _1);

	int _0024AEe(MonthCardEffectType _1, int _1);

	int _0024bEe(int _1);
}
