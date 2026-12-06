using System;

namespace GameLogic.Helper;

[Serializable]
public class ssReport_battleEnd
{
	public int dungeonId = -1;

	public int switchCount_auto;

	public int switchCount_manual;

	public int switchSkillCount;

	public int longPress_auto;

	public int longPress_manual;

	public int elementReaction;

	public bool viewDungeonMonster;

	public bool viewDungeonStar;

	public bool viewTeamAdjust;

	public bool useAutoTeam;

	public void ResetEnd()
	{
		dungeonId = -1;
		switchCount_auto = 0;
		switchCount_manual = 0;
		switchSkillCount = 0;
		longPress_auto = 0;
		longPress_manual = 0;
		elementReaction = 0;
	}

	public void ResetBegin()
	{
		viewDungeonMonster = false;
		viewDungeonStar = false;
		viewTeamAdjust = false;
		useAutoTeam = false;
	}
}
