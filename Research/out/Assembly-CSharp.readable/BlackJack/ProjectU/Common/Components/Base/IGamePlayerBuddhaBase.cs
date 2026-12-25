using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBuddhaBase
{
	bool _0024LLD(int p1, int p2, out int p3);

	void _0024mLD(int p1, int p2);

	bool _0024MLD(int p1, List<int> p2, List<int> p3, out int p4);

	void _0024nLD(int p1, List<int> p2, List<int> p3);

	void _0024NLD(int p1, bool p2, BattleResultStatInfo p3, int p4);

	ILBOperationalActivityBase _0024uLD(int p1);

	int _0024ULD(int p1);

	List<int> _0024wLD(int p1);

	List<int> _0024WLD(int p1);

	int _0024sLD(int p1);

	int _0024rLD(int p1);

	int _0024RLD(int p1);

	int _0024PLD(int p1);

	BuddhaUnitInfo _0024qLD(int p1);

	BuddhaLevelInfo _0024QLD(int p1);

	bool _0024tLD(int p1, out int p2);

	BuddhaHighestInfo _0024TLD(OldRegionCopyBattleType p1);
}
