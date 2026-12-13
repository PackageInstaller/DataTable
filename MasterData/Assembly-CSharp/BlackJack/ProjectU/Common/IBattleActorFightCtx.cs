namespace BlackJack.ProjectU.Common;

public interface IBattleActorFightCtx
{
	int _0024zFC();

	bool _0024rfC();

	int GetCurrHp();

	int GetHpPercent();

	void _0024ZFC(int _1);

	void _0024agC(int _1);

	int _0024AgC();

	int _0024bgC();

	BattleActorAttackState _0024BgC();

	void _0024cgC(BattleActorAttackState _1);

	bool _0024CgC();

	void _0024dgC(bool _1);

	void _0024DgC(DamageInfo _1);

	int _0024egC(HealInfo _1, bool _1 = false);

	int _0024EgC(HealInfo _1);

	void _0024fgC(BattleActorBase _1, DamageSourceInfo _1);

	bool _0024FgC();

	BattleActorBase _0024ggC();

	ActorSkillBase _0024GgC();

	bool _0024hgC();

	BattleActorBase _0024HgC();

	void _0024igC(ActorSkillBase _1, BattleActorBase _1);

	void _0024IgC(ActorSkillBase _1, BattleActorBase _1);

	void _0024jgC();

	void _0024JgC();

	FightCtx _0024kgC();

	ActorFightState _0024KgC();

	void _0024lgC();

	ActorSkillBase _0024LgC();

	BattleActorSnapshotStatistics _0024PFC();
}
