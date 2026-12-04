using System.Collections.Generic;

namespace CustomGamePlay;

public static class BattleLogHelper
{
	public static List<int> EHighFrequencyIDs = new List<int> { 50002001, 50002021 };

	public static bool DebugIsPrintBattleLog = false;

	private static bool debugIsPrintDamageLog = false;

	private static bool debugIsPrintAoeLog = false;

	private static bool debugIsPrintPassiveLog = false;

	private static bool debugIsPrintBuffLog = false;

	public static bool DebugIsPrintDamageLog
	{
		get
		{
			if (DebugIsPrintBattleLog)
			{
				return debugIsPrintDamageLog;
			}
			return false;
		}
		set
		{
			debugIsPrintDamageLog = value;
		}
	}

	public static bool DebugIsPrintAoeLog
	{
		get
		{
			if (DebugIsPrintBattleLog)
			{
				return debugIsPrintAoeLog;
			}
			return false;
		}
		set
		{
			debugIsPrintAoeLog = value;
		}
	}

	public static bool DebugIsPrintPassiveLog
	{
		get
		{
			if (DebugIsPrintBattleLog)
			{
				return debugIsPrintPassiveLog;
			}
			return false;
		}
		set
		{
			debugIsPrintPassiveLog = value;
		}
	}

	public static bool DebugIsPrintBuffLog
	{
		get
		{
			if (DebugIsPrintBattleLog)
			{
				return debugIsPrintBuffLog;
			}
			return false;
		}
		set
		{
			debugIsPrintBuffLog = value;
		}
	}

	public static bool IsIgnoreDebugHighFrequencyIDs(int skillID)
	{
		return EHighFrequencyIDs.Contains(skillID);
	}

	public static void PrintLog(string content, EBattleLogType battleLogType, bool isEditorOnly = true)
	{
		if ((battleLogType != EBattleLogType.Default || !DebugIsPrintBattleLog) && (battleLogType != EBattleLogType.Damage || !DebugIsPrintDamageLog) && (battleLogType != EBattleLogType.Aoe || !DebugIsPrintAoeLog) && (battleLogType != EBattleLogType.PassiveSkill || !DebugIsPrintPassiveLog) && battleLogType == EBattleLogType.Buff)
		{
			_ = DebugIsPrintBuffLog;
		}
	}
}
