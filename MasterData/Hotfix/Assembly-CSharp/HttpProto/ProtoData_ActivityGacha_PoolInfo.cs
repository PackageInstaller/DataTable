using System;

namespace HttpProto;

[Serializable]
public class ProtoData_ActivityGacha_PoolInfo
{
	public int id;

	public int count;

	public ProtoData_ActivityGacha_History[] history;
}
