using System;

namespace HttpProto;

[Serializable]
public class Proto_Shop_HistoryListData
{
	public ProtoData_history[] historyList;

	public ProtoData_payInfo payInfo;

	public ProtoData_history[] _historyList => historyList ?? new ProtoData_history[0];
}
