using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerAbysslChallengeBase
{
	bool _0024rFD();

	T _0024RFD<T>(int _1) where T : IAbysslChallengeLevelBase;

	IEnumerable<T> _0024sFD<T>() where T : IAbysslChallengeLevelBase;

	int _0024SFD();

	int _0024tFD();

	void _0024wFD(AbysslChallengeOpenLevelInfo _1);

	bool _0024WFD(int _1, out int _1);

	bool _0024xFD(int _1, out int _1);

	void _0024XFD(int _1);

	void _0024yFD(int _1, BattleRecord _1, BattleResultStatInfo _1);

	bool _0024YFD(int _1, int _1, out int _1);

	void _0024zFD(int _1, int _1);

	void _0024cgD(AbyssChallengeRoundGlobalInfo _1);

	AbyssChallengeRoundInfo _0024CgD();

	int _0024egD();

	int _0024EgD(bool _1);

	bool _0024dgD(int _1, bool _1, out int _1);

	bool _0024DgD(int _1, int _1, int _1, out int _1);

	IEnumerable<int> _0024ggD();

	int _0024FgD(int _1);

	bool _0024GgD(int _1, out int _1);

	bool _0024igD(int _1, int _1, out int _1);

	WeekDropInfo _0024hgD(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1);

	int _0024HgD();
}
