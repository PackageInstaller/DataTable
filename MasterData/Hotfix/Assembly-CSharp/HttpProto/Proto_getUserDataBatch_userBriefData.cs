using System;

namespace HttpProto;

[Serializable]
public class Proto_getUserDataBatch_userBriefData
{
	public int user_id;

	public string user_name;

	public int lvl;

	public int sel_skinid;

	public int portrait;

	public int box;

	public long loginTime;

	public long offTime;
}
