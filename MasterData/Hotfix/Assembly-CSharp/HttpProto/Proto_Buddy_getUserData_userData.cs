using System;

namespace HttpProto;

[Serializable]
public class Proto_Buddy_getUserData_userData
{
	public ProtoData_Buddy_getUserData__baseData SUMMARY_DATA;

	public ProtoData_characterInfo[] BUDDY_LIST;

	public int CUR_BUDDYID;

	public ProtoData_Item[] ITEM_LIST;

	public ProtoData_TeamInfo TEAM_DATA;

	public ProtoData_Buddy_getUserData__baseDataExt SIMPLE_DATA;

	public ProtoData_Item[] NEWEQUIP_DATA;

	public ProtoData_characterInfo[] _BUDDY_LIST
	{
		get
		{
			return BUDDY_LIST ?? new ProtoData_characterInfo[0];
		}
		set
		{
			BUDDY_LIST = value;
		}
	}

	public ProtoData_Item[] _ITEM_LIST => ITEM_LIST ?? new ProtoData_Item[0];

	public ProtoData_Item[] _NEWEQUIP_DATA
	{
		get
		{
			return NEWEQUIP_DATA ?? new ProtoData_Item[0];
		}
		set
		{
			NEWEQUIP_DATA = value;
		}
	}
}
