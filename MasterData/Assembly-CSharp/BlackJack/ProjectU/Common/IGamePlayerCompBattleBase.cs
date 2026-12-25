using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common;

public interface IGamePlayerCompBattleBase : IGamePlayerComp, IGamePlayerBattleBase
{
	void _0024YKd(int p1);

	void _0024zKd(int p1);

	void _0024ZKd(int p1, bool p2);

	void _0024bld(int p1);

	void _0024Bld(int p1);

	bool _0024cld(BattleType p1, out int p2, params int[] p3);

	bool _0024Cld();

	void _0024Dld(bool p1);

	bool _0024eld();

	void _0024rKd();

	List<int> _0024ald(int p1);

	List<int> _0024dld(int p1);

	void _0024Eld(BattleType p1, BattleRecord p2, BattleStatisticsInfo p3, BattleResultExtraInfo p4 = null);

	FriendAidRewardInfo _0024Fld();

	FriendAidBattleInfo _0024pKd();

	void _0024PKd();

	void _0024qKd();

	void _0024Kld(ICustomizedProviderForBattle p1);

	ICustomizedProviderForBattle _0024lld(BattleType p1);

	void _0024Lld(ISouShenProviderForBattle p1);

	void _0024Mld(ICustomizedFaBaoProviderForBattle p1);

	List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024Jld(BattleRecord p1);

	void _0024kld(BattleResultStatInfo p1, int p2);
}
