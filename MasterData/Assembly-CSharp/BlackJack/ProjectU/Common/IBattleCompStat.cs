using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompStat : IBattleCompBase, IBattleEventProcessor, IBattleStat
{
	int _0024Rhd(int p1, List<int> p2);

	int _0024shd(BattleTeamType p1, Func<BattleActorChar, bool> p2 = null);

	int _0024Shd(BattleTeamType p1, bool p2);

	int _0024thd(BattleTeamType p1, bool p2, bool p3);

	int _0024Thd(BattleCamp p1, bool p2);

	int _0024uhd(Func<BattleActorChar, bool> p1);

	IEnumerable<int> _0024Uhd(ControllerId p1);

	bool _0024vhd(int p1);

	bool _0024Vhd(int p1);

	void _0024whd(int p1);

	bool _0024Whd(List<int> p1, int p2);

	int _0024xhd(int p1);

	void _0024Xhd(int p1);

	void _0024yhd(int p1, int p2, int p3);

	int _0024Yhd(int p1, int p2);

	void _0024zhd(int p1, int p2, int p3);

	int _0024Zhd(int p1, int p2);

	List<int> _0024aHd();

	int _0024AHd(List<int> p1, bool p2);

	Dictionary<string, PlayerBattleStatistics> _0024bHd();

	Dictionary<int, NpcBattleStatistics> _0024BHd();

	void _0024cHd(int p1);

	int _0024CHd();

	List<ActorHpRemainWhenBattleEnd> _0024IHd();

	void _0024iHd();

	List<IBattleStatWithCondInfo> _0024jHd();

	List<BattleActorOnHitInfo> _0024JHd();

	List<BattleActorOnHealInfo> _0024kHd();

	int _0024dHd(int p1);

	bool _0024DHd(ControllerId p1);

	CampBattleStatistics _0024HHd(int p1);

	Dictionary<int, int> _0024eHd(ControllerId p1);

	BattleActorDeadInfo _0024hHd(int p1);

	int _0024EHd(ControllerId p1);

	bool _0024fHd(BattleActorChar p1, out int p2, out int p3);

	int _0024gHd(BattleActorChar p1);

	int _0024FHd(ControllerId p1, int p2, int p3);

	int _0024GHd(ControllerId p1, int p2, int p3);
}
