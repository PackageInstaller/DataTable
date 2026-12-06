using System.Collections.Generic;

public class PlayerData : ModelBase
{
	public string uid;

	public string face_id;

	public int frame_id;

	public string player_nickname;

	public int player_level;

	public int create_time;

	public int last_heart_time;

	public int total_online_time;

	public int sex;

	public int areaId;

	public string platform;

	public string product_id;

	public string product_id_latest;

	public int guide_stage;

	public override void Load(object item)
	{
		Dictionary<string, object> dictionary = item as Dictionary<string, object>;
		uid = dictionary.get_Item("uid").ToString();
		face_id = dictionary.get_Item("face_id").ToString();
		frame_id = int.Parse(dictionary.get_Item("frame_id").ToString());
		player_nickname = dictionary.get_Item("player_nickname").ToString();
		player_level = int.Parse(dictionary.get_Item("player_level").ToString());
		create_time = int.Parse(dictionary.get_Item("create_time").ToString());
		last_heart_time = int.Parse(dictionary.get_Item("last_heart_time").ToString());
		total_online_time = int.Parse(dictionary.get_Item("total_online_time").ToString());
		sex = int.Parse(dictionary.get_Item("sex").ToString());
		areaId = LogicUtils.TryGetValue<int>(dictionary, "areaId");
		platform = LogicUtils.TryGetValue<string>(dictionary, "platform");
		product_id = LogicUtils.TryGetValue<string>(dictionary, "product_id");
		product_id_latest = LogicUtils.TryGetValue<string>(dictionary, "product_id_latest");
		Dictionary<string, object> dictionary2 = dictionary.get_Item("guide_info") as Dictionary<string, object>;
		guide_stage = int.Parse(dictionary2.get_Item("guide_stage").ToString());
	}
}
