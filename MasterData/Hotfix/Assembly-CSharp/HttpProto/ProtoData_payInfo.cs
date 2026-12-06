using System;

namespace HttpProto;

[Serializable]
public class ProtoData_payInfo
{
	public long monthlyCardAt;

	public int payTotal;

	public int amount_cny;

	public int[] firstPayInfo;

	public int[] payRewards;
}
[Serializable]
public class ProtoData_PayInfo
{
	public int first_reward;
}
