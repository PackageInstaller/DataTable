namespace BlackJack.ProjectU.Common;

public interface IBattleCompEventTrigger : IBattleCompBase, IBattleEventProcessor
{
	bool _0024SzC(int p1);

	void _0024tzC(int p1);

	void _0024PzC(int p1);

	void _0024qzC(BattleEventTrigger p1, bool p2 = true);

	void _0024QzC(BattleEventTrigger p1, bool p2 = true);

	void _0024rzC(int p1, bool p2);

	void _0024RzC(int p1, BattleEventTriggerStatus p2);

	bool _0024szC(int p1);
}
