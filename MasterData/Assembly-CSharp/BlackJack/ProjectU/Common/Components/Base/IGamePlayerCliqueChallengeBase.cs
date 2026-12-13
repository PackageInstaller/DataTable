using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCliqueChallengeBase
{
	bool _0024iOD(int _1, out int _1, out bool _1);

	bool _0024IOD(CliqueChallengeEventInfo _1, out int _1);

	bool _0024jOD(List<CliqueChallengeEventInfo> _1, out int _1);

	bool _0024fOD(int _1, int _1, out int _1);

	bool _0024FOD(List<CliqueChallengeCliqueType> _1, int _1, out int _1);

	bool _0024gOD(out int _1);

	void _0024sUd(int _1, int _1, out bool _1, out List<BagItem> _1);

	int _0024GOD(CliqueChallengeCliqueType _1, bool _1);

	bool _0024hOD(int _1, List<int> _1, out int _1);

	bool _0024HOD(int _1, List<int> _1, out int _1);

	int _0024JOD(int _1);

	bool _0024kOD(int _1, IList<int> _1, out int _1);

	int _0024KOD(int _1, IList<int> _1);

	void _0024lOD();

	void _0024LOD(int _1);

	ICliqueChallenge _0024mOD();

	int _0024MOD();

	int _0024nOD();

	int _0024NOD();

	int _0024oOD();

	ConfigDataCliqueChallengeSMatchInfo _0024OOD();

	int _0024pOD(CliqueChallengeCliqueType _1);

	int _0024POD(CliqueChallengeCliqueType _1, int _1);

	bool _0024qOD(int _1, int _1, int _1, out int _1);

	List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024QOD();

	bool _0024rOD(int _1, int _1, out int _1);

	int _0024ROD();

	bool _0024sOD(CliqueChallengeCliqueType _1);

	bool _0024SOD(CliqueChallengeCliqueType _1);
}
