using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

public interface IBattleCompStat : IBattleCompBase, IBattleEventProcessor, IBattleStat
{
	int _0024Pgd(int _1, List<int> _1);

	int _0024qgd(BattleTeamType _1, Func<BattleActorChar, bool> _1 = null);

	int _0024Qgd(BattleTeamType _1, bool _1);

	int _0024rgd(BattleTeamType _1, bool _1, bool _1);

	int _0024Rgd(BattleCamp _1, bool _1);

	int _0024sgd(Func<BattleActorChar, bool> _1);

	IEnumerable<int> _0024Sgd(ControllerId _1);

	bool _0024tgd(int _1);

	bool _0024Tgd(int _1);

	void _0024ugd(int _1);

	bool _0024Ugd(List<int> _1, int _1);

	int _0024vgd(int _1);

	void _0024Vgd(int _1);

	void _0024wgd(int _1, int _1, int _1);

	int _0024Wgd(int _1, int _1);

	void _0024xgd(int _1, int _1, int _1);

	int _0024Xgd(int _1, int _1);

	List<int> _0024ygd();

	int _0024Ygd(List<int> _1, bool _1);

	Dictionary<string, PlayerBattleStatistics> _0024zgd();

	Dictionary<int, NpcBattleStatistics> _0024Zgd();

	void _0024aGd(int _1);

	int _0024AGd();

	List<ActorHpRemainWhenBattleEnd> _0024GGd();

	void _0024gGd();

	List<IBattleStatWithCondInfo> _0024hGd();

	List<BattleActorOnHitInfo> _0024HGd();

	List<BattleActorOnHealInfo> _0024iGd();

	int _0024bGd(int _1);

	bool _0024BGd(ControllerId _1);

	CampBattleStatistics _0024FGd(int _1);

	Dictionary<int, int> _0024cGd(ControllerId _1);

	BattleActorDeadInfo _0024fGd(int _1);

	int _0024CGd(ControllerId _1);

	bool _0024dGd(BattleActorChar _1, out int _1, out int _1);

	int _0024eGd(BattleActorChar _1);

	int _0024DGd(ControllerId _1, int _1, int _1);

	int _0024EGd(ControllerId _1, int _1, int _1);
}
