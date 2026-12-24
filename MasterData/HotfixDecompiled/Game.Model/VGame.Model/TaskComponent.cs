namespace VGame.Model
{
	[ComponentOf(typeof(ResidentDomainComponent))]
	[SystemDomainResidentComponent]
	public class TaskComponent : Entity, IAwake, IReset
	{
		public const string Module = "Task";

		public Dictionary<int, int> TaskStatusMap;
	}
}
