using System;

namespace GameLogic.WorldModule;

[AttributeUsage(AttributeTargets.Field)]
public class DungeonEndConditionTypeAttribute : Attribute
{
	public bool IsEndCondition;

	public bool IsWinCondition;

	public int FlagToken;

	public DungeonEndConditionTypeAttribute(bool inIsWinEnd, bool in_isWin, int in_flag)
	{
		IsEndCondition = inIsWinEnd;
		IsWinCondition = in_isWin;
		FlagToken = 1 << in_flag - 1;
	}
}
