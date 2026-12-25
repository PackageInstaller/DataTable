using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerMotseTheoryBase
{
	int _0024fAe(int p1);

	int _0024FAe(int p1);

	int _0024gAe(int p1);

	int _0024GAe(int p1);

	List<MoziBossUnitUnlockInfo> _0024hAe(int p1);

	IEnumerable<int> _0024HAe(int p1);

	IEnumerable<int> _0024iAe(int p1);

	bool _0024IAe(int p1);

	bool _0024jAe(int p1, out int p2);

	void _0024JAe(int p1);

	void _0024kAe(int p1, bool p2, List<int> p3);

	bool _0024KAe(int p1, out int p2);

	void _0024lAe(int p1);

	void _0024LAe(int p1, bool p2, BattleResultStatInfo p3, int p4);

	bool _0024mAe(int p1, out int p2);

	bool _0024MAe(int p1, int p2);

	void _0024nAe(int p1);

	bool _0024NAe(int p1, out int p2);

	bool _0024oAe(int p1, int p2);

	void _0024OAe(int p1);

	int _0024pAe(int p1);

	bool _0024PAe(int p1);

	IEnumerable<ConfigDataMoziBossRecommendCharacterInfo> _0024qAe(int p1);
}
