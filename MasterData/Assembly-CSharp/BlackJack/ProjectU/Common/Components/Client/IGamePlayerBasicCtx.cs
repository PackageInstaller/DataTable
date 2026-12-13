using System;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerBasicCtx : IGamePlayerBasicCtxBase
{
	void _0024Hpd(int _1);

	void _0024hpd(string _1, bool _1);

	void _0024ipd(int _1, int _1, DateTime _1, bool _1);

	void _0024Ipd(CurrencyType _1, long _1);
}
