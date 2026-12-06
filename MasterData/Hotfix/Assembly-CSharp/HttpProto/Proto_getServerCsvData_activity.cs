using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData_activity
{
	public int version;

	public Proto_getServerCsvData_activityData[] gameData;
}
