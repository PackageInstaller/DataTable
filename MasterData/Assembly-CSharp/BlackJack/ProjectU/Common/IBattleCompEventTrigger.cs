namespace BlackJack.ProjectU.Common;

public interface IBattleCompEventTrigger : IBattleCompBase, IBattleEventProcessor
{
	bool _0024PTC(int _1);

	void _0024qTC(int _1);

	void _0024MTC(int _1);

	void _0024nTC(BattleEventTrigger _1, bool _1 = true);

	void _0024NTC(BattleEventTrigger _1, bool _1 = true);

	void _0024oTC(int _1, bool _1);

	void _0024OTC(int _1, BattleEventTriggerStatus _1);

	bool _0024pTC(int _1);
}
