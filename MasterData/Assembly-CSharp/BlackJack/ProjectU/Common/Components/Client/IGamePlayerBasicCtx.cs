using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBasicCtx : IGamePlayerBasicCtxBase
{
	void _0024LTd(int _1);

	void _0024lTd(string _1, bool _1);

	void _0024mTd(int _1, int _1, DateTime _1, bool _1);

	void _0024MTd(CurrencyType _1, long _1);
}
