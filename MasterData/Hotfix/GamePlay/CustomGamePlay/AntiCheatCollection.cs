using System.Collections.Generic;

namespace CustomGamePlay;

public class AntiCheatCollection<T> : Dictionary<uint, AntiCheatRecordList<T>> where T : struct
{
	private const int MaxRecordLen = 999;

	public void AddRecord(uint playerID, uint frame, T cheatData)
	{
		if (!TryGetValue(playerID, out AntiCheatRecordList<T> value))
		{
			value = new AntiCheatRecordList<T>();
			Add(playerID, value);
		}
		value.RecvCount++;
		if (value.RecvCount <= 999)
		{
			GameAntiCheatData<T> item = new GameAntiCheatData<T>
			{
				Frame = frame,
				PlayerID = playerID,
				cheatData = cheatData
			};
			value.Add(item);
		}
	}
}
