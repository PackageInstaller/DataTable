namespace BlackJack.ProjectU.Common;

public interface IBattleActorFightCtx
{
	int _0024UGC();

	bool _0024MgC();

	int GetCurrHp();

	int GetHpPercent();

	void _0024vGC(int p1);

	void _0024VGC(int p1);

	int _0024wGC();

	int _0024WGC();

	BattleActorAttackState _0024xGC();

	void _0024XGC(BattleActorAttackState p1);

	bool _0024yGC();

	void _0024YGC(bool p1);

	void _0024zGC(DamageInfo p1);

	int _0024ahC(HealInfo p1, bool p2 = false);

	int _0024AhC(HealInfo p1);

	void _0024bhC(BattleActorBase p1, DamageSourceInfo p2);

	bool _0024BhC();

	BattleActorBase _0024chC();

	ActorSkillBase _0024ChC();

	bool _0024dhC();

	BattleActorBase _0024DhC();

	void _0024ehC(ActorSkillBase p1, BattleActorBase p2);

	void _0024EhC(ActorSkillBase p1, BattleActorBase p2);

	void _0024fhC();

	void _0024FhC();

	FightCtx _0024ghC();

	ActorFightState _0024GhC();

	void _0024hhC();

	ActorSkillBase _0024HhC();

	BattleActorSnapshotStatistics _0024lGC();
}
