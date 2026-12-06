using System;

namespace HttpProto;

[Serializable]
public class ProtoData_SuitEntry
{
	public int id;

	public int value;

	public ProtoData_SuitEntry(int id, int value)
	{
		this.id = id;
		this.value = value;
	}
}
