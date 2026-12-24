namespace VGame.YIUI.ClaimReward
{
	public class YIUI_ClaimRewardComponent : Entity, IAwake, IDestroy
	{
		public readonly Dictionary<int, ClaimRewardOpenArgs> PendingOpenArgs = new Dictionary<int, ClaimRewardOpenArgs>();
	}
}
