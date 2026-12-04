using System.Collections.Generic;

namespace CustomGamePlay;

public class AntiCheatRecordList<T> : List<GameAntiCheatData<T>> where T : struct
{
	public int RecvCount;
}
