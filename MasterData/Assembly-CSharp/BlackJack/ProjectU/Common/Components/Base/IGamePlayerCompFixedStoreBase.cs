using System;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompFixedStoreBase : IGamePlayerComp, IGamePlayerFixedStoreBase
{
	bool _0024FvD(FixedStore p1, FixedStoreItem p2, int p3, DateTime p4, out int p5);

	void _0024gvD();
}
