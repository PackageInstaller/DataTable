using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IBossChallengeExDataContainerBase
{
	BossChallengeExEntryInfo _0024Nve(int p1);

	IEnumerable<BossChallengeExEntryInfo> _0024ove();

	void _0024Ove(int p1, BossChallengeExResultInfo p2, bool p3);

	BossChallengeExLevelInfo _0024pve(int p1, int p2);

	bool _0024Pve(int p1, int p2);

	void _0024qve(int p1, int p2, int? p3 = null, IEnumerable<CharSimpleInfo> p4 = null);

	void _0024Qve(int p1, int p2);

	List<int> _0024rve(int p1, List<int> p2);

	void _0024Rve(int p1, int p2 = 1);

	void _0024sve();

	List<int> _0024Sve(ActorSign p1, int p2 = -1);

	List<int> _0024tve(ActorSign p1, int p2);

	void _0024Tve(ActorSign p1, int p2, bool p3, bool p4, List<int> p5);

	void _0024uve(ActorSign p1, int p2, List<int> p3);

	void _0024Uve(ActorSign p1, List<int> p2);
}
