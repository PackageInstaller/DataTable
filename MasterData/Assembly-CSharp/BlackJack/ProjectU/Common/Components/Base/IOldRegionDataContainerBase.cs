using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IOldRegionDataContainerBase
{
	bool _0024owe(int _1);

	int _0024Owe(int _1);

	int _0024pwe(IEnumerable<int> _1);

	void _0024Pwe(int _1, int _1);

	int _0024qwe(int _1);

	void _0024Qwe(int _1, int _1);

	void _0024rwe();

	OldRegionHighestInfo _0024Rwe(OldRegionCopyBattleType _1);

	void _0024swe(OldRegionCopyBattleType _1, int _1);

	void _0024Swe(OldRegionCopyBattleType _1, IEnumerable<int> _1);

	bool _0024twe();

	void _0024Twe(bool _1);

	IEnumerable<OldRegionLevelInfo> _0024uwe();
}
