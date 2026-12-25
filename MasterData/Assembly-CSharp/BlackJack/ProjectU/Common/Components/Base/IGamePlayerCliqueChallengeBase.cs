using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCliqueChallengeBase
{
	bool _0024kPD(int p1, out int p2, out bool p3);

	bool _0024KPD(CliqueChallengeEventInfo p1, out int p2);

	bool _0024lPD(List<CliqueChallengeEventInfo> p1, out int p2);

	bool _0024hPD(int p1, int p2, out int p3);

	bool _0024HPD(List<CliqueChallengeCliqueType> p1, int p2, out int p3);

	bool _0024iPD(out int p1);

	void _0024uVd(int p1, int p2, out bool p3, out List<BagItem> p4);

	int _0024IPD(CliqueChallengeCliqueType p1, bool p2);

	bool _0024jPD(int p1, List<int> p2, out int p3);

	bool _0024JPD(int p1, List<int> p2, out int p3);

	int _0024LPD(int p1);

	bool _0024mPD(int p1, IList<int> p2, out int p3);

	int _0024MPD(int p1, IList<int> p2);

	void _0024nPD();

	void _0024NPD(int p1);

	ICliqueChallenge _0024oPD();

	int _0024OPD();

	int _0024pPD();

	int _0024PPD();

	int _0024qPD();

	ConfigDataCliqueChallengeSMatchInfo _0024QPD();

	int _0024rPD(CliqueChallengeCliqueType p1);

	int _0024RPD(CliqueChallengeCliqueType p1, int p2);

	bool _0024sPD(int p1, int p2, int p3, out int p4);

	List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024SPD();

	bool _0024tPD(int p1, int p2, out int p3);

	int _0024TPD();

	bool _0024uPD(CliqueChallengeCliqueType p1);

	bool _0024UPD(CliqueChallengeCliqueType p1);
}
