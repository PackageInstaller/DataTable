using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ICTriditionalStyleDataContainerBase
{
	IEnumerable<CTriditionalStyleEntryInfo> _0024SVe();

	CTriditionalStyleEntryInfo _0024tVe(int p1);

	void _0024TVe(int p1);

	CTriditionalStyleEntryInfo _0024uVe(int p1, DateTime p2);

	CTriditionalStyleLevelInfo _0024UVe(int p1, int p2, bool p3 = true);

	void _0024vVe(int p1, int p2);

	void _0024VVe(int p1, int p2);

	void _0024wVe(int p1, int p2, Dictionary<int, int> p3);

	bool _0024WVe(int p1, int p2, int p3);

	void _0024xVe(int p1, int p2);
}
