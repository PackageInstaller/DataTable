namespace ET
{
	public interface IETTask
	{
		TaskType TaskType { get; set; }

		object Context { get; set; }
	}
}
