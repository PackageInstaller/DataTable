using System;

namespace HttpProto;

[Serializable]
public class ProtoData_characterLikeData
{
	public int level;

	public int exp;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_Item[] addItemList;
}
