namespace BlackJack.ProjectU.Common;

public interface IBattleCompEventTrigger : IBattleCompBase, IBattleEventProcessor
{
	bool _0024RyC(int _1);

	void _0024syC(int _1);

	void _0024pyC(int _1);

	void _0024PyC(BattleEventTrigger _1, bool _1 = true);

	void _0024qyC(BattleEventTrigger _1, bool _1 = true);

	void _0024phB(int _1, bool _1);

	void _0024QyC(int _1, BattleEventTriggerStatus _1);

	bool _0024ryC(int _1);
}
