using System;

namespace HttpProto;

[Serializable]
public class ProtoData_DungeonGeneralReward
{
	public ProtoData_Item[] items;

	public ProtoData_Item[] first;

	public ProtoData_Item[] extra;

	public ProtoData_Item[] effect;

	public ProtoData_Item[] star;

	public ProtoData_DungeonActivityReward activity;
}
