using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ICliqueChallengeDataContainerBase
{
	CliqueChallenge _0024Ixe();

	CliqueChallengeSparringMatchInfo _0024jxe(int p1, bool p2);

	void _0024Jxe(int p1, int p2, int p3);

	void _0024kxe(int p1, IEnumerable<int> p2, DateTime p3);

	void _0024Kxe(int p1, int p2);

	CliqueChallengeSMatchChallengeInfo _0024lxe(int p1, bool p2);

	void _0024Lxe(int p1, int p2, int p3);

	DateTime _0024mxe(CliqueChallengeCliqueType p1, DateTime p2, int p3, int p4);

	CliqueChallengeCollectLimitOpenInfo _0024Mxe(CliqueChallengeCliqueType p1);
}
