using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerCompBattleBase : IGamePlayerComp, IGamePlayerBattleBase
{
	void _0024Ufd(int _1);

	void _0024vfd(int _1);

	void _0024Vfd(int _1, bool _1);

	void _0024xfd(int _1);

	void _0024Xfd(int _1);

	bool _0024yfd();

	void _0024zfd(bool _1);

	bool _0024Zfd();

	void _0024nfd();

	List<int> _0024wfd(int _1);

	List<int> _0024Yfd(int _1);

	void _0024aFd(BattleType _1, BattleRecord _1, BattleStatisticsInfo _1, BattleResultExtraInfo _1 = null);

	FriendAidRewardInfo _0024bFd();

	FriendAidBattleInfo _0024lfd();

	void _0024Lfd();

	void _0024mfd();

	void _0024gFd(ICustomizedProviderForBattle _1);

	ICustomizedProviderForBattle _0024GFd(BattleType _1);

	void _0024hFd(ISouShenProviderForBattle _1);

	void _0024iFd(ICustomizedFaBaoProviderForBattle _1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024fFd(BattleRecord _1);

	void _0024FFd(BattleResultStatInfo _1, int _1);
}
