namespace CfgTable;

public enum QuestTargetType
{
	None = 0,
	Sequence = 1,
	Selector = 2,
	Switch = 4,
	Repeat = 5,
	JoinAll = 7,
	JoinAny = 8,
	JoinMany = 9,
	CompleteStory = 110001,
	FightWithMonster = 110002,
	FightMonsterWin = 110003,
	ENTER_REGION = 110015,
	FIGHT_MONSTER_WIN_WITH_TYPE = 110017
}
