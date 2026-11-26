using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityEnvironment : TaskEntityBase
{
	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		TaskEnvironmentData contentData = GetContentData<TaskEnvironmentData>();
		GameTime.GetNowHour();
		int activeHour = GameTime.GetActiveHour();
		CancelTimeHourChangeListener();
		if (activeHour != contentData.toTime)
		{
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnTimeHourChanged);
		}
		GameTime.SetActiveTimeOfDay(contentData.toTime * 100);
		_ = activeHour;
		_ = contentData.toTime;
		StepOver();
		Complate();
	}

	private void OnTimeHourChanged(EWorldEvent id, VarList args)
	{
		args.GetBool(0);
		TaskEnvironmentData contentData = GetContentData<TaskEnvironmentData>();
		GameTime.GetNowHour();
		if (GameTime.GetActiveHour() == contentData.toTime)
		{
			CancelTimeHourChangeListener();
		}
	}

	public override void Complate()
	{
		CancelTimeHourChangeListener();
		base.Complate();
	}

	public override void Delete()
	{
		CancelTimeHourChangeListener();
		base.Delete();
	}

	private void CancelTimeHourChangeListener()
	{
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChanged);
	}
}
