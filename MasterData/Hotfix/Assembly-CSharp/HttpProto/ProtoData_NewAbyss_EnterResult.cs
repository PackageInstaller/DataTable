using System;

namespace HttpProto;

[Serializable]
public class ProtoData_NewAbyss_EnterResult
{
	public int dungeonId;

	public string attemptType;

	public ProtoData_UseItem[] useItemList;
}
