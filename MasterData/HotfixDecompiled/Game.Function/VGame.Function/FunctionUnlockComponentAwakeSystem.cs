namespace VGame.Function
{
	[FriendOf(typeof(FunctionUnlockComponent))]
	public class FunctionUnlockComponentAwakeSystem : AwakeSystem<FunctionUnlockComponent>
	{
		protected override void Awake(FunctionUnlockComponent self)
		{
			self.Records = new Dictionary<int, FunctionUnlockRecord>();
		}
	}
}
