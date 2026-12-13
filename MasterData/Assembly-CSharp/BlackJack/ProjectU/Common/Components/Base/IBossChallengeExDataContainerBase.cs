using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBossChallengeExDataContainerBase
{
	BossChallengeExEntryInfo _0024ENe(int _1);

	IEnumerable<BossChallengeExEntryInfo> _0024fNe();

	void _0024FNe(int _1, BossChallengeExResultInfo _1, bool _1);

	BossChallengeExLevelInfo _0024gNe(int _1, int _1);

	bool _0024GNe(int _1, int _1);

	void _0024hNe(int _1, int _1, int? _1 = null, IEnumerable<CharSimpleInfo> _1 = null);

	void _0024HNe(int _1, int _1);

	List<int> _0024iNe(int _1, List<int> _1);

	void _0024INe(int _1, int _1 = 1);

	void _0024jNe();

	List<int> _0024JNe(ActorSign _1, int _1 = -1);

	List<int> _0024kNe(ActorSign _1, int _1);

	void _0024KNe(ActorSign _1, int _1, bool _1, bool _1, List<int> _1);

	void _0024lNe(ActorSign _1, int _1, List<int> _1);

	void _0024LNe(ActorSign _1, List<int> _1);
}
