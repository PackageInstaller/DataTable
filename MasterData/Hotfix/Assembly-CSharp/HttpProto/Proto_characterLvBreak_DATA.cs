using System;

namespace HttpProto;

[Serializable]
public class Proto_characterLvBreak_DATA
{
	public int levelBreak;

	public int level;

	public int exp;

	public ProtoData_UseItem[] useItemList;

	public ProtoData_UseItem[] _useItemList => useItemList ?? new ProtoData_UseItem[0];
}
