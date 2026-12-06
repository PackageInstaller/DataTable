using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Mail_BaseInfo
{
	public int id;

	public int sender;

	public int status;

	public string title;

	public string content = "";

	public ProtoData_Mail_Item[] itemList;

	public long created_at;

	public int type;

	public string senderName;

	public ProtoData_Mail_Item[] _itemList => itemList ?? new ProtoData_Mail_Item[0];
}
