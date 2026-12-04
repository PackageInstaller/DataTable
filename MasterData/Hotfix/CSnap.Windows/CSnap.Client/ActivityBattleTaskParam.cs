namespace CSnap.Client;

public class ActivityBattleTaskParam
{
	public int taskGroupId;

	public int taskId;

	public ActivityBattleTaskParam(int groupId, int Id)
	{
		taskGroupId = groupId;
		taskId = Id;
	}
}
