using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerWuDaoCupBase
{
	bool _0024cRe(int p1, out int p2);

	bool _0024CRe(int p1, int p2, out int p3);

	bool _0024dRe(int p1, int p2, out int p3);

	bool _0024DRe(int p1, out int p2);

	bool _0024eRe(int p1, int p2, int p3, out int p4);

	List<int> _0024ERe(int p1);

	bool _0024fRe(int p1, int p2, int p3);

	ConfigDataWuDaoCupEntryInfo _0024FRe(int p1);
}
