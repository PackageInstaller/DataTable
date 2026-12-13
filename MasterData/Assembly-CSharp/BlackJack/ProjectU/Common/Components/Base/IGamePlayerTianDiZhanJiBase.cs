using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerTianDiZhanJiBase
{
	TianDiZhanJiEntryInfo _0024wBe(int _1);

	TianDiZhanJiChallengeLevelInfo _0024WBe(int _1);

	IEnumerable<int> _0024xBe();

	bool _0024XBe(int _1, int _1, IEnumerable<int> _1, out int _1);

	bool _0024yBe(int _1, out int _1);
}
