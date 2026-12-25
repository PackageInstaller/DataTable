using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IJiuRuProDataContainerBase
{
	void _0024DCE(int p1);

	void _0024eCE(int p1, int p2);

	JiuRuProEntryInfo _0024ECE(int p1);

	JiuRuProEntryInfo _0024fCE(int p1, DateTime p2, DateTime p3);

	void _0024FCE(int p1, List<int> p2);

	void _0024gCE(int p1, int p2, int p3, int p4);

	IEnumerable<JiuRuProEntryInfo> _0024GCE(DateTime p1);

	void _0024hCE(int p1);
}
