using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public interface IGamePlayerFixedStore : IGamePlayerFixedStoreBase
{
	bool _0024uRd(FixedStore _1, FixedStoreItem _1, int _1, out int _1);

	bool _0024URd(int _1, int _1, int _1, DateTime _1, out int _1);
}
