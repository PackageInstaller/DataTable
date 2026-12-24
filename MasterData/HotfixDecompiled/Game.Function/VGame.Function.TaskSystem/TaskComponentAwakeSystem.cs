namespace VGame.Function.TaskSystem
{
	[FriendOf(typeof(TaskComponent))]
	public class TaskComponentAwakeSystem : AwakeSystem<TaskComponent>
	{
		protected override void Awake(TaskComponent self)
		{
			self.TaskStatusMap = new Dictionary<int, int>();
		}
	}
}
