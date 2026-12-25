using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBasicCtx : IGamePlayerBasicCtxBase
{
	void _0024NUd(int p1);

	void _0024nUd(string p1, bool p2);

	void _0024oUd(int p1, int p2, DateTime p3, bool p4);

	void _0024OUd(CurrencyType p1, long p2);
}
