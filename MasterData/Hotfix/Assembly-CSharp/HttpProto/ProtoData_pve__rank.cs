using System;

namespace HttpProto;

[Serializable]
public class ProtoData_pve__rank
{
	public int user_id;

	public string name;

	public int pos;

	public int damage;

	public int duration;

	public int Rank => pos + 1;
}
