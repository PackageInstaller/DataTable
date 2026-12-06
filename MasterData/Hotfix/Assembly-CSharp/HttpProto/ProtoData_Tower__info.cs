using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Tower__info
{
	public int collectorExp;

	public long rewardAt;

	public ProtoData_Item[] rewards;

	public int collectCount;
}
