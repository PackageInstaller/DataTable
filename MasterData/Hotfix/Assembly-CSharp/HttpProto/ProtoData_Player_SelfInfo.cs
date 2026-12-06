using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Player_SelfInfo
{
	public string name;

	public int exp;

	public int sex;

	public string code;

	public int portrait_0;

	public int portrait_1;

	public long created_at;

	public string phrase;

	public int level;

	public int[] portrait;

	public int[] shows;

	public int[] guides;

	public int[] showcase;

	public long name_update_at;

	public int cover;

	public Proto_Player_PortraitState[] closet;
}
