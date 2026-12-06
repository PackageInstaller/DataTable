using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gacha__gotCard
{
	public ProtoData_Item mainItem;

	public ProtoData_Item subItem;

	public ProtoData_Item _mainItem => mainItem;

	public ProtoData_Item _subItem => subItem;
}
