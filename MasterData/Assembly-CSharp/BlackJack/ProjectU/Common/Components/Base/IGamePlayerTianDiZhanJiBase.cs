using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTianDiZhanJiBase
{
	TianDiZhanJiEntryInfo _0024EWD(int _1);

	TianDiZhanJiChallengeLevelInfo _0024fWD(int _1);

	IEnumerable<int> _0024FWD();

	bool _0024gWD(int _1, int _1, IEnumerable<int> _1, out int _1);

	bool _0024GWD(int _1, out int _1);
}
