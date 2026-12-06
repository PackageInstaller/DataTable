using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gacha__getPool
{
	public int id;

	public int count;

	public int discount;

	public ProtoData_Gacha__rule[] rule;

	public ProtoData_Gacha__rule[] _rule => rule ?? new ProtoData_Gacha__rule[0];
}
