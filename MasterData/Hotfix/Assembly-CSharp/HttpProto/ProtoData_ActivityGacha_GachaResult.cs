using System;

namespace HttpProto;

[Serializable]
public class ProtoData_ActivityGacha_GachaResult
{
	public ProtoData_Item[] addItemList;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_ActivityGacha_PoolInfo info;
}
