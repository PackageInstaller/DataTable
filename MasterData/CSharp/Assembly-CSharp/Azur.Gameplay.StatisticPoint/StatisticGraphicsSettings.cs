using Azur.Gameplay.Core;

namespace Azur.Gameplay.StatisticPoint;

public class StatisticGraphicsSettings : IStatistic
{
	public int set_type;

	public int image_quality;

	public string resolution;

	public int display_mode;

	public int renderscale;

	public int shader;

	public int modeling;

	public string antialiasing;

	public int unity_quality;

	public string fps;

	public int role_shader;

	public int gi;

	public int ao;

	public int reflect;

	public int post_process;

	public int bloom;

	public int crowd_dense;

	public int grass_dense;

	public int teammate_animation;

	public int visual_effect;

	public int ritile;

	public int shadow_map;

	public int v_sync;

	public string super_sampling;

	public int sup_resolution;

	public string custom_data;

	public void SetVarData(VarList vars)
	{
		set_type = vars.GetInt(0);
		image_quality = vars.GetInt(1);
		resolution = vars.GetString(2);
		display_mode = vars.GetInt(3);
		renderscale = vars.GetInt(4);
		shader = vars.GetInt(5);
		modeling = vars.GetInt(6);
		antialiasing = vars.GetString(7);
		unity_quality = vars.GetInt(8);
		fps = vars.GetString(9);
		role_shader = vars.GetInt(10);
		gi = vars.GetInt(11);
		ao = vars.GetInt(12);
		reflect = vars.GetInt(13);
		post_process = vars.GetInt(14);
		bloom = vars.GetInt(15);
		crowd_dense = vars.GetInt(16);
		grass_dense = vars.GetInt(17);
		teammate_animation = vars.GetInt(18);
		visual_effect = vars.GetInt(19);
		ritile = vars.GetInt(20);
		shadow_map = vars.GetInt(21);
		v_sync = vars.GetInt(22);
		super_sampling = vars.GetString(23);
		sup_resolution = vars.GetInt(24);
		custom_data = vars.GetString(25);
	}

	public void Clear()
	{
		set_type = 0;
		image_quality = 0;
		resolution = null;
		display_mode = 0;
		renderscale = 0;
		shader = 0;
		modeling = 0;
		antialiasing = null;
		unity_quality = 0;
		fps = null;
		role_shader = 0;
		gi = 0;
		ao = 0;
		reflect = 0;
		post_process = 0;
		bloom = 0;
		crowd_dense = 0;
		grass_dense = 0;
		teammate_animation = 0;
		visual_effect = 0;
		ritile = 0;
		shadow_map = 0;
		v_sync = 0;
		super_sampling = null;
		sup_resolution = 0;
		custom_data = null;
	}
}
