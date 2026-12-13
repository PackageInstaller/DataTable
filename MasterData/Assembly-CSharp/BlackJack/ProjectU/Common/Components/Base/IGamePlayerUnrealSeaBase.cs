using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerUnrealSeaBase
{
	bool _0024wTD(int _1, out int _1);

	bool _0024WTD(int _1);

	bool _0024xTD(int _1);

	bool _0024XTD(int _1);

	bool _0024yTD(int _1, int _1, out int _1);

	bool _0024YTD(int _1, int _1, out int _1);

	IEnumerable<int> _0024ZTD(int _1);

	void _0024auD(int _1, int _1);

	void _0024AuD(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1);

	void _0024buD(int _1);

	void _0024BuD(int _1);

	bool _0024cuD(int _1);

	void _0024CuD(int _1);

	int _0024duD(int _1);

	bool _0024DuD(int _1, int _1, out int _1);

	void _0024euD(int _1);

	bool _0024EuD(int _1, int _1, out int _1);

	bool _0024fuD(int _1, int _1, out int _1);

	bool _0024FuD(int _1, int _1, out int _1);

	bool _0024huD(int _1, out bool _1, out bool _1);

	bool _0024HuD(int _1);

	bool _0024iuD(int _1);

	Dictionary<LineSectionInfo, bool> _0024guD(int _1);

	bool _0024GuD(UnrealSeaLineSectionType _1, int _1);

	bool _0024zTD(int _1, int _1, out int _1);
}
