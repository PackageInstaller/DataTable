using System.Collections.Generic;

namespace CustomGamePlay;

public class KillDataAnalysis
{
	private Dictionary<uint, int[]> m_PlayerKillStreakRecord = new Dictionary<uint, int[]>();

	public void Reset()
	{
		m_PlayerKillStreakRecord.Clear();
	}

	public void AddKillStreakRecord(uint playerEntityId, int killStreak, int maxKillStreak)
	{
		if (!m_PlayerKillStreakRecord.TryGetValue(playerEntityId, out int[] value))
		{
			value = new int[maxKillStreak];
			m_PlayerKillStreakRecord.Add(playerEntityId, value);
		}
		if (killStreak <= maxKillStreak)
		{
			if (killStreak > 1)
			{
				int num = killStreak - 2;
				value[num]--;
			}
			int num2 = killStreak - 1;
			value[num2]++;
		}
	}

	public int[] GetPlayerKillStreakRecord(uint playerEntityId)
	{
		if (m_PlayerKillStreakRecord.TryGetValue(playerEntityId, out int[] value))
		{
			return value;
		}
		return null;
	}
}
