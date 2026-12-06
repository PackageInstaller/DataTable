using System;

namespace HttpProto;

[Serializable]
public class ProtoData_CSV__gachaItem
{
	public int version;

	public ProtoData_CSV__gachaItemData[] gameData;

	public ProtoData_CSV__gachaItemData[] _gameData => gameData ?? new ProtoData_CSV__gachaItemData[0];
}
