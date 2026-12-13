using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ITianDiZhanJiDataContainerBase
{
	TianDiZhanJiEntryInfo _0024idE(int _1);

	TianDiZhanJiChallengeLevelInfo _0024IdE(int _1);

	void _0024jdE(TianDiZhanJiChallengeLevelInfo _1);

	void _0024JdE(IEnumerable<int> _1);

	IEnumerable<int> _0024kdE();

	void _0024KdE(TianDiZhanJiEntryInfo _1);

	HashSet<int> _0024ldE();

	void _0024LdE(int _1);
}
