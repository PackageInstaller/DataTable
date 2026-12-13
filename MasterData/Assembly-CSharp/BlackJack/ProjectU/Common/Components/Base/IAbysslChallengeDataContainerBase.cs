using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IAbysslChallengeDataContainerBase
{
	T _0024nRe<T>(int _1) where T : IAbysslChallengeLevelBase;

	IEnumerable<T> _0024NRe<T>() where T : IAbysslChallengeLevelBase;

	int _0024oRe();

	void _0024ORe(int _1);

	AbyssChallengeRoundInfo _0024pRe();

	void _0024PRe(AbyssChallengeRoundInfo _1);

	void _0024qRe();

	void _0024QRe();

	void _0024rRe();

	void _0024RRe(IEnumerable<int> _1);

	IEnumerable<int> _0024sRe();

	void _0024SRe(IEnumerable<CharSimpleInfo> _1);

	void _0024tRe(int _1, int _1);

	int _0024TRe();

	void _0024uRe(int _1, IEnumerable<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	int _0024URe();

	void _0024vRe(int _1, bool _1);

	void _0024VRe(int _1);

	void _0024wRe();

	void _0024WRe(int _1);

	void _0024xRe(DateTime _1);

	void _0024XRe(Dictionary<int, int> _1);

	Dictionary<int, int> _0024yRe();
}
