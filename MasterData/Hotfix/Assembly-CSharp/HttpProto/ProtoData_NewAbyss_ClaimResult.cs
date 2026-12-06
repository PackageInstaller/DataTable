using System;

namespace HttpProto;

[Serializable]
public class ProtoData_NewAbyss_ClaimResult
{
	public ProtoData_NewAbyss_RewardStatus[] list;

	public ProtoData_Item[] rewards;
}
