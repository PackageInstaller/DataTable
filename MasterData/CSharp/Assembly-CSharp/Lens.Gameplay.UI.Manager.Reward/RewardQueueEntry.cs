namespace Lens.Gameplay.UI.Manager.Reward;

public class RewardQueueEntry
{
	public string pageName;

	public RewardPageParam param;

	public RewardQueueEntry(string pageName, RewardPageParam param)
	{
		this.pageName = pageName;
		this.param = param;
	}
}
