using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData_activitySignData
{
	public int id;

	public int activity_id;

	public ProtoData_UseItem[] items;

	public int count;
}
