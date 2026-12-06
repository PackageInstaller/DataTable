using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Passport_taskInfo
{
	public int level;

	public int exp;

	public int add_exp;

	public int weekly_exp;

	public ProtoData_Item[] item_list;
}
