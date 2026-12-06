using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Tower__dungeonSettle
{
	public int success;

	public int playerExp;

	public int collectorExp;

	public long reawrdAt;

	public ProtoData_Item[] reward;
}
