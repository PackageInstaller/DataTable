namespace CSnap.Client;

public struct MessageTips
{
	public string icon;

	public string tips;

	public RewardData rewardData;

	public eTipsType tipsType;

	public int priority;

	public float duration;

	public MessageTips(string message, string iconPath, float dur)
	{
		tipsType = eTipsType.Normal;
		icon = iconPath;
		tips = message;
		rewardData = default;
		priority = 0;
		duration = dur;
	}

	public MessageTips(RewardData rewardData, float dur)
	{
		this.rewardData = rewardData;
		tipsType = eTipsType.Reward;
		icon = string.Empty;
		tips = string.Empty;
		priority = 0;
		duration = dur;
	}

	public MessageTips(string message, float dur)
	{
		tipsType = eTipsType.Marquee;
		tips = message;
		icon = string.Empty;
		rewardData = default;
		priority = 0;
		duration = dur;
	}

	public MessageTips(string message, bool isInQueue, int pri, float dur)
	{
		tipsType = (isInQueue ? eTipsType.ForceOnQueue : eTipsType.Force);
		tips = message;
		icon = string.Empty;
		rewardData = default;
		priority = pri;
		duration = dur;
	}
}
