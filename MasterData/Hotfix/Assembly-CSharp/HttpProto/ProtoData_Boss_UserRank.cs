using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Boss_UserRank
{
	public int userId;

	public int score;

	public ProtoData_Friend__brief userInfo;

	public int[] team;
}
