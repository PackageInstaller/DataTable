using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface ICliqueChallengeDataContainerBase
{
	CliqueChallenge _0024TVe();

	CliqueChallengeSparringMatchInfo _0024uVe(int _1, bool _1);

	void _0024UVe(int _1, int _1, int _1);

	void _0024vVe(int _1, IEnumerable<int> _1, DateTime _1);

	void _0024VVe(int _1, int _1);

	CliqueChallengeSMatchChallengeInfo _0024wVe(int _1, bool _1);

	void _0024WVe(int _1, int _1, int _1);

	DateTime _0024xVe(CliqueChallengeCliqueType _1, DateTime _1, int _1, int _1);

	CliqueChallengeCollectLimitOpenInfo _0024XVe(CliqueChallengeCliqueType _1);
}
