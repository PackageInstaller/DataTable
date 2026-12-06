using System;

namespace HttpProto;

[Serializable]
public class ProtoData_framePack
{
	public long begin;

	public long end;

	public long flag;

	public ProtoData_frameChuck[] frames;

	public ProtoData_frameChuck[] _frames => frames ?? new ProtoData_frameChuck[0];
}
