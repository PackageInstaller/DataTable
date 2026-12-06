using System;

namespace HttpProto;

[Serializable]
public class ProtoData_activityPayInfo
{
	public int payTotal;

	public int amount_cny;

	public int activityId;

	public int[] payRewards;
}
