using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompResourceBase : IGamePlayerComp, IGamePlayerResourceBase
{
	event Action<int, bool> MonthCardValidEvent;

	void _0024Ame(int p1, DateTime p2);

	void _0024bme(int p1);

	int _0024Bme(MonthCardEffectType p1, int p2);

	int _0024cme(int p1);
}
