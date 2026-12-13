using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IAbysslChallengeDataContainerBase
{
	T _0024tle<T>(int _1) where T : IAbysslChallengeLevelBase;

	IEnumerable<T> _0024Tle<T>() where T : IAbysslChallengeLevelBase;

	int _0024ule();

	void _0024Ule(int _1);

	AbyssChallengeRoundInfo _0024vle();

	void _0024Vle(AbyssChallengeRoundInfo _1);

	void _0024wle();

	void _0024Wle();

	void _0024xle();

	void _0024Xle(IEnumerable<int> _1);

	IEnumerable<int> _0024yle();

	void _0024Yle(IEnumerable<CharSimpleInfo> _1);

	void _0024zle(int _1, int _1);

	int _0024Zle();

	void _0024aLe(int _1, IEnumerable<CharSimpleInfo> _1, List<PlayerTeamBattleFormationInfo.ReInforceItem> _1);

	int _0024ALe();

	void _0024bLe(int _1, bool _1);

	void _0024BLe(int _1);

	void _0024cLe();

	void _0024CLe(int _1);

	void _0024dLe(DateTime _1);

	void _0024DLe(Dictionary<int, int> _1);

	Dictionary<int, int> _0024eLe();
}
