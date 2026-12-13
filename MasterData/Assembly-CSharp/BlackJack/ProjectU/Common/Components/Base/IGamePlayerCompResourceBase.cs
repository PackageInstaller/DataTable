using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompResourceBase : IGamePlayerComp, IGamePlayerResourceBase
{
	event Action<int, bool> MonthCardValidEvent;

	void _0024LKe(int _1, DateTime _1);

	void _0024mKe(int _1);

	int _0024MKe(MonthCardEffectType _1, int _1);

	int _0024nKe(int _1);
}
