using System;

namespace HttpProto;

[Serializable]
public class ProtoData_ChangeAttribute
{
	public int level;

	public int curexp;

	public int level_break;

	public int awake;

	public ProtoData_SuitEntry[] entrys;
}
