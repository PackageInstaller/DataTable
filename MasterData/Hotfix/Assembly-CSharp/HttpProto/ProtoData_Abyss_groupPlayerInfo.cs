using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Abyss_groupPlayerInfo
{
	public int user_id;

	public string user_name;

	public int abyss_score;

	public int lvl;

	public int portrait_0;

	public int portrait_1;

	public string user_code;

	public int user_exp;

	public string phrase;

	public ProtoData_Friend__tower[] tower;

	public long last_login_at;

	public int[] asbyss_dungeon_charas;

	public int rank;
}
