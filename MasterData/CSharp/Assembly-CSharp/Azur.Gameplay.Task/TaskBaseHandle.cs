using System;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.Task;

public abstract class TaskBaseHandle
{
	protected TaskCore m_taskCore { get; private set; }

	protected TaskStore m_taskStore { get; private set; }

	public bool isInitOver { get; private set; }

	public bool TryToCreate(TaskCore taskCore)
	{
		if (isInitOver)
		{
			return false;
		}
		try
		{
			m_taskStore = StoreManager.GetStore<TaskStore>();
			m_taskCore = taskCore;
			OnCreate();
			isInitOver = true;
			return true;
		}
		catch (Exception arg)
		{
			MJLog.LogError(StringTool.Concat("[TaskExec][Handler] 任务初始化模块功能失败 ", arg));
		}
		return false;
	}

	public abstract void OnCreate();

	public abstract void OnDispose();

	public abstract void OnUpdate(float deltaTime);

	public void SetTaskCore(TaskCore core)
	{
		m_taskCore = core;
	}
}
