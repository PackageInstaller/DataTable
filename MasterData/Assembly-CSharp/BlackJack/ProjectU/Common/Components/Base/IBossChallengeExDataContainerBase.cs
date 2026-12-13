using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBossChallengeExDataContainerBase
{
	BossChallengeExEntryInfo _0024YTe(int _1);

	IEnumerable<BossChallengeExEntryInfo> _0024zTe();

	void _0024ZTe(int _1, BossChallengeExResultInfo _1, bool _1);

	BossChallengeExLevelInfo _0024aue(int _1, int _1);

	bool _0024Aue(int _1, int _1);

	void _0024bue(int _1, int _1, int? _1 = null, IEnumerable<CharSimpleInfo> _1 = null);

	void _0024Bue(int _1, int _1);

	List<int> _0024cue(int _1, List<int> _1);

	void _0024Cue(int _1, int _1 = 1);

	void _0024due();

	List<int> _0024Due(ActorSign _1, int _1 = -1);

	List<int> _0024eue(ActorSign _1, int _1);

	void _0024Eue(ActorSign _1, int _1, bool _1, bool _1, List<int> _1);

	void _0024fue(ActorSign _1, int _1, List<int> _1);

	void _0024Fue(ActorSign _1, List<int> _1);
}
