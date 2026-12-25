using System;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerCompEventDispatcherBase : IGamePlayerComp, IGamePlayerEventDispatcherBase
{
	void _0024fpd(Action<int> p1);

	void _0024Fpd(Action<int> p1);

	void _0024gpd(Action<int> p1);

	void _0024Gpd(Action<int> p1);

	void _0024hpd(Action<int> p1);

	void _0024Hpd(Action<int> p1);
}
