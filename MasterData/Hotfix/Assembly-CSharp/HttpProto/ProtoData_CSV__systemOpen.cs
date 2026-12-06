using System;

namespace HttpProto;

[Serializable]
public class ProtoData_CSV__systemOpen
{
	public int version;

	public ProtoData_CSV__systemOpenData[] gameData;

	public ProtoData_CSV__systemOpenData[] _gameData => gameData ?? new ProtoData_CSV__systemOpenData[0];
}
