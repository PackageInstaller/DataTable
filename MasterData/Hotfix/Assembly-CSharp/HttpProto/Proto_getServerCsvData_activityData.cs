using System;

namespace HttpProto;

[Serializable]
public class Proto_getServerCsvData_activityData
{
	public int id;

	public int type;

	public int expiration;

	public string start_date;

	public string end_date;

	public int systemopen;

	public string open_condition;

	public string close_condition;

	public int sort;
}
