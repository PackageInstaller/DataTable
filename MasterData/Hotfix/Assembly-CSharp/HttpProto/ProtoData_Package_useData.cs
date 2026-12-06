using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Package_useData
{
	public ProtoData_Item[] addItemList;

	public ProtoData_Gacha__characterInfo character;

	public Proto_Player_PortraitState[] portrait;

	public int skin;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_MonthCard__buy mothlyCard;

	public ProtoData_vrPay_Passport passport;

	public ProtoData_Item[] AddItemList => addItemList ?? new ProtoData_Item[0];

	public ProtoData_UseItem[] UseItemList => useItemList ?? new ProtoData_UseItem[0];
}
