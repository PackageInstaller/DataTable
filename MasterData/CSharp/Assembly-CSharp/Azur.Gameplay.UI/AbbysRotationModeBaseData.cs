namespace Azur.Gameplay.UI;

public class AbbysRotationModeBaseData
{
	public uint rotation_id;

	public uint rotation_mode_end_time;

	public uint cur_level;

	public uint total_star;

	public void ResetData()
	{
		rotation_id = 0u;
		rotation_mode_end_time = 0u;
		cur_level = 0u;
		total_star = 0u;
	}
}
