using System;

namespace HttpProto;

[Serializable]
public class ProtoData_UpgradeReward
{
	public int success;

	public ProtoData_Item[] addItemList;

	public ProtoData_UpgradePlayerInfo playerInfo;
}
