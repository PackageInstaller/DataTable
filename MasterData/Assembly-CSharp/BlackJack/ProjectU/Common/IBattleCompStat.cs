using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompStat : IBattleCompBase, IBattleEventProcessor, IBattleStat
{
	int _0024NBd(int _1, List<int> _1);

	int _0024oBd(BattleTeamType _1, Func<BattleActorChar, bool> _1 = null);

	int _0024OBd(BattleTeamType _1, bool _1);

	int _0024pBd(BattleTeamType _1, bool _1, bool _1);

	int _0024PBd(BattleCamp _1, bool _1);

	int _0024qBd(Func<BattleActorChar, bool> _1);

	IEnumerable<int> _0024QBd(ControllerId _1);

	bool _0024rBd(int _1);

	bool _0024RBd(int _1);

	void _0024sBd(int _1);

	bool _0024SBd(List<int> _1, int _1);

	int _0024tBd(int _1);

	void _0024TBd(int _1);

	void _0024uBd(int _1, int _1, int _1);

	int _0024UBd(int _1, int _1);

	void _0024vBd(int _1, int _1, int _1);

	int _0024VBd(int _1, int _1);

	List<int> _0024wBd();

	int _0024WBd(List<int> _1, bool _1);

	Dictionary<string, PlayerBattleStatistics> _0024xBd();

	Dictionary<int, NpcBattleStatistics> _0024XBd();

	void _0024yBd(int _1);

	int _0024YBd();

	List<ActorHpRemainWhenBattleEnd> _0024Ecd();

	void _0024ecd();

	List<IBattleStatWithCondInfo> _0024fcd();

	List<BattleActorOnHitInfo> _0024Fcd();

	List<BattleActorOnHealInfo> _0024gcd();

	int _0024zBd(int _1);

	bool _0024ZBd(ControllerId _1);

	CampBattleStatistics _0024Dcd(int _1);

	Dictionary<int, int> _0024acd(ControllerId _1);

	BattleActorDeadInfo _0024dcd(int _1);

	int _0024Acd(ControllerId _1);

	bool _0024bcd(BattleActorChar _1, out int _1, out int _1);

	int _0024ccd(BattleActorChar _1);

	int _0024Bcd(ControllerId _1, int _1, int _1);

	int _0024Ccd(ControllerId _1, int _1, int _1);
}
