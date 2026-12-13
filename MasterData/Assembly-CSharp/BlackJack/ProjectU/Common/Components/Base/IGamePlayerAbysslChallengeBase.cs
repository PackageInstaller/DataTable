using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerAbysslChallengeBase
{
	bool _0024SAD();

	T _0024tAD<T>(int _1) where T : IAbysslChallengeLevelBase;

	IEnumerable<T> _0024TAD<T>() where T : IAbysslChallengeLevelBase;

	int _0024uAD();

	int _0024UAD();

	void _0024XAD(AbysslChallengeOpenLevelInfo _1);

	bool _0024yAD(int _1, out int _1);

	bool _0024YAD(int _1, out int _1);

	void _0024zAD(int _1);

	void _0024ZAD(int _1, BattleRecord _1, BattleResultStatInfo _1);

	bool _0024abD(int _1, int _1, out int _1);

	void _0024AbD(int _1, int _1);

	void _0024DbD(AbyssChallengeRoundGlobalInfo _1);

	AbyssChallengeRoundInfo _0024ebD();

	int _0024FbD();

	int _0024gbD(bool _1);

	bool _0024EbD(int _1, bool _1, out int _1);

	bool _0024fbD(int _1, int _1, int _1, out int _1);

	IEnumerable<int> _0024HbD();

	int _0024hbD(int _1);

	bool _0024ibD(int _1, out int _1);

	bool _0024JbD(int _1, int _1, out int _1);

	WeekDropInfo _0024IbD(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1);

	int _0024jbD();
}
