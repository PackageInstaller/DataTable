using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IOldRegionDataContainerBase
{
	bool _0024neE(int p1);

	int _0024NeE(int p1);

	int _0024oeE(IEnumerable<int> p1);

	void _0024OeE(int p1, int p2);

	int _0024peE(int p1);

	void _0024PeE(int p1, int p2);

	void _0024qeE();

	OldRegionHighestInfo _0024QeE(OldRegionCopyBattleType p1);

	void _0024reE(OldRegionCopyBattleType p1, int p2);

	void _0024ReE(OldRegionCopyBattleType p1, IEnumerable<int> p2);

	bool _0024seE();

	void _0024SeE(bool p1);

	IEnumerable<OldRegionLevelInfo> _0024teE();
}
