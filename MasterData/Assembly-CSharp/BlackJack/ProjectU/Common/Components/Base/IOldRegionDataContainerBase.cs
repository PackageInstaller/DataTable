using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IOldRegionDataContainerBase
{
	bool _0024WCE(int _1);

	int _0024xCE(int _1);

	int _0024XCE(IEnumerable<int> _1);

	void _0024yCE(int _1, int _1);

	int _0024YCE(int _1);

	void _0024zCE(int _1, int _1);

	void _0024ZCE();

	OldRegionHighestInfo _0024adE(OldRegionCopyBattleType _1);

	void _0024AdE(OldRegionCopyBattleType _1, int _1);

	void _0024bdE(OldRegionCopyBattleType _1, IEnumerable<int> _1);

	bool _0024BdE();

	void _0024cdE(bool _1);

	IEnumerable<OldRegionLevelInfo> _0024CdE();
}
