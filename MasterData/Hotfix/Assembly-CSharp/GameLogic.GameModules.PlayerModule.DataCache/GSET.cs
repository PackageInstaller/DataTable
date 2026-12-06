using Mono.Data.Sqlite;

namespace GameLogic.GameModules.PlayerModule.DataCache;

[GlobalCache]
public class GSET : TableDesc
{
	[DBTypeDesc("INT")]
	public int graphic_level;

	[DBTypeDesc("FLOAT")]
	public float vol_main;

	[DBTypeDesc("FLOAT")]
	public float vol_bgm;

	[DBTypeDesc("FLOAT")]
	public float vol_normal_eff;

	[DBTypeDesc("FLOAT")]
	public float vol_voice_eff;

	[DBTypeDesc("FLOAT")]
	public float vol_ui_eff;

	[DBTypeDesc("INT")]
	public int control_bit;

	[DBTypeDesc("FLOAT")]
	public float control_camera_rot_factor;

	[DBTypeDesc("INT")]
	public int player_control_type;

	[DBTypeDesc("INT")]
	public int vol_main_mute;

	[DBTypeDesc("INT")]
	public int vol_bgm_mute;

	[DBTypeDesc("INT")]
	public int vol_normal_mute;

	[DBTypeDesc("INT")]
	public int vol_voice_mute;

	[DBTypeDesc("INT")]
	public int auto_miss;

	[DBTypeDesc("INT")]
	public int auto_entrance;

	[DBTypeDesc("INT")]
	public int auto_ougi;

	[DBTypeDesc("INT")]
	public int auto_special;

	[DBTypeDesc("INT")]
	public int auto_cast;

	[DBTypeDesc("TEXT")]
	public string graphic_customData;

	[DBTypeDesc("INT")]
	public int use_hand_lock;

	[DBTypeDesc("INT")]
	public int damage_model;

	public string ToSql(string tableName)
	{
		return $"INSERT INTO {tableName} VALUES ({graphic_level}, {vol_main}, {vol_bgm}, {vol_normal_eff}, {vol_voice_eff}, {vol_ui_eff}, {control_bit}, {control_camera_rot_factor}, {player_control_type}, {vol_main_mute}, {vol_bgm_mute}, {vol_normal_mute}, {vol_voice_mute}, {auto_miss}, {auto_entrance}, {auto_ougi}, {auto_special}, {auto_cast}, '{graphic_customData}', {use_hand_lock}, {damage_model});";
	}

	public void FromReader(SqliteDataReader reader)
	{
		graphic_level = reader.GetInt32(0);
		vol_main = reader.GetFloat(1);
		vol_bgm = reader.GetFloat(2);
		vol_normal_eff = reader.GetFloat(3);
		vol_voice_eff = reader.GetFloat(4);
		vol_ui_eff = reader.GetFloat(5);
		control_bit = reader.GetInt32(6);
		control_camera_rot_factor = reader.GetFloat(7);
		player_control_type = reader.GetInt32(8);
		vol_main_mute = reader.GetInt32(9);
		vol_bgm_mute = reader.GetInt32(10);
		vol_normal_mute = reader.GetInt32(11);
		vol_voice_mute = reader.GetInt32(12);
		auto_miss = reader.GetInt32(13);
		auto_entrance = reader.GetInt32(14);
		auto_ougi = reader.GetInt32(15);
		auto_special = reader.GetInt32(16);
		auto_cast = reader.GetInt32(17);
		graphic_customData = reader.GetString(18);
		use_hand_lock = reader.GetInt32(19);
		damage_model = reader.GetInt32(20);
	}
}
