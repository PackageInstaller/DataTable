using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Gacha__getPoolList
{
	public int id;

	public int type;

	public int stage_type;

	public string name;

	public string desc;

	public string icon_name;

	public string icon_sub_name;

	public long start_date;

	public long end_date;

	public int flag;

	public int freeflag;

	public long freeLessTime;

	public int one_lottery_id1;

	public int one_lottery_itemid;

	public int one_lottery_itemnum;

	public int ten_lottery_itemid;

	public int ten_lottery_itemnum;

	public int free_itemid;

	public int free_itemnum;

	public int poolpriority;

	public int detail_id;

	public int stagecount;

	public ProtoData_Gacha__lottery_ruleData[] ruledata;

	public ProtoData_Gacha__lottery_ruleData[] _ruledata => ruledata ?? new ProtoData_Gacha__lottery_ruleData[0];
}
