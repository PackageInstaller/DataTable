using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ICliqueChallengeDataContainerBase
{
	CliqueChallenge _0024Zpe();

	CliqueChallengeSparringMatchInfo _0024aPe(int _1, bool _1);

	void _0024APe(int _1, int _1, int _1);

	void _0024bPe(int _1, IEnumerable<int> _1, DateTime _1);

	void _0024BPe(int _1, int _1);

	CliqueChallengeSMatchChallengeInfo _0024cPe(int _1, bool _1);

	void _0024CPe(int _1, int _1, int _1);

	DateTime _0024dPe(CliqueChallengeCliqueType _1, DateTime _1, int _1, int _1);

	CliqueChallengeCollectLimitOpenInfo _0024DPe(CliqueChallengeCliqueType _1);
}
