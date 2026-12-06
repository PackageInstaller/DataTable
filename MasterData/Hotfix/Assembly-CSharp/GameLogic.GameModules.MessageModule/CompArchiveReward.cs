namespace GameLogic.GameModules.MessageModule;

public struct CompArchiveReward : IDynamicData
{
	public int taskId = 0;

	public int status = -1;

	public int goal = 0;

	public int charaId = 0;

	public static CompArchiveReward Default => new CompArchiveReward(null);

	public CompArchiveReward(TaskData taskData)
	{
		if (taskData != null)
		{
			taskId = taskData.TaskId;
			status = taskData.Status;
			string[] array = taskData.goal.Split(";");
			if (array.Length >= 3)
			{
				int.TryParse(array[1], out charaId);
				int.TryParse(array[2], out goal);
			}
		}
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Archive;
	}

	public bool Valid()
	{
		if (taskId > 0 && charaId > 0)
		{
			return status > -1;
		}
		return false;
	}

	public void Dispose()
	{
		taskId = 0;
	}
}
