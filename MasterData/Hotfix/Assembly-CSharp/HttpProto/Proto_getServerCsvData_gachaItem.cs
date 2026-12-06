using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData_gachaItem
{
	public int version;

	public Proto_getServerCsvData_gachaItemData[] gameData;
}
