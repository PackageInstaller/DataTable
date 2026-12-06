using System;

namespace HttpProto;

[Serializable]
public class ProtoData_TeamBuddy
{
	public int[] arr;

	public int id;

	public int dungeon_id;

	public string name;

	public int[] _arr => arr ?? new int[0];
}
