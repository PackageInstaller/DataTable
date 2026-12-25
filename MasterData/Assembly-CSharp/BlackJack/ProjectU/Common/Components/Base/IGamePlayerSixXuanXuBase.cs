using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerSixXuanXuBase
{
	bool _0024Ufe(int p1, out int p2);

	bool _0024vfe(int p1, IEnumerable<int> p2, out int p3);

	bool _0024Vfe(int p1, int p2, out int p3);

	bool _0024wfe(int p1, int p2, out int p3);

	bool _0024Wfe(int p1, int p2, out int p3);

	ConfigDataSixXuanXuEntryInfo _0024xfe(int p1);

	bool _0024Xfe(int p1, SixXuanXuCondition p2);

	bool _0024yfe(int p1, IEnumerable<SixXuanXuCondition> p2);

	SixXuanXuEntryInfo _0024Yfe(int p1);

	void _0024zfe(int p1);

	void _0024Zfe(int p1, int p2);
}
