using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class GameEventRewardState : IClass
{
	public int reward_id;

	public int reward_group_id;

	public int reward_val;

	public int reward_show_type;

	public ActivityRewardState reward_state;

	public int flag;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		reward_id = 0;
		reward_group_id = 0;
		reward_val = 0;
		reward_state = ActivityRewardState.ArsNone;
		flag = 0;
	}
}
