namespace BlackJack.ProjectU.Common;

public interface IBattleActorFightCtx
{
	int _0024dBC();

	bool _0024vAC();

	int GetCurrHp();

	int GetHpPercent();

	void _0024DBC(int _1);

	void _0024eBC(int _1);

	int _0024EBC();

	int _0024fBC();

	BattleActorAttackState _0024FBC();

	void _0024gBC(BattleActorAttackState _1);

	bool _0024GBC();

	void _0024hBC(bool _1);

	void _0024HBC(DamageInfo _1);

	int _0024IBC(HealInfo _1, bool _1 = false);

	int _0024jBC(HealInfo _1);

	void _0024JBC(BattleActorBase _1, DamageSourceInfo _1);

	bool _0024kBC();

	BattleActorBase _0024KBC();

	ActorSkillBase _0024lBC();

	bool _0024LBC();

	BattleActorBase _0024mBC();

	void _0024MBC(ActorSkillBase _1, BattleActorBase _1);

	void _0024nBC(ActorSkillBase _1, BattleActorBase _1);

	void _0024NBC();

	void _0024oBC();

	FightCtx _0024OBC();

	ActorFightState _0024pBC();

	void _0024PBC();

	ActorSkillBase _0024qBC();

	BattleActorSnapshotStatistics _0024TbC();
}
