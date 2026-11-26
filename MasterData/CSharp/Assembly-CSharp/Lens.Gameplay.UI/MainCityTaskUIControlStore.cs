namespace Lens.Gameplay.UI;

public class MainCityTaskUIControlStore : BaseStore
{
	private bool isHasLogin;

	private bool isAutoTracing;

	private MainCityTaskUIType autoTracingUIType;

	private int autoTraceVersion;

	private MainCityTaskUIType currentTraceUIType;

	private int pendingCompletedTaskId = -1;

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		isHasLogin = false;
		currentTraceUIType = MainCityTaskUIType.None;
		pendingCompletedTaskId = -1;
		ClearAutoTraceState();
	}

	public void SetLoginMark(bool isLogin)
	{
		isHasLogin = isLogin;
	}

	public bool GetLoginMark()
	{
		return isHasLogin;
	}

	public bool HasCurrentTraceTarget()
	{
		return currentTraceUIType != MainCityTaskUIType.None;
	}

	public MainCityTaskUIType GetCurrentTraceUIType()
	{
		return currentTraceUIType;
	}

	public void SetCurrentTraceUIType(MainCityTaskUIType uiType)
	{
		currentTraceUIType = uiType;
	}

	public void SetPendingCompletedTask(int taskId)
	{
		if (taskId > 0)
		{
			pendingCompletedTaskId = taskId;
		}
	}

	public void ClearPendingCompletedTask(int taskId)
	{
		if (pendingCompletedTaskId == taskId)
		{
			pendingCompletedTaskId = -1;
		}
	}

	public bool TryConsumePendingCompletedTask(out int taskId)
	{
		taskId = pendingCompletedTaskId;
		if (taskId <= 0)
		{
			return false;
		}
		pendingCompletedTaskId = -1;
		return true;
	}

	public int BeginAutoTrace(MainCityTaskUIType uiType)
	{
		isAutoTracing = true;
		autoTracingUIType = uiType;
		autoTraceVersion++;
		return autoTraceVersion;
	}

	public bool IsAutoTracingDirty()
	{
		return isAutoTracing;
	}

	public bool IsCurrentAutoTraceHud(MainCityTaskUIType uiType, bool isAdd)
	{
		if (isAutoTracing & isAdd)
		{
			return autoTracingUIType == uiType;
		}
		return false;
	}

	public bool IsValidAutoTrace(int version, MainCityTaskUIType uiType)
	{
		if (isAutoTracing && autoTraceVersion == version)
		{
			return autoTracingUIType == uiType;
		}
		return false;
	}

	public void CompleteAutoTrace(int version, MainCityTaskUIType uiType)
	{
		if (IsValidAutoTrace(version, uiType))
		{
			isAutoTracing = false;
			autoTracingUIType = MainCityTaskUIType.None;
		}
	}

	public void InvalidateAutoTrace()
	{
		if (isAutoTracing)
		{
			isAutoTracing = false;
			autoTracingUIType = MainCityTaskUIType.None;
			autoTraceVersion++;
		}
	}

	public void ClearAutoTraceState()
	{
		isAutoTracing = false;
		autoTracingUIType = MainCityTaskUIType.None;
		autoTraceVersion++;
	}
}
