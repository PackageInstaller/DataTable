using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Passport_info
{
	public int season;

	public int level;

	public int exp;

	public int weekly_exp;

	public int pay;

	public int[] reward_pay_list;

	public int[] reward_free_list;
}
