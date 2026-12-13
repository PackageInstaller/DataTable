using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCliqueChallengeBase
{
	bool _0024sjD(int _1, out int _1, out bool _1);

	bool _0024SjD(CliqueChallengeEventInfo _1, out int _1);

	bool _0024tjD(List<CliqueChallengeEventInfo> _1, out int _1);

	bool _0024pjD(int _1, int _1, out int _1);

	bool _0024PjD(List<CliqueChallengeCliqueType> _1, int _1, out int _1);

	bool _0024qjD(out int _1);

	void _0024oqd(int _1, int _1, out bool _1, out List<BagItem> _1);

	int _0024QjD(CliqueChallengeCliqueType _1, bool _1);

	bool _0024rjD(int _1, List<int> _1, out int _1);

	bool _0024RjD(int _1, List<int> _1, out int _1);

	int _0024TjD(int _1);

	bool _0024ujD(int _1, IList<int> _1, out int _1);

	int _0024UjD(int _1, IList<int> _1);

	void _0024vjD();

	void _0024VjD(int _1);

	ICliqueChallenge _0024wjD();

	int _0024WjD();

	int _0024xjD();

	int _0024XjD();

	int _0024yjD();

	ConfigDataCliqueChallengeSMatchInfo _0024YjD();

	int _0024zjD(CliqueChallengeCliqueType _1);

	int _0024ZjD(CliqueChallengeCliqueType _1, int _1);

	bool _0024aJD(int _1, int _1, int _1, out int _1);

	List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024AJD();

	bool _0024bJD(int _1, int _1, out int _1);

	int _0024BJD();

	bool _0024cJD(CliqueChallengeCliqueType _1);

	bool _0024CJD(CliqueChallengeCliqueType _1);
}
