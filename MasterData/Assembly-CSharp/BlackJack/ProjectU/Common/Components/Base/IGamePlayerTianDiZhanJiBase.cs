using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTianDiZhanJiBase
{
	TianDiZhanJiEntryInfo _0024yCe(int p1);

	TianDiZhanJiChallengeLevelInfo _0024YCe(int p1);

	IEnumerable<int> _0024zCe();

	bool _0024ZCe(int p1, int p2, IEnumerable<int> p3, out int p4);

	bool _0024ade(int p1, out int p2);
}
