using System;

namespace HttpProto;

[Serializable]
public class ProtoData_CSV__dungeonGain
{
	public int version;

	public ProtoData_CSV__dungeonGainData[] gameData;

	public ProtoData_CSV__dungeonGainData[] _gameData => gameData ?? new ProtoData_CSV__dungeonGainData[0];
}
