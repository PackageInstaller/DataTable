using System;

namespace HttpProto;

[Serializable]
public class ProtoData_frameChuck
{
	public ProtoData_frameInfo[] chunks;

	public ProtoData_frameInfo[] _chunks => chunks ?? new ProtoData_frameInfo[0];
}
