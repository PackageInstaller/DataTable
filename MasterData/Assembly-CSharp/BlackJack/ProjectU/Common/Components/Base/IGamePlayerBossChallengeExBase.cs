using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerBossChallengeExBase
{
	bool _0024flD(int p1, out int p2);

	void _0024FlD(int p1);

	bool _0024glD(int p1, out int p2);

	void _0024GlD(int p1);

	void _0024ZUd(bool p1, int p2, bool p3, BattleResultStatInfo p4);

	void _0024HlD(int p1);

	BossChallengeExEntryInfo _0024ilD(int p1);

	BossChallengeExResultScoreInfo _0024hlD(int p1, bool p2);

	bool _0024IlD(int p1, bool p2, bool p3, List<int> p4, out int p5);

	IEnumerable<int> _0024jlD(int p1);
}
