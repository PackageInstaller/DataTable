using System;

namespace HttpProto;

[Serializable]
public class ProtoData_ActivityResult
{
	public int count;

	public ProtoData_Item[] reward;

	public ProtoData_Item[] _reward => reward ?? new ProtoData_Item[0];
}
