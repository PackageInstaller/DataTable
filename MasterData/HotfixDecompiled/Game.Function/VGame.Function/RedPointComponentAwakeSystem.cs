namespace VGame.Function
{
	[FriendOf(typeof(RedPointComponent))]
	public class RedPointComponentAwakeSystem : AwakeSystem<RedPointComponent>
	{
		protected override void Awake(RedPointComponent self)
		{
			self.RedPointDict = new Dictionary<int, RedPointData>();
			self.ChangeCallbackDict = new Dictionary<int, List<System.Action>>();
		}
	}
}
