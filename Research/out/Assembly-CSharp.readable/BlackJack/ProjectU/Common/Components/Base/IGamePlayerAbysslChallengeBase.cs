using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerAbysslChallengeBase
{
	bool _0024tGD();

	T _0024TGD<T>(int p1) where T : IAbysslChallengeLevelBase;

	IEnumerable<T> _0024uGD<T>() where T : IAbysslChallengeLevelBase;

	int _0024UGD();

	int _0024vGD();

	void _0024yGD(AbysslChallengeOpenLevelInfo p1);

	bool _0024YGD(int p1, out int p2);

	bool _0024zGD(int p1, out int p2);

	void _0024ZGD(int p1);

	void _0024ahD(int p1, BattleRecord p2, BattleResultStatInfo p3);

	bool _0024AhD(int p1, int p2, out int p3);

	void _0024bhD(int p1, int p2);

	void _0024ehD(AbyssChallengeRoundGlobalInfo p1);

	AbyssChallengeRoundInfo _0024EhD();

	int _0024ghD();

	int _0024GhD(bool p1);

	bool _0024fhD(int p1, bool p2, out int p3);

	bool _0024FhD(int p1, int p2, int p3, out int p4);

	IEnumerable<int> _0024ihD();

	int _0024HhD(int p1);

	bool _0024IhD(int p1, out int p2);

	bool _0024khD(int p1, int p2, out int p3);

	WeekDropInfo _0024jhD(ConfigDataAbysslChallengeSweepInfo p1, DateTime p2);

	int _0024JhD();
}
