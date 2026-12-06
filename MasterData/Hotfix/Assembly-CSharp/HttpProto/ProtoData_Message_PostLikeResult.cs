using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Message_PostLikeResult
{
	public ProtoData_Item[] itemList;

	public int[] smsList;
}
