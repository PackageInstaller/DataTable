namespace Model;

public class ActivityMouldTaskParam
{
	public int taskGroupId;

	public int taskId;

	public int actId;

	public int FuncIndex;

	public ActivityMouldTaskParam(int groupId, int Id)
	{
		taskGroupId = groupId;
		taskId = Id;
	}
}
