using System;

namespace HttpProto;

[Serializable]
public class ProtoData_CSV__gachaDetail
{
	public int version;

	public ProtoData_CSV__gachaDetailData[] gameData;

	public ProtoData_CSV__gachaDetailData[] _gameData => gameData ?? new ProtoData_CSV__gachaDetailData[0];
}
