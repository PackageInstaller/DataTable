using Framework.Data;
using GameLogic.Data;

namespace GameLogic.GameModules.MessageModule;

public class TaskData : IDynamicData
{
	public int ShowStatus = -1;

	public float Prog = -1f;

	public int taskType;

	public int achieveType;

	public string gotoUI = string.Empty;

	public string goal = string.Empty;

	public string completeBt = string.Empty;

	public string costItem = string.Empty;

	public int rewardId;

	public string rewardShow = string.Empty;

	public int autoComplete;

	public int autoNextTaskId;

	public int showCondition;

	public int alwaysShow;

	public string acquireCond = string.Empty;

	public string sideNotify = string.Empty;

	public int ext1;

	public int ext2;

	public int refreshPeriod;

	public string lvLimit = string.Empty;

	public int playerExp;

	private GameData_Task _dataTask;

	public int TaskId { get; }

	public int Status { get; set; }

	public string name
	{
		get
		{
			if (_dataTask != null)
			{
				return _dataTask.name;
			}
			return string.Empty;
		}
	}

	public string taskDetail
	{
		get
		{
			if (_dataTask != null)
			{
				return _dataTask.taskDetail;
			}
			return string.Empty;
		}
	}

	public virtual void SetStatus(int in_status)
	{
		Status = in_status;
	}

	public TaskData(DataBase in_data)
	{
		if (in_data != null)
		{
			GameData_Task gameData_Task = (_dataTask = (GameData_Task)in_data);
			TaskId = gameData_Task.ID;
			taskType = gameData_Task.taskType;
			gotoUI = gameData_Task.gotoUI;
			goal = gameData_Task.goal;
			completeBt = "";
			costItem = gameData_Task.costItem;
			rewardId = gameData_Task.rewardId;
			rewardShow = gameData_Task.rewardShow;
			autoComplete = gameData_Task.autoComplete;
			autoNextTaskId = gameData_Task.autoNextStepId;
			showCondition = gameData_Task.showCondition;
			alwaysShow = gameData_Task.alwaysShow;
			acquireCond = gameData_Task.acquireCond;
			refreshPeriod = ((taskType == 11) ? 1 : 2);
			ext1 = gameData_Task.ext1;
			ext2 = gameData_Task.ext2;
			lvLimit = gameData_Task.lvLimit;
			playerExp = gameData_Task.playerExp;
		}
	}

	public bool Valid()
	{
		return TaskId > 0;
	}

	public DyncDataType GetDataType()
	{
		return DyncDataType.Task;
	}

	public void Dispose()
	{
	}
}
