using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IAbysslChallengeDataContainerBase
{
	T _0024cte<T>(int p1) where T : IAbysslChallengeLevelBase;

	IEnumerable<T> _0024Cte<T>() where T : IAbysslChallengeLevelBase;

	int _0024dte();

	void _0024Dte(int p1);

	AbyssChallengeRoundInfo _0024ete();

	void _0024Ete(AbyssChallengeRoundInfo p1);

	void _0024fte();

	void _0024Fte();

	void _0024gte();

	void _0024Gte(IEnumerable<int> p1);

	IEnumerable<int> _0024hte();

	void _0024Hte(IEnumerable<CharSimpleInfo> p1);

	void _0024ite(int p1, int p2);

	int _0024Ite();

	void _0024jte(int p1, IEnumerable<CharSimpleInfo> p2, List<PlayerTeamBattleFormationInfo.ReInforceItem> p3);

	int _0024Jte();

	void _0024kte(int p1, bool p2);

	void _0024Kte(int p1);

	void _0024lte();

	void _0024Lte(int p1);

	void _0024mte(DateTime p1);

	void _0024Mte(Dictionary<int, int> p1);

	Dictionary<int, int> _0024nte();
}
