using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Boss_Rank
{
	public int rank;

	public ProtoData_Boss_UserRank[] tops;
}
