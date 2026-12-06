using System;

namespace HttpProto;

[Serializable]
public class ProtoData_Dungeon_getDungeonHistoryElement
{
	public int score;

	public int count;

	public int id;

	public int sweep_count;

	public int extra_reward_count;

	public int[] star_list;

	public int[] _star_list => star_list ?? new int[0];
}
