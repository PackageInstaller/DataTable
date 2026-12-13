using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerCompBattleBase : IGamePlayerComp, IGamePlayerBattleBase
{
	void _0024WJd(int _1);

	void _0024xJd(int _1);

	void _0024XJd(int _1, bool _1);

	void _0024zJd(int _1);

	void _0024ZJd(int _1);

	bool _0024Akd();

	void _0024Bkd(bool _1);

	bool _0024ckd();

	void _0024pJd();

	List<int> _0024yJd(int _1);

	List<int> _0024bkd(int _1);

	void _0024Ckd(BattleType _1, BattleRecord _1, BattleStatisticsInfo _1, BattleResultExtraInfo _1 = null);

	FriendAidRewardInfo _0024Dkd();

	FriendAidBattleInfo _0024nJd();

	void _0024NJd();

	void _0024oJd();

	void _0024Ikd(ICustomizedProviderForBattle _1);

	ICustomizedProviderForBattle _0024jkd(BattleType _1);

	void _0024Jkd(ISouShenProviderForBattle _1);

	void _0024Kkd(ICustomizedFaBaoProviderForBattle _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024Hkd(BattleRecord _1);

	void _0024ikd(BattleResultStatInfo _1, int _1);
}
