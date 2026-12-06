using System;

namespace HttpProto;

[Serializable]
public class ProtoData_CSV__gachaStage
{
	public int version;

	public ProtoData_CSV__gachaStageData[] gameData;

	public ProtoData_CSV__gachaStageData[] _gameData => gameData ?? new ProtoData_CSV__gachaStageData[0];
}
